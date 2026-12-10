/// Pure validation rules. Each rule returns issues; nothing here touches the file system.
module ReportArchitecture.Validate

open System.Text.RegularExpressions
open ReportArchitecture.Domain
open ReportArchitecture.Analysis

let private err code fmt = Printf.ksprintf (fun s -> { Severity = Error; Code = code; Message = s }) fmt
let private warn code fmt = Printf.ksprintf (fun s -> { Severity = Warning; Code = code; Message = s }) fmt

let private duplicates (xs: string list) = xs |> List.countBy id |> List.filter (fun (_, n) -> n > 1) |> List.map fst

let private outlineIdPattern = Regex(@"^DAF-(\d\d|AP)(\.\d\d){0,3}$")
let private qualities = set [ "high"; "medium-high"; "medium"; "low-medium"; "low" ]
let private strengths = qualities + set [ "gap" ]
let private readiness = set [ "ready"; "ready-with-caveats"; "needs-research"; "blocked" ]
let private gapClasses = set [ "critical"; "significant"; "desirable"; "optional" ]
let private contradictionStatuses = set [ "resolved"; "disclosed"; "open" ]

/// Markdown documents outside report/ that must appear in the research inventory.
let substantivePaths (m: Model) =
    m.Files |> Map.toList |> List.map fst |> List.filter (fun p -> p.EndsWith ".md" && not (p.StartsWith "report/"))

/// True when the path is a tracked file or a directory that holds tracked files.
let pathExists (m: Model) (p: string) =
    let dir = p.TrimEnd('/') + "/"
    m.Files.ContainsKey p || (p.Trim() <> "" && m.Files |> Map.exists (fun f _ -> f.StartsWith dir))

let outlineRules (m: Model) =
    let ids = m.Outline |> List.map (fun o -> o.Id)
    let known = Set.ofList ids

    [ yield! duplicates ids |> List.map (err "OUT-01" "duplicate outline id %s")
      for o in m.Outline do
          if not (outlineIdPattern.IsMatch o.Id) then yield err "OUT-02" "malformed outline id %s" o.Id
          match parentOf o.Id with
          | Some p when not (known.Contains p) -> yield err "OUT-03" "%s has no parent %s" o.Id p
          | _ -> ()
          if o.Title.Trim() = "" then yield err "OUT-04" "%s has no title" o.Id
          for d in o.DependsOn do
              if not (known.Contains d) then yield err "OUT-05" "%s depends on unknown item %s" o.Id d
          if levelOf o.Id = "section" && o.Substantive then
              if o.Purpose.Trim() = "" then yield err "OUT-06" "%s has no editorial purpose" o.Id
              if o.Questions.IsEmpty then yield err "OUT-07" "%s lists no questions" o.Id
              if not (strengths.Contains o.Strength) then yield err "OUT-08" "%s has invalid evidence strength '%s'" o.Id o.Strength
              if not (readiness.Contains o.Readiness) then yield err "OUT-09" "%s has invalid readiness '%s'" o.Id o.Readiness
              if o.Words <= 0 then yield err "OUT-10" "%s has no estimated word count" o.Id
          if levelOf o.Id = "argument" && o.Substantive && not (strengths.Contains o.Strength) then
              yield err "OUT-08" "%s has invalid evidence strength '%s'" o.Id o.Strength
      yield!
          waves (chapterDependencies m)
          |> Map.toList
          |> List.filter (fun (_, w) -> w.IsNone)
          |> List.map (fun (c, _) -> err "OUT-11" "chapter %s is on a dependency cycle" c) ]

