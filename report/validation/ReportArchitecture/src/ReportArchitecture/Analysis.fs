/// Pure derivations over the model: lookups, coverage, dispositions and chapter waves.
module ReportArchitecture.Analysis

open ReportArchitecture.Domain

let strongRelations = set [ "supports"; "qualifies"; "contradicts" ]
let relations = strongRelations + set [ "context"; "method" ]

let researchById (m: Model) = m.Research |> List.map (fun r -> r.Id, r) |> Map.ofList

let findingsById (m: Model) =
    m.Research |> List.collect (fun r -> r.Findings |> List.map (fun f -> f.Fid, (r, f))) |> Map.ofList

let outlineById (m: Model) = m.Outline |> List.map (fun o -> o.Id, o) |> Map.ofList

let childrenOf (m: Model) (id: string) = m.Outline |> List.filter (fun o -> parentOf o.Id = Some id)

let rec descendantsOf (m: Model) (id: string) : OutlineItem list =
    childrenOf m id |> List.collect (fun c -> c :: descendantsOf m c.Id)

let isUnder (ancestor: string) (id: string) = id = ancestor || id.StartsWith(ancestor + ".")

let traceByOutline (m: Model) = m.Trace |> List.groupBy (fun t -> t.OutlineId) |> Map.ofList

let traceFor (byOutline: Map<string, TraceRow list>) (id: string) = byOutline |> Map.tryFind id |> Option.defaultValue []

/// Substantive items are sections and arguments (level 3 and 4) not flagged as navigational.
let substantive (m: Model) =
    m.Outline |> List.filter (fun o -> o.Substantive && (levelOf o.Id = "section" || levelOf o.Id = "argument"))

let gapsFor (m: Model) (id: string) = m.Gaps |> List.filter (fun g -> g.OutlineIds |> List.exists (isUnder id))

let exhibitsFor (m: Model) (id: string) = m.Exhibits |> List.filter (fun e -> e.OutlineIds |> List.exists (isUnder id))

/// An item is evidenced when it or any descendant has a trace row.
let hasEvidence (m: Model) (byOutline: Map<string, TraceRow list>) (o: OutlineItem) =
    (o :: descendantsOf m o.Id) |> List.exists (fun x -> not (List.isEmpty (traceFor byOutline x.Id)))

type Coverage =
    { Substantive: int
      Evidenced: int
      GapOnly: int
      Unsupported: OutlineItem list }

let coverage (m: Model) : Coverage =
    let byOutline = traceByOutline m
    let items = substantive m
    let evidenced, rest = items |> List.partition (hasEvidence m byOutline)
    let gapOnly, unsupported = rest |> List.partition (fun o -> not (List.isEmpty (gapsFor m o.Id)))
    { Substantive = items.Length; Evidenced = evidenced.Length; GapOnly = gapOnly.Length; Unsupported = unsupported }

type FinalDisposition = { Research: ResearchItem; Disposition: string; Reason: string; OutlineIds: string list; Orphan: bool }

let private reviewerLabel =
    Map.ofList
        [ "main-report", "Used in the main report"
          "appendix", "Used in an appendix"
          "supporting-evidence", "Supporting evidence only"
          "duplicated-elsewhere", "Duplicated elsewhere"
          "superseded", "Superseded"
          "excluded", "Excluded with justification"
          "needs-investigation", "Requires additional investigation" ]

let dispositions (m: Model) : FinalDisposition list =
    let overrides = m.Overrides |> List.map (fun o -> o.ResearchId, o) |> Map.ofList
    let rowsByResearch = m.Trace |> List.groupBy (fun t -> researchIdOfRef t.Ref) |> Map.ofList

    m.Research
    |> List.map (fun r ->
        let rows = rowsByResearch |> Map.tryFind r.Id |> Option.defaultValue []
        let ids = rows |> List.map (fun t -> t.OutlineId) |> List.distinct |> List.sort
        let usedIn = if ids.IsEmpty then "" else " Traced to " + (ids |> List.truncate 8 |> String.concat ", ") + (if ids.Length > 8 then sprintf " and %d more." (ids.Length - 8) else ".")
        let mainStrong = rows |> List.exists (fun t -> not (isAppendix t.OutlineId) && strongRelations.Contains t.Relation)
        let appendix = rows |> List.exists (fun t -> isAppendix t.OutlineId)
        let make d reason orphan = { Research = r; Disposition = d; Reason = reason; OutlineIds = ids; Orphan = orphan }

        match Map.tryFind r.Id overrides with
        | Some o -> make o.Disposition (o.Reason + usedIn) false
        | None when r.Disposition = "superseded" || r.Disposition = "duplicated-elsewhere" ->
            make reviewerLabel[r.Disposition] (r.DispositionReason + usedIn) false
        | None when mainStrong -> make "Used in the main report" (r.DispositionReason + usedIn) false
        | None when appendix -> make "Used in an appendix" (r.DispositionReason + usedIn) false
        | None when not rows.IsEmpty -> make "Supporting evidence only" (r.DispositionReason + usedIn) false
        | None ->
            let label = reviewerLabel |> Map.tryFind r.Disposition |> Option.defaultValue "Unassigned"
            let orphan = r.Disposition = "main-report" || r.Disposition = "appendix" || label = "Unassigned"
            make label r.DispositionReason orphan)

