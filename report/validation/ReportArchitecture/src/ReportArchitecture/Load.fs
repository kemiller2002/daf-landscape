/// Reads the canonical representation under report/canonical into the immutable model.
module ReportArchitecture.Load

open System
open System.Diagnostics
open System.IO
open System.Text.Json
open ReportArchitecture.Domain

let private prop (e: JsonElement) (k: string) =
    match e.ValueKind = JsonValueKind.Object, e.TryGetProperty k with
    | true, (true, v) -> Some v
    | _ -> None

let private str e k =
    match prop e k with
    | Some v when v.ValueKind = JsonValueKind.String -> v.GetString()
    | Some v when v.ValueKind = JsonValueKind.Number -> v.GetRawText()
    | _ -> ""

let private int' e k =
    match prop e k with
    | Some v when v.ValueKind = JsonValueKind.Number -> v.GetInt32()
    | _ -> 0

let private boolOr d e k =
    match prop e k with
    | Some v when v.ValueKind = JsonValueKind.True -> true
    | Some v when v.ValueKind = JsonValueKind.False -> false
    | _ -> d

let private arr e k =
    match prop e k with
    | Some v when v.ValueKind = JsonValueKind.Array -> v.EnumerateArray() |> List.ofSeq
    | _ -> []

let private strs e k =
    arr e k |> List.choose (fun v -> if v.ValueKind = JsonValueKind.String then Some(v.GetString()) else None)

let private parse (text: string) = JsonDocument.Parse(text).RootElement.Clone()

let private finding e =
    { Fid = str e "fid"
      Statement = str e "statement"
      ClaimClass = str e "claim_class"
      Quality = str e "evidence_quality"
      Heading = str e "heading"
      LineStart = int' e "line_start"
      LineEnd = int' e "line_end"
      Sources = str e "sources"
      Caveat = str e "caveat"
      Restates = str e "restates" }

let private research batch e : ResearchItem =
    { Id = str e "id"
      Path = str e "path"
      Batch = batch
      Subject = str e "subject"
      DocType = str e "doc_type"
      ResearchDate = str e "research_date"
      Quality = str e "evidence_quality"
      CommercialScope = str e "commercial_scope"
      Topics = strs e "topics"
      OriginalSources = arr e "original_sources" |> List.map (fun s -> { Name = str s "name"; Kind = str s "kind"; Ref = str s "ref" })
      DerivedFrom = strs e "derived_from"
      Related = strs e "related"
      Contradictions = arr e "contradictions" |> List.map (fun c -> { WithPath = str c "with_path"; Description = str c "description" })
      Supersession = str e "supersession"
      SupersededBy = strs e "superseded_by"
      Limitations = str e "limitations"
      Disposition = str e "disposition"
      DispositionReason = str e "disposition_reason"
      Findings = arr e "findings" |> List.map finding }

let private outline e : OutlineItem =
    { Id = str e "id"
      Title = str e "title"
      Purpose = str e "purpose"
      Questions = strs e "questions"
      Arguments = strs e "arguments"
      Contradictory = str e "contradictory"
      Strength = str e "strength"
      Limitations = str e "limitations"
      DependsOn = strs e "depends_on"
      Words = int' e "words"
      Readiness = str e "readiness"
      Scope = str e "scope"
      ClaimClass = str e "claim_class"
      Substantive = boolOr true e "substantive"
      Exclusions = str e "exclusions"
      Acceptance = strs e "acceptance"
      Reviews = strs e "reviews" }

let private exhibit e : Exhibit =
    { Id = str e "id"
      OutlineIds = strs e "outline_ids"
      Title = str e "title"
      Purpose = str e "purpose"
      RequiredData = str e "required_data"
      Sources = strs e "sources"
      Method = str e "method"
      Format = str e "format"
      Readiness = str e "readiness"
      AdditionalWork = str e "additional_work" }

let private gap e : Gap =
    { Id = str e "id"
      Class = str e "class"
      Title = str e "title"
      OutlineIds = strs e "outline_ids"
      ExistingEvidence = str e "existing_evidence"
      Question = str e "question"
      Investigation = str e "investigation"
      Disclosure = str e "disclosure"
      CompensatingEvidence = str e "compensating_evidence"
      WouldChange = str e "would_change" }