let researchRules (m: Model) =
    let inventoried = m.Research |> List.map (fun r -> r.Path) |> Set.ofList
    let fids = m.Research |> List.collect (fun r -> r.Findings |> List.map (fun f -> f.Fid))
    let fidSet = Set.ofList fids
    let exists = pathExists m
    let researchIds = m.Research |> List.map (fun r -> r.Id) |> Set.ofList

    [ yield! duplicates (m.Research |> List.map (fun r -> r.Id)) |> List.map (err "RES-01" "duplicate research id %s")
      yield! duplicates (m.Research |> List.map (fun r -> r.Path)) |> List.map (err "RES-02" "document inventoried twice: %s")
      yield! duplicates fids |> List.map (err "RES-03" "duplicate finding id %s")
      yield! substantivePaths m |> List.filter (inventoried.Contains >> not) |> List.map (err "RES-04" "research document not inventoried: %s")
      for r in m.Research do
          if not (exists r.Path) then yield err "RES-05" "%s: source document missing: %s" r.Id r.Path
          for p in r.DerivedFrom @ r.Related @ r.SupersededBy @ (r.Contradictions |> List.map (fun c -> c.WithPath) |> List.filter ((<>) "")) do
              if not (exists p) then yield err "RES-06" "%s references a missing document: %s" r.Id p
          if not (qualities.Contains r.Quality) then yield err "RES-07" "%s has invalid evidence quality '%s'" r.Id r.Quality
          let lines = m.Files |> Map.tryFind r.Path |> Option.defaultValue 0
          let heads = m.Headings |> Map.tryFind r.Path |> Option.defaultValue Set.empty
          for f in r.Findings do
              if researchIdOfRef f.Fid <> r.Id || not (isFid f.Fid) then yield err "RES-08" "finding id %s does not belong to %s" f.Fid r.Id
              if f.LineStart < 1 || f.LineEnd < f.LineStart || f.LineEnd > lines then
                  yield err "RES-09" "%s: line range %d-%d outside %s (%d lines)" f.Fid f.LineStart f.LineEnd r.Path lines
              if f.Heading <> "" && not (heads.Contains(f.Heading.Trim())) then
                  yield err "RES-10" "%s: heading not found in %s: %s" f.Fid r.Path f.Heading
              if f.Restates <> "" && not (fidSet.Contains f.Restates) && not (researchIds.Contains f.Restates) && not (exists f.Restates) then
                  yield warn "RES-11" "%s: 'restates' target is neither a finding id nor a document: %s" f.Fid f.Restates
      yield!
          uniqueFindings m
          |> List.groupBy (fun f -> Text.normalise f.Statement)
          |> List.filter (fun (_, fs) -> fs.Length > 1)
          |> List.map (fun (_, fs) -> warn "RES-12" "verbatim duplicate findings not cross-referenced: %s" (fs |> List.map (fun f -> f.Fid) |> String.concat ", ")) ]

let traceRules (m: Model) =
    let research = researchById m
    let findings = findingsById m
    let outline = outlineById m
    let cov = coverage m

    [ for t in m.Trace do
          if not (outline.ContainsKey t.OutlineId) then yield err "TRC-01" "trace row points at unknown outline item %s (ref %s)" t.OutlineId t.Ref
          if not (findings.ContainsKey t.Ref || research.ContainsKey t.Ref) then yield err "TRC-02" "trace row has unknown research reference %s" t.Ref
          if not (relations.Contains t.Relation) then yield err "TRC-03" "trace row %s -> %s has invalid relation '%s'" t.Ref t.OutlineId t.Relation
          match Map.tryFind (researchIdOfRef t.Ref) research with
          | Some r when r.Supersession = "superseded" && t.Relation = "supports" ->
              yield warn "TRC-04" "%s is supported by superseded document %s" t.OutlineId r.Id
          | _ -> ()
      yield! cov.Unsupported |> List.map (fun o -> err "TRC-05" "outline item %s has neither evidence nor a registered research gap" o.Id)
      yield!
          dispositions m
          |> List.filter (fun d -> d.Orphan)
          |> List.map (fun d -> err "TRC-06" "orphaned research: %s (%s) is marked '%s' but nothing in the outline uses it" d.Research.Id d.Research.Path d.Research.Disposition) ]