/// Chapter-level dependency edges (chapter -> chapters it depends on), lifted from every item inside the chapter.
let chapterOf (id: string) =
    let parts = id.Split '.'
    if parts.Length >= 2 then parts[0] + "." + parts[1] else id

let chapterDependencies (m: Model) : Map<string, string list> =
    let chapters = m.Outline |> List.filter (fun o -> levelOf o.Id = "chapter") |> List.map (fun o -> o.Id)
    let chapterSet = Set.ofList chapters

    chapters
    |> List.map (fun c ->
        let deps =
            m.Outline
            |> List.filter (fun o -> isUnder c o.Id)
            |> List.collect (fun o -> o.DependsOn)
            |> List.collect (fun d ->
                if levelOf d = "part" then chapters |> List.filter (isUnder d) else [ chapterOf d ])
            |> List.filter (fun d -> d <> c && chapterSet.Contains d)
            |> List.distinct
            |> List.sort
        c, deps)
    |> Map.ofList

/// Topological waves: wave 1 has no upstream chapters. Returns None for chapters on a cycle.
let waves (deps: Map<string, string list>) : Map<string, int option> =
    let rec assign (known: Map<string, int>) =
        let next =
            deps
            |> Map.toList
            |> List.filter (fun (c, ds) -> not (known.ContainsKey c) && ds |> List.forall known.ContainsKey)
            |> List.map (fun (c, ds) -> c, (if ds.IsEmpty then 1 else 1 + (ds |> List.map (fun d -> known[d]) |> List.max)))
        if next.IsEmpty then known else assign (next |> List.fold (fun k (c, w) -> Map.add c w k) known)

    let known = assign Map.empty
    deps |> Map.map (fun c _ -> Map.tryFind c known)

let wordsOf (m: Model) (id: string) =
    m.Outline |> List.filter (fun o -> isUnder id o.Id && levelOf o.Id = "section") |> List.sumBy (fun o -> o.Words)

/// Findings that are not flagged as restating another finding or document.
let uniqueFindings (m: Model) = m.Research |> List.collect (fun r -> r.Findings) |> List.filter (fun f -> f.Restates.Trim() = "")

let permalink (m: Model) (path: string) (lineStart: int) (lineEnd: int) =
    let anchor = if lineStart <= 0 then "" elif lineEnd > lineStart then sprintf "#L%d-L%d" lineStart lineEnd else sprintf "#L%d" lineStart
    sprintf "https://github.com/%s/blob/%s/%s%s" m.Baseline.Repository m.Baseline.Commit path anchor

// ---------------------------------------------------------------- governing findings

let governingByOutline (m: Model) = m.Governing |> List.map (fun g -> g.OutlineId, g) |> List.distinctBy fst |> Map.ofList

/// A gap is attached to an item when it is registered on the item, an ancestor or a descendant.
let gapAttached (m: Model) (id: string) = m.Gaps |> List.exists (fun g -> g.OutlineIds |> List.exists (fun x -> isUnder id x || isUnder x id))

// ---------------------------------------------------------------- evidence strength

/// Document types that re-work existing material; they never add an independent supporting document.
let derivativeDocTypes = set [ "synthesis"; "validation-qa"; "process-log"; "index"; "plan-protocol" ]

let private strengthOrder = [ "gap"; "low"; "low-medium"; "medium"; "medium-high"; "high" ]

/// Position on the strength scale; -1 for a value outside it.
let strengthRank (s: string) = strengthOrder |> List.tryFindIndex ((=) s) |> Option.defaultValue -1