let private contradiction e : Contradiction =
    { Id = str e "id"
      Topic = str e "topic"
      Sides = strs e "sides"
      Refs = strs e "refs"
      Status = str e "status"
      Governing = str e "governing"
      OutlineIds = strs e "outline_ids"
      GapIds = strs e "gap_ids"
      Reread = prop e "reread" |> Option.filter (fun r -> r.ValueKind = JsonValueKind.Object) |> Option.map (fun r -> { Date = str r "date"; Sources = strs r "sources"; Result = str r "result" }) }

let private governing e : GoverningEntry =
    { OutlineId = str e "outline_id"
      Governing = (str e "governing").Trim()
      Note = str e "governing_note"
      Basis = str e "evidence_basis"
      WouldChange = str e "would_change" }

let private placement e : Placement =
    { Id = str e "id"
      PlacedIn = str e "placed_in"
      After = str e "after"
      PointerWords = int' e "pointer_words"
      Reason = str e "reason"
      ReviewFindings = strs e "review_findings" }

let private risk e : PublicationRisk =
    { Id = str e "id"
      OutlineIds = strs e "outline_ids"
      Chapter = str e "chapter"
      Subject = str e "subject"
      Category = str e "category"
      Claim = str e "claim"
      Supporting = strs e "supporting"
      Contrary = strs e "contrary"
      Harm = str e "harm"
      Strength = str e "strength"
      Mitigation = str e "mitigation"
      Residual = str e "residual"
      Disposition = str e "disposition" }

let private calculation e : Calculation =
    { Id = str e "id"
      Quantity = str e "quantity"
      OutlineIds = strs e "outline_ids"
      Refs = strs e "refs"
      Inputs = strs e "inputs"
      Method = str e "method"
      Reported = str e "reported"
      Reproduced = str e "reproduced"
      Status = str e "status"
      Note = str e "note" }

let private synthesis e : Synthesis =
    { Id = str e "id"
      Statement = str e "statement"
      Disciplines = strs e "disciplines"
      Constituents = strs e "constituents"
      Reasoning = str e "reasoning"
      Limitations = str e "limitations"
      Competing = str e "competing"
      OutlineIds = strs e "outline_ids" }

let private files dir pattern =
    if Directory.Exists dir then Directory.GetFiles(dir, pattern) |> Array.sort |> List.ofArray else []

let private jsonl (path: string) =
    File.ReadAllLines path |> Array.filter (fun l -> l.Trim() <> "") |> Array.map parse |> List.ofArray

let private jsonArray (path: string) =
    if File.Exists path then (parse (File.ReadAllText path)).EnumerateArray() |> List.ofSeq else []

/// Optional inputs written by hand: a missing file is empty, an unparsable one is reported, never fatal.
let private optionalArray (root: string) (path: string) : JsonElement list * string list =
    if not (File.Exists path) then
        [], []
    else
        try
            (parse (File.ReadAllText path)).EnumerateArray() |> List.ofSeq, []
        with ex ->
            [], [ sprintf "%s: %s" (Path.GetRelativePath(root, path).Replace('\\', '/')) ex.Message ]

let private draftPattern = System.Text.RegularExpressions.Regex(@"^report/draft/part-[^/]+/DAF-[^/]+\.md$")

let private git (root: string) (args: string) =
    let info = ProcessStartInfo("git", args, WorkingDirectory = root, RedirectStandardOutput = true, UseShellExecute = false)
    use p = Process.Start info
    let out = p.StandardOutput.ReadToEnd()
    p.WaitForExit()
    out.Split('\n', StringSplitOptions.RemoveEmptyEntries) |> List.ofArray

let private textExtensions = set [ ".md"; ".csv"; ".json"; ".jsonl"; ".txt"; ".py"; ".fs"; ".yml"; ".yaml"; ".svg" ]

let private lineCount (root: string) (rel: string) =
    let full = Path.Combine(root, rel)
    if File.Exists full && textExtensions.Contains(Path.GetExtension(rel).ToLowerInvariant()) then
        File.ReadAllText(full).Split('\n').Length
    else
        0