let registerRules (m: Model) =
    let outline = outlineById m
    let research = researchById m
    let findings = findingsById m
    let gapIds = m.Gaps |> List.map (fun g -> g.Id) |> Set.ofList
    let resolves (r: string) = findings.ContainsKey r || research.ContainsKey r || pathExists m r
    let unknownOutline code owner ids = ids |> List.filter (outline.ContainsKey >> not) |> List.map (fun o -> err code "%s references unknown outline item %s" owner o)

    [ yield! duplicates (m.Exhibits |> List.map (fun e -> e.Id)) |> List.map (err "EXH-01" "duplicate exhibit id %s")
      for e in m.Exhibits do
          yield! unknownOutline "EXH-02" e.Id e.OutlineIds
          if e.OutlineIds.IsEmpty then yield err "EXH-03" "exhibit %s is not attached to the outline" e.Id
          yield! e.Sources |> List.filter (resolves >> not) |> List.map (err "EXH-04" "exhibit %s cites a missing source %s" e.Id)
      yield! duplicates (m.Gaps |> List.map (fun g -> g.Id)) |> List.map (err "GAP-01" "duplicate gap id %s")
      for g in m.Gaps do
          yield! unknownOutline "GAP-02" g.Id g.OutlineIds
          if not (gapClasses.Contains g.Class) then yield err "GAP-03" "gap %s has invalid class '%s'" g.Id g.Class
          if g.Class = "critical" && g.Disclosure.Trim() = "" then yield err "GAP-04" "critical gap %s has no disclosure statement" g.Id
      yield! duplicates (m.Contradictions |> List.map (fun c -> c.Id)) |> List.map (err "CON-01" "duplicate contradiction id %s")
      for c in m.Contradictions do
          yield! unknownOutline "CON-02" c.Id c.OutlineIds
          if not (contradictionStatuses.Contains c.Status) then yield err "CON-03" "contradiction %s has invalid status '%s'" c.Id c.Status
          if c.Status = "open" && (c.GapIds.IsEmpty || c.GapIds |> List.exists (gapIds.Contains >> not)) then
              yield err "CON-04" "open contradiction %s is not tied to a registered research gap" c.Id
          yield! c.Refs |> List.filter (resolves >> not) |> List.map (err "CON-05" "contradiction %s cites a missing reference %s" c.Id)
          if c.Status = "open" && c.Reread.IsNone then yield warn "CON-06" "open contradiction %s has no primary-source re-read recorded" c.Id
      for s in m.Syntheses do
          yield! unknownOutline "SYN-01" s.Id s.OutlineIds
          yield! s.Constituents |> List.filter (resolves >> not) |> List.map (err "SYN-02" "synthesis %s cites a missing constituent %s" s.Id)
          if (s.Constituents |> List.map researchIdOfRef |> List.distinct).Length < 2 then
              yield err "SYN-03" "synthesis %s does not combine at least two research documents" s.Id
          if s.Limitations.Trim() = "" || s.Competing.Trim() = "" then yield err "SYN-04" "synthesis %s lacks limitations or competing explanations" s.Id
      for o in m.Overrides do
          if not (research.ContainsKey o.ResearchId) then yield err "DSP-01" "disposition override for unknown research id %s" o.ResearchId ]

let evidenceBases =
    set
        [ "statute-or-regulator"; "filed-document"; "first-party-documentation"; "vendor-claim"; "computed-from-public-data"; "web-observation"
          "secondary-report"; "model-estimate"; "desk-legal-reading"; "editorial" ]

let private governingDerivative = set [ "validation-qa"; "synthesis"; "index"; "process-log" ]