let private best (xs: string list) = xs |> List.filter (fun x -> strengthRank x >= 0) |> List.sortByDescending strengthRank |> List.tryHead

/// The document behind a trace row when the row counts as independent support: relation `supports`, a finding that
/// restates nothing, a document that is not derivative and not internal process material.
let independentSupport (findings: Map<string, ResearchItem * Finding>) (t: TraceRow) =
    match t.Relation, Map.tryFind t.Ref findings with
    | "supports", Some(r, f) when f.Restates.Trim() = "" && not (derivativeDocTypes.Contains r.DocType) && r.CommercialScope <> "internal-process" -> Some r
    | _ -> None

type EvidenceStrength =
    { OutlineId: string
      Declared: string
      Ceiling: string
      Rows: int
      Independent: ResearchItem list
      Commercial: int }

/// 0 independent documents -> low (gap when there are no rows at all and a gap is attached); 1 -> medium;
/// 2 or more -> the best evidence quality among those documents.
let ceilingOf (independent: ResearchItem list) (rows: int) (hasGap: bool) =
    match independent with
    | [] -> if rows = 0 && hasGap then "gap" else "low"
    | [ _ ] -> "medium"
    | docs -> docs |> List.map (fun r -> r.Quality) |> best |> Option.defaultValue "low"

/// Strength figures for every outline item. Arguments are measured on their own rows; parts, chapters and sections on
/// the rows of their subtree, with a ceiling equal to the best ceiling among their substantive arguments.
let evidenceStrength (m: Model) : Map<string, EvidenceStrength> =
    let findings = findingsById m
    let byOutline = traceByOutline m
    let measure (o: OutlineItem) (rows: TraceRow list) (ceiling: string option) =
        let docs = rows |> List.choose (independentSupport findings) |> List.distinctBy (fun r -> r.Id) |> List.sortBy (fun r -> r.Id)
        { OutlineId = o.Id
          Declared = o.Strength
          Ceiling = ceiling |> Option.defaultWith (fun () -> ceilingOf docs rows.Length (gapAttached m o.Id))
          Rows = rows.Length
          Independent = docs
          Commercial = docs |> List.filter (fun r -> r.CommercialScope = "echelon-commercial") |> List.length }
    let arguments =
        m.Outline |> List.filter (fun o -> levelOf o.Id = "argument") |> List.map (fun o -> o.Id, measure o (traceFor byOutline o.Id) None) |> Map.ofList
    m.Outline
    |> List.filter (fun o -> levelOf o.Id <> "argument")
    |> List.map (fun o ->
        let subtree = m.Outline |> List.filter (fun x -> isUnder o.Id x.Id)
        let ceiling = subtree |> List.filter (fun x -> x.Substantive && levelOf x.Id = "argument") |> List.map (fun x -> arguments[x.Id].Ceiling) |> best
        o.Id, measure o (subtree |> List.collect (fun x -> traceFor byOutline x.Id)) ceiling)
    |> List.fold (fun acc (k, v) -> Map.add k v acc) arguments

/// Substantive arguments whose declared strength is above their ceiling.
let overstated (m: Model) =
    let table = evidenceStrength m
    m.Outline
    |> List.filter (fun o -> o.Substantive && levelOf o.Id = "argument" && strengthRank o.Strength > strengthRank table[o.Id].Ceiling)
    |> List.map (fun o -> table[o.Id])

// ---------------------------------------------------------------- placements and reading order

/// Usable placements: the first one per chapter, where the chapter and the target part both exist.
let effectivePlacements (m: Model) =
    let outline = outlineById m
    m.Placements
    |> List.filter (fun p -> levelOf p.Id = "chapter" && outline.ContainsKey p.Id && levelOf p.PlacedIn = "part" && outline.ContainsKey p.PlacedIn)
    |> List.distinctBy (fun p -> p.Id)

/// The part in whose file an item is printed (its own part unless its chapter is relocated).
let placedPart (m: Model) : string -> string =
    let placed = effectivePlacements m |> List.map (fun p -> p.Id, p.PlacedIn) |> Map.ofList
    fun id -> placed |> Map.tryFind (chapterOf id) |> Option.defaultValue (partOf id)

type ReadingEntry =
    | Native of OutlineItem
    | Relocated of OutlineItem * Placement
    | Pointer of OutlineItem * Placement

let private entryChapter (e: ReadingEntry) =
    match e with
    | Native ch
    | Relocated(ch, _) -> Some ch.Id
    | Pointer _ -> None

