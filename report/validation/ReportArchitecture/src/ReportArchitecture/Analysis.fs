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