let governingRules (m: Model) =
    let outline = outlineById m
    let findings = findingsById m
    let byOutline = traceByOutline m
    let entries = governingByOutline m
    let parts = m.Outline |> List.filter (fun o -> levelOf o.Id = "part") |> List.map (fun o -> o.Id)

    [ yield! parts |> List.filter (m.GoverningParts.Contains >> not) |> List.map (fun p -> warn "GOV-00" "no governing-finding file yet for %s (report/canonical/governing/%s.json)" p p)
      for o in m.Outline do
          if o.Substantive && levelOf o.Id = "argument" && m.GoverningParts.Contains(partOf o.Id) && not (entries.ContainsKey o.Id) then
              yield err "GOV-01" "argument %s has no governing-finding entry" o.Id
      yield! duplicates (m.Governing |> List.map (fun g -> g.OutlineId)) |> List.map (err "GOV-07" "more than one governing-finding entry for %s")
      for g in m.Governing do
          let rows = traceFor byOutline g.OutlineId
          if not (outline.ContainsKey g.OutlineId) || levelOf g.OutlineId <> "argument" then
              yield err "GOV-07" "governing-finding entry for '%s', which is not an argument in the outline" g.OutlineId
          if not (evidenceBases.Contains g.Basis) then yield err "GOV-04" "%s has invalid evidence_basis '%s'" g.OutlineId g.Basis
          if g.Governing = "" then
              if g.Basis <> "editorial" && not (gapAttached m g.OutlineId) then
                  yield warn "GOV-05" "%s has no governing finding, is not editorial and has no research gap attached" g.OutlineId
          else
              match Map.tryFind g.Governing findings with
              | None -> yield err "GOV-02" "%s: governing finding %s is not in the inventory" g.OutlineId g.Governing
              | Some(r, f) ->
                  if not (rows |> List.exists (fun t -> t.Ref = g.Governing && (t.Relation = "supports" || t.Relation = "qualifies"))) then
                      yield err "GOV-03" "%s: governing finding %s is not traced to it as supports or qualifies" g.OutlineId g.Governing
                  let derivative = f.Restates.Trim() <> "" || governingDerivative.Contains r.DocType
                  if derivative && rows |> List.exists (fun t -> (independentSupport findings t).IsSome) then
                      yield warn "GOV-06" "%s: governing finding %s is a restatement or comes from a %s document although a non-derivative supporting finding is traced" g.OutlineId g.Governing r.DocType ]

let strengthRules (m: Model) =
    let table = evidenceStrength m
    [ yield!
          overstated m
          |> List.map (fun (s: EvidenceStrength) ->
              err "STR-01" "%s declares strength '%s' above its ceiling '%s' (%d independent supporting documents, %d rows)" s.OutlineId s.Declared s.Ceiling s.Independent.Length s.Rows)
      for o in m.Outline do
          let level = levelOf o.Id
          let hasArguments = m.Outline |> List.exists (fun x -> x.Substantive && levelOf x.Id = "argument" && isUnder o.Id x.Id)
          if (level = "section" || level = "chapter") && hasArguments && strengthRank o.Strength > strengthRank table[o.Id].Ceiling then
              yield warn "STR-02" "%s %s declares strength '%s' above the best ceiling among its arguments '%s'" level o.Id o.Strength table[o.Id].Ceiling ]

let placementRules (m: Model) =
    let outline = outlineById m
    let placed = placedPart m
    [ yield! duplicates (m.Placements |> List.map (fun p -> p.Id)) |> List.map (err "PLC-03" "chapter %s is placed more than once")
      yield! placementCycles m |> List.map (err "PLC-05" "placement of %s is on a cycle of 'after' references")
      for p in m.Placements do
          if not (outline.ContainsKey p.Id) then yield err "PLC-01" "placement of unknown outline item %s" p.Id
          elif levelOf p.Id <> "chapter" then yield err "PLC-02" "placement of %s, which is not a chapter" p.Id
          if not (outline.ContainsKey p.PlacedIn) || levelOf p.PlacedIn <> "part" then yield err "PLC-01" "%s is placed in unknown part '%s'" p.Id p.PlacedIn
          if p.After <> "" then
              if not (outline.ContainsKey p.After) || levelOf p.After <> "chapter" then yield err "PLC-01" "%s is placed after unknown chapter '%s'" p.Id p.After
              elif placed p.After <> p.PlacedIn then yield err "PLC-04" "%s is placed after %s, which is not printed in %s" p.Id p.After p.PlacedIn ]

let riskCategories =
    [ "defamation-or-misleading"; "copyright-source-use"; "privacy-personal-data"; "access-restrictions"; "regulatory-interpretation"; "commercial-conflict"
      "competitive-claim"; "product-misrepresentation"; "financial-model-limits" ]