/// Chapters of each part in reading order. A relocated chapter is entered after its `after` chapter in the target part
/// (resolved transitively when `after` is itself relocated there) or last; its original position keeps a pointer.
let partLayout (m: Model) : (OutlineItem * ReadingEntry list) list =
    let outline = outlineById m
    let placements = effectivePlacements m
    let byId = placements |> List.map (fun p -> p.Id, p) |> Map.ofList
    let insertAfter (after: string) (entry: ReadingEntry) (entries: ReadingEntry list) =
        entries |> List.collect (fun e -> if entryChapter e = Some after then [ e; entry ] else [ e ])
    let rec place (entries: ReadingEntry list) (pending: Placement list) =
        let present = entries |> List.choose entryChapter |> Set.ofList
        match pending |> List.tryFind (fun p -> p.After = "" || present.Contains p.After) with
        | Some p ->
            let entry = if p.PlacedIn = partOf p.Id then Native outline[p.Id] else Relocated(outline[p.Id], p)
            place (if p.After = "" then entries @ [ entry ] else insertAfter p.After entry entries) (pending |> List.filter (fun x -> x.Id <> p.Id))
        | None -> entries @ (pending |> List.map (fun p -> Relocated(outline[p.Id], p)))
    m.Outline
    |> List.filter (fun o -> levelOf o.Id = "part")
    |> List.map (fun part ->
        let own =
            childrenOf m part.Id
            |> List.choose (fun ch ->
                match Map.tryFind ch.Id byId with
                | Some p when p.PlacedIn = part.Id -> None
                | Some p -> Some(Pointer(ch, p))
                | None -> Some(Native ch))
        part, place own (placements |> List.filter (fun p -> p.PlacedIn = part.Id)))

/// Chapters in reading order (pointers excluded).
let chaptersInReadingOrder (m: Model) =
    partLayout m |> List.collect (fun (_, entries) -> entries |> List.choose (fun e -> match e with | Native ch | Relocated(ch, _) -> Some ch | Pointer _ -> None))

/// Planned words printed in each part: its placed chapters plus the pointers left behind by chapters relocated away.
let placedPartWords (m: Model) : Map<string, int> =
    partLayout m
    |> List.map (fun (part, entries) ->
        part.Id,
        entries
        |> List.sumBy (fun e ->
            match e with
            | Native ch
            | Relocated(ch, _) -> wordsOf m ch.Id
            | Pointer(_, p) -> p.PointerWords))
    |> Map.ofList

/// Placement chains that never reach a fixed chapter: each chapter's `after` leads back to itself.
let placementCycles (m: Model) =
    let byId = effectivePlacements m |> List.map (fun p -> p.Id, p) |> Map.ofList
    let rec loops (start: string) (seen: Set<string>) (current: string) =
        match Map.tryFind current byId with
        | Some p when p.After = start -> true
        | Some p when p.After <> "" && not (seen.Contains p.After) -> loops start (Set.add current seen) p.After
        | _ -> false
    byId |> Map.toList |> List.map fst |> List.filter (fun id -> loops id Set.empty id)

// ---------------------------------------------------------------- drafts

type DraftMarker = { OutlineId: string; Findings: string list }

type Draft = { Path: string; Chapter: string; Words: int; Markers: DraftMarker list }

let private markerPattern = System.Text.RegularExpressions.Regex(@"\[\[\s*([^|\]\s]+)\s*\|\s*([^\]]*)\]\]")

/// Claim markers of the form `[[DAF-02.05.03.02 | R-MIS-090-F01, R-MIS-202-F02]]`.
let draftMarkers (text: string) =
    markerPattern.Matches text
    |> Seq.map (fun x ->
        { OutlineId = x.Groups[1].Value
          Findings = x.Groups[2].Value.Split([| ','; ';' |]) |> Array.map (fun f -> f.Trim()) |> Array.filter ((<>) "") |> List.ofArray })
    |> List.ofSeq

let drafts (m: Model) : Draft list =
    m.Drafts
    |> Map.toList
    |> List.map (fun (path, text) ->
        let name = path.Substring(path.LastIndexOf '/' + 1)
        { Path = path
          Chapter = name.Substring(0, name.Length - 3)
          Words = markerPattern.Replace(text, " ").Split([| ' '; '\n'; '\r'; '\t' |], System.StringSplitOptions.RemoveEmptyEntries).Length
          Markers = draftMarkers text })