/// Tracked files plus untracked-but-not-ignored files, so a freshly generated tree validates before commit.
let private repoFiles (root: string) =
    git root "ls-files --cached --others --exclude-standard"
    |> List.filter (fun rel -> File.Exists(Path.Combine(root, rel)))
    |> List.map (fun rel -> rel, lineCount root rel)
    |> Map.ofList

let private headingPattern = System.Text.RegularExpressions.Regex(@"^#{1,6}\s+(.*?)\s*$", System.Text.RegularExpressions.RegexOptions.Multiline)

let private headings (root: string) (rel: string) =
    headingPattern.Matches(File.ReadAllText(Path.Combine(root, rel)))
    |> Seq.map (fun m -> m.Groups[1].Value.Trim())
    |> Set.ofSeq

let model (root: string) : Model =
    let tracked = repoFiles root

    let canon = Path.Combine(root, "report", "canonical")
    let b = parse (File.ReadAllText(Path.Combine(canon, "baseline.json")))
    let optional name = optionalArray root (Path.Combine(canon, name))
    let governingFiles = files (Path.Combine(canon, "governing")) "*.json" |> List.map (fun f -> Path.GetFileNameWithoutExtension f, optionalArray root f)
    let placements, placementErrors = optional "placements.json"
    let risks, riskErrors = optional "publication-risks.json"
    let calculations, calculationErrors = optional "calculations.json"

    { Baseline = { Repository = str b "repository"; Commit = str b "commit"; Date = str b "date" }
      Research =
        files (Path.Combine(canon, "inventory")) "*.jsonl"
        |> List.collect (fun f -> jsonl f |> List.map (research (Path.GetFileNameWithoutExtension f)))
        |> List.sortBy (fun r -> r.Id)
      Outline =
        files (Path.Combine(canon, "outline")) "*.json"
        |> List.collect (fun f -> jsonArray f |> List.map outline)
        |> List.sortBy (fun o -> o.Id)
      Trace =
        files (Path.Combine(canon, "trace")) "*.jsonl"
        |> List.collect (fun f ->
            jsonl f
            |> List.map (fun e -> { Ref = str e "ref"; OutlineId = str e "outline_id"; Relation = str e "relation"; Note = str e "note" }))
        |> List.distinct
        |> List.sortBy (fun t -> t.OutlineId, t.Ref, t.Relation)
      Exhibits = jsonArray (Path.Combine(canon, "exhibits.json")) |> List.map exhibit
      Gaps = jsonArray (Path.Combine(canon, "gaps.json")) |> List.map gap
      Contradictions = jsonArray (Path.Combine(canon, "contradictions.json")) |> List.map contradiction
      Syntheses = jsonArray (Path.Combine(canon, "syntheses.json")) |> List.map synthesis
      Overrides =
        jsonArray (Path.Combine(canon, "dispositions.json"))
        |> List.map (fun e -> { ResearchId = str e "research_id"; Disposition = str e "disposition"; Reason = str e "reason" })
      Governing = governingFiles |> List.collect (fun (_, (xs, _)) -> xs |> List.map governing)
      GoverningParts = governingFiles |> List.filter (fun (_, (_, errors)) -> errors.IsEmpty) |> List.map fst |> Set.ofList
      Placements = placements |> List.map placement
      Risks = risks |> List.map risk
      Calculations = calculations |> List.map calculation
      Drafts =
        tracked
        |> Map.toList
        |> List.map fst
        |> List.filter draftPattern.IsMatch
        |> List.map (fun rel -> rel, File.ReadAllText(Path.Combine(root, rel)))
        |> Map.ofList
      LoadErrors = (governingFiles |> List.collect (fun (_, (_, errors)) -> errors)) @ placementErrors @ riskErrors @ calculationErrors
      Files = tracked
      Headings =
        tracked
        |> Map.toList
        |> List.filter (fun (rel, _) -> rel.EndsWith ".md" && not (rel.StartsWith "report/"))
        |> List.map (fun (rel, _) -> rel, headings root rel)
        |> Map.ofList }