let riskDispositions =
    [ "publish-as-written"; "publish-with-qualification"; "rewrite"; "seek-additional-evidence"; "offer-right-of-reply"; "exclude-from-public-edition" ]

let calculationStatuses = [ "reproduced"; "reproduced-with-difference"; "not-reproducible" ]

let namedPartyPhrase = "Named-party statement"

let riskRules (m: Model) =
    let outline = outlineById m
    let research = researchById m
    let findings = findingsById m
    let contradictions = m.Contradictions |> List.map (fun c -> c.Id) |> Set.ofList
    let resolves (r: string) = findings.ContainsKey r || research.ContainsKey r || contradictions.Contains r
    let covered (id: string) = m.Risks |> List.exists (fun r -> r.OutlineIds |> List.exists (fun x -> isUnder x id || isUnder id x))

    [ yield! duplicates (m.Risks |> List.map (fun r -> r.Id)) |> List.map (err "PRR-01" "duplicate publication risk id %s")
      for r in m.Risks do
          yield! r.OutlineIds @ (if r.Chapter = "" then [] else [ r.Chapter ]) |> List.distinct |> List.filter (outline.ContainsKey >> not) |> List.map (err "PRR-02" "%s references unknown outline item %s" r.Id)
          yield! r.Supporting @ r.Contrary |> List.distinct |> List.filter (resolves >> not) |> List.map (err "PRR-03" "%s cites unknown reference %s" r.Id)
          if not (List.contains r.Category riskCategories) then yield err "PRR-04" "%s has invalid category '%s'" r.Id r.Category
          if not (List.contains r.Disposition riskDispositions) then yield err "PRR-04" "%s has invalid disposition '%s'" r.Id r.Disposition
          if not (qualities.Contains r.Strength) then yield err "PRR-04" "%s has invalid strength '%s'" r.Id r.Strength
      if not m.Risks.IsEmpty then
          for o in m.Outline do
              if o.Limitations.Contains namedPartyPhrase && not (covered o.Id) then
                  yield err "PRR-05" "%s carries a named-party statement but no publication risk entry covers it" o.Id ]

let calculationRules (m: Model) =
    let outline = outlineById m
    let research = researchById m
    let findings = findingsById m
    [ yield! duplicates (m.Calculations |> List.map (fun c -> c.Id)) |> List.map (err "CAL-04" "duplicate calculation id %s")
      for c in m.Calculations do
          yield! c.OutlineIds |> List.filter (outline.ContainsKey >> not) |> List.map (err "CAL-01" "%s references unknown outline item %s" c.Id)
          yield! c.Refs |> List.filter (fun r -> not (findings.ContainsKey r || research.ContainsKey r)) |> List.map (err "CAL-01" "%s cites unknown reference %s" c.Id)
          yield! c.Inputs |> List.filter (pathExists m >> not) |> List.map (err "CAL-02" "%s: input path does not exist: %s" c.Id)
          if not (List.contains c.Status calculationStatuses) then yield err "CAL-03" "%s has invalid status '%s'" c.Id c.Status ]

/// Rules for hand-written chapter drafts. Every message starts with the draft's path.
let draftRules (m: Model) =
    let outline = outlineById m
    let findings = findingsById m
    let byOutline = traceByOutline m
    let governing = governingByOutline m
    [ for d in drafts m do
          let cited = d.Markers |> List.collect (fun x -> x.Findings) |> Set.ofList
          let tagged = d.Markers |> List.map (fun x -> x.OutlineId) |> List.distinct
          if not (outline.ContainsKey d.Chapter) || levelOf d.Chapter <> "chapter" then
              yield err "DRF-06" "%s: file name is not a chapter identifier in the outline" d.Path
          for x in d.Markers do
              if not (outline.ContainsKey x.OutlineId) then
                  yield err "DRF-01" "%s: marker names unknown outline item %s" d.Path x.OutlineId
              if x.Findings.IsEmpty then yield err "DRF-02" "%s: marker for %s cites no finding" d.Path x.OutlineId
              for f in x.Findings do
                  if not (findings.ContainsKey f) then yield err "DRF-02" "%s: marker for %s cites unknown finding %s" d.Path x.OutlineId f
                  elif outline.ContainsKey x.OutlineId && not (traceFor byOutline x.OutlineId |> List.exists (fun t -> t.Ref = f)) then
                      yield err "DRF-03" "%s: finding %s is cited for %s but is not traced to it" d.Path f x.OutlineId
          for id in tagged do
              match Map.tryFind id governing with
              | Some g when g.Governing <> "" && not (cited.Contains g.Governing) ->
                  yield warn "DRF-04" "%s: tags %s but never cites its governing finding %s" d.Path id g.Governing
              | _ -> ()
          for o in m.Outline do
              if o.Substantive && levelOf o.Id = "argument" && isUnder d.Chapter o.Id && not (List.contains o.Id tagged) then
                  yield warn "DRF-05" "%s: argument %s has no marker in the draft" d.Path o.Id ]

let loadRules (m: Model) = m.LoadErrors |> List.map (err "LOAD-01" "optional canonical file could not be read: %s")

let private permalinkPattern = Regex(@"^https://github\.com/([^/]+/[^/]+)/blob/([0-9a-f]{40})/([^#]+)(?:#L(\d+)(?:-L(\d+))?)?$")

/// Checks every Markdown link in the report documents (path -> content). External URLs are not fetched.
let linkRules (m: Model) (docs: Map<string, string>) =
    let anchors = docs |> Map.map (fun _ text -> Text.headingSlugs text + Text.explicitAnchors text)

    let resolve (fromPath: string) (target: string) =
        let dir = match fromPath.LastIndexOf '/' with | -1 -> "" | i -> fromPath.Substring(0, i)
        (dir.Split('/') |> List.ofArray) @ (target.Split('/') |> List.ofArray)
        |> List.fold (fun acc seg ->
            match seg, acc with
            | ("" | "."), _ -> acc
            | "..", _ :: rest -> rest
            | "..", [] -> [ ".." ]
            | s, _ -> s :: acc) []
        |> List.rev
        |> String.concat "/"

    [ for KeyValue(path, text) in docs do
          for link in Text.links text do
              let m' = permalinkPattern.Match link
              if m'.Success && m'.Groups[1].Value = m.Baseline.Repository then
                  let target = System.Uri.UnescapeDataString m'.Groups[3].Value
                  if m'.Groups[2].Value <> m.Baseline.Commit then yield err "LNK-01" "%s: permalink not pinned to the baseline commit: %s" path link
                  match Map.tryFind target m.Files with
                  | None -> yield err "LNK-02" "%s: permalink target missing: %s" path target
                  | Some lines ->
                      let last = [ m'.Groups[4].Value; m'.Groups[5].Value ] |> List.filter ((<>) "") |> List.map int |> List.fold max 0
                      if last > lines then yield err "LNK-03" "%s: permalink line %d beyond end of %s (%d lines)" path last target lines
              elif link.StartsWith "http://" || link.StartsWith "https://" || link.StartsWith "mailto:" then
                  ()
              else
                  let file, anchor = match link.IndexOf '#' with | -1 -> link, "" | i -> link.Substring(0, i), link.Substring(i + 1)
                  let target = if file = "" then path else resolve path (System.Uri.UnescapeDataString file)
                  if not (pathExists m target || docs.ContainsKey target) then
                      yield err "LNK-04" "%s: broken relative link %s" path link
                  elif anchor <> "" && docs.ContainsKey target && not (anchors[target].Contains anchor) then
                      yield err "LNK-05" "%s: missing anchor #%s in %s" path anchor target ]

let all (m: Model) (docs: Map<string, string>) : Issue list =
    outlineRules m @ researchRules m @ traceRules m @ registerRules m @ loadRules m @ governingRules m @ strengthRules m @ placementRules m @ riskRules m
    @ calculationRules m @ draftRules m @ linkRules m docs
