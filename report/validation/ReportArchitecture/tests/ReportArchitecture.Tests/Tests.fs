/// Dependency-free tests of the pure rules, run with `dotnet run`.
module ReportArchitecture.Tests

open ReportArchitecture
open ReportArchitecture.Domain

let private finding fid : Finding =
    { Fid = fid; Statement = "s " + fid; ClaimClass = "established-fact"; Quality = "high"; Heading = "H"; LineStart = 1; LineEnd = 2; Sources = ""; Caveat = ""; Restates = "" }

let private research id path disposition findings : ResearchItem =
    { Id = id; Path = path; Batch = "t"; Subject = "s"; DocType = "original-analysis"; ResearchDate = ""; Quality = "high"; CommercialScope = "independent-industry"
      Topics = []; OriginalSources = []; DerivedFrom = []; Related = []; Contradictions = []; Supersession = "current"; SupersededBy = []
      Limitations = "l"; Disposition = disposition; DispositionReason = "r"; Findings = findings }

let private item id deps : OutlineItem =
    { Id = id; Title = "t"; Purpose = "p"; Questions = [ "q" ]; Arguments = []; Contradictory = ""; Strength = "medium"; Limitations = ""; DependsOn = deps
      Words = 500; Readiness = "ready"; Scope = ""; ClaimClass = ""; Substantive = true; Exclusions = ""; Acceptance = []; Reviews = [] }

let private model : Model =
    { Baseline = { Repository = "o/r"; Commit = String.replicate 40 "a"; Date = "2026-01-01" }
      Research =
        [ research "R-FIS-001" "research/a.md" "main-report" [ finding "R-FIS-001-F01" ]
          research "R-FIS-002" "research/b.md" "main-report" [ finding "R-FIS-002-F01" ]
          research "R-FIS-003" "research/c.md" "excluded" [] ]
      Outline = [ item "DAF-01" []; item "DAF-01.01" []; item "DAF-01.01.01" []; item "DAF-01.02" [ "DAF-01.01" ]; item "DAF-01.02.01" []; item "DAF-01.02.02" [] ]
      Trace = [ { Ref = "R-FIS-001-F01"; OutlineId = "DAF-01.01.01"; Relation = "supports"; Note = "" } ]
      Exhibits = []
      Gaps = [ { Id = "GAP-001"; Class = "critical"; Title = "g"; OutlineIds = [ "DAF-01.02.01" ]; ExistingEvidence = ""; Question = ""; Investigation = ""; Disclosure = ""; CompensatingEvidence = ""; WouldChange = "" } ]
      Contradictions = []
      Syntheses = []
      Overrides = []
      Governing = []
      GoverningParts = Set.empty
      Placements = []
      Risks = []
      Calculations = []
      Drafts = Map.empty
      LoadErrors = []
      Files = Map.ofList [ "research/a.md", 10; "research/b.md", 10; "research/c.md", 10; "research/d.md", 3 ]
      Headings = Map.ofList [ "research/a.md", set [ "H" ]; "research/b.md", set [ "H" ]; "research/c.md", Set.empty; "research/d.md", Set.empty ] }

let private codes (issues: Issue list) = issues |> List.map (fun i -> i.Code) |> Set.ofList

let private row ref outlineId relation : TraceRow = { Ref = ref; OutlineId = outlineId; Relation = relation; Note = "" }

/// Two parts with arguments: A = DAF-01.01.01.01, B = DAF-01.02.01.01, plus DAF-02 with two chapters.
let private argA = "DAF-01.01.01.01"
let private argB = "DAF-01.02.01.01"

let private wide : Model =
    { model with
        Research =
          [ research "R-FIS-001" "research/a.md" "main-report" [ finding "R-FIS-001-F01"; finding "R-FIS-001-F02" ]
            research "R-FIS-002" "research/b.md" "main-report" [ { finding "R-FIS-002-F01" with Restates = "R-FIS-001-F01" } ]
            { research "R-FIS-003" "research/c.md" "main-report" [ finding "R-FIS-003-F01" ] with DocType = "validation-qa" } ]
        Outline =
          [ "DAF-01"; "DAF-01.01"; "DAF-01.01.01"; argA; "DAF-01.02"; "DAF-01.02.01"; argB; "DAF-02"; "DAF-02.01"; "DAF-02.01.01"; "DAF-02.02"; "DAF-02.02.01" ]
          |> List.map (fun id -> item id [])
        Trace = [ row "R-FIS-001-F01" argA "supports"; row "R-FIS-001-F02" argA "context"; row "R-FIS-001-F01" argB "supports" ]
        Gaps = []
        Files = model.Files |> Map.add "report/editorial/editorial-standards.md" 1 }

let private govern outlineId fid : GoverningEntry = { OutlineId = outlineId; Governing = fid; Note = "n"; Basis = "filed-document"; WouldChange = "w" }

let private place id target after : Placement = { Id = id; PlacedIn = target; After = after; PointerWords = 150; Reason = "r"; ReviewFindings = [ "free text" ] }

let private risk outlineIds : PublicationRisk =
    { Id = "PRR-001"; OutlineIds = outlineIds; Chapter = ""; Subject = "s"; Category = "competitive-claim"; Claim = "c"; Supporting = [ "R-FIS-001-F01" ]; Contrary = []
      Harm = "h"; Strength = "medium"; Mitigation = "m"; Residual = "r"; Disposition = "publish-with-qualification" }

let private relocated = { wide with Placements = [ place "DAF-01.02" "DAF-02" "DAF-02.01" ] }

let private chapterOrder (m: Model) (part: string) =
    Analysis.partLayout m
    |> List.find (fun (p, _) -> p.Id = part)
    |> snd
    |> List.map (fun e ->
        match e with
        | Analysis.Native ch -> ch.Id
        | Analysis.Relocated(ch, _) -> "moved:" + ch.Id
        | Analysis.Pointer(ch, _) -> "pointer:" + ch.Id)

let private tests : (string * (unit -> bool)) list =
    [ "fid with F in cluster code resolves to its document", fun () -> researchIdOfRef "R-FIS-001-F02" = "R-FIS-001" && researchIdOfRef "R-FIS-001" = "R-FIS-001"
      "levels follow id depth", fun () -> [ "DAF-01"; "DAF-01.02"; "DAF-01.02.03"; "DAF-01.02.03.04" ] |> List.map levelOf = [ "part"; "chapter"; "section"; "argument" ]
      "csv quotes commas and quotes", fun () -> Text.csvRow [ "a,b"; "c\"d"; "e" ] = "\"a,b\",\"c\"\"d\",e"
      "slug matches GitHub anchors", fun () -> Text.slug "Part 1 — Curated register" = "part-1--curated-register"
      "coverage separates evidenced, gap-only and unsupported items",
      fun () ->
          let c = Analysis.coverage model
          c.Substantive = 3 && c.Evidenced = 1 && c.GapOnly = 1 && (c.Unsupported |> List.map (fun o -> o.Id)) = [ "DAF-01.02.02" ]
      "unsupported item and uninventoried document are errors",
      fun () -> (codes (Validate.traceRules model)).Contains "TRC-05" && (codes (Validate.researchRules model)).Contains "RES-04"
      "recommended-but-unused research is an orphan; excluded research is not",
      fun () ->
          let d = Analysis.dispositions model |> List.map (fun d -> d.Research.Id, d) |> Map.ofList
          not d["R-FIS-001"].Orphan && d["R-FIS-001"].Disposition = "Used in the main report" && d["R-FIS-002"].Orphan && not d["R-FIS-003"].Orphan
      "undisclosed critical gap is an error", fun () -> (codes (Validate.registerRules model)).Contains "GAP-04"
      "chapter waves follow dependencies",
      fun () ->
          let w = Analysis.waves (Analysis.chapterDependencies model)
          w["DAF-01.01"] = Some 1 && w["DAF-01.02"] = Some 2
      "dependency cycles are detected",
      fun () ->
          let cyclic = { model with Outline = model.Outline |> List.map (fun o -> if o.Id = "DAF-01.01" then { o with DependsOn = [ "DAF-01.02" ] } else o) }
          (codes (Validate.outlineRules cyclic)).Contains "OUT-11"
      "broken relative links, anchors and out-of-range permalinks are reported",
      fun () ->
          let docs =
              Map.ofList
                  [ "report/x.md", sprintf "# Title\n[ok](../research/a.md) [bad](../research/zz.md) [anchor](y.md#nope) [pl](https://github.com/o/r/blob/%s/research/d.md#L9)" (String.replicate 40 "a")
                    "report/y.md", "# Other\n" ]
          let found = codes (Validate.linkRules model docs)
          found = set [ "LNK-04"; "LNK-05"; "LNK-03" ]
      "out-of-range finding lines are rejected",
      fun () ->
          let bad = { model with Research = [ research "R-FIS-001" "research/a.md" "main-report" [ { finding "R-FIS-001-F01" with LineEnd = 99 } ] ] }
          (codes (Validate.researchRules bad)).Contains "RES-09"
      "GOV-03: a governing finding must be traced to its argument as supports or qualifies",
      fun () ->
          let withEntries entries = codes (Validate.governingRules { wide with Governing = entries; GoverningParts = set [ "DAF-01" ] })
          let asContext = withEntries [ govern argA "R-FIS-001-F02"; govern argB "R-FIS-001-F01" ]
          let asSupport = withEntries [ govern argA "R-FIS-001-F01"; govern argB "R-FIS-001-F01" ]
          let untraced = withEntries [ govern argA "R-FIS-003-F01"; govern argB "R-FIS-001-F01" ]
          asContext.Contains "GOV-03" && untraced.Contains "GOV-03" && not (asSupport.Contains "GOV-03") && asSupport = set [ "GOV-00" ]
      "GOV-01 needs a governing file for the part; without one the part gets a single GOV-00 warning",
      fun () ->
          let noFile = Validate.governingRules wide
          let missing = Validate.governingRules { wide with Governing = [ govern argA "R-FIS-001-F01" ]; GoverningParts = set [ "DAF-01"; "DAF-02" ] }
          (noFile |> List.map (fun i -> i.Code, i.Severity)) = [ "GOV-00", Warning; "GOV-00", Warning ]
          && (missing |> List.filter (fun i -> i.Code = "GOV-01") |> List.map (fun i -> i.Message.Contains argB)) = [ true ]
      "GOV-02, GOV-04, GOV-05 and GOV-06 are raised on unknown, invalid, empty and derivative governing entries",
      fun () ->
          let traced = { wide with Trace = wide.Trace @ [ row "R-FIS-003-F01" argA "supports" ]; GoverningParts = set [ "DAF-01"; "DAF-02" ] }
          let found entries = codes (Validate.governingRules { traced with Governing = entries })
          (found [ govern argA "R-FIS-009-F01"; govern argB "R-FIS-001-F01" ]).Contains "GOV-02"
          && (found [ { govern argA "R-FIS-001-F01" with Basis = "product-test" }; govern argB "R-FIS-001-F01" ]).Contains "GOV-04"
          && found [ govern argA ""; govern argB "R-FIS-001-F01" ] = set [ "GOV-05" ]
          && found [ { govern argA "" with Basis = "editorial" }; govern argB "R-FIS-001-F01" ] = Set.empty
          && found [ govern argA "R-FIS-003-F01"; govern argB "R-FIS-001-F01" ] = set [ "GOV-06" ]
      "strength ceiling ignores validation re-checks and restating findings",
      fun () ->
          let rechecked =
              { wide with
                  Trace = [ row "R-FIS-001-F01" argA "supports"; row "R-FIS-002-F01" argA "supports"; row "R-FIS-003-F01" argA "supports"; row "R-FIS-003-F01" argA "qualifies" ] }
          let s = (Analysis.evidenceStrength rechecked)[argA]
          let declared strength = { rechecked with Outline = rechecked.Outline |> List.map (fun o -> if o.Id = argA then { o with Strength = strength } else o) }
          let str01 m = Validate.strengthRules m |> List.filter (fun i -> i.Code = "STR-01" && i.Message.StartsWith argA) |> List.length
          s.Rows = 4 && (s.Independent |> List.map (fun r -> r.Id)) = [ "R-FIS-001" ] && s.Ceiling = "medium" && s.Commercial = 0
          && str01 (declared "high") = 1 && str01 (declared "medium") = 0
      "strength ceiling: none is low, gap-only is gap, two independent documents take the best document quality",
      fun () ->
          let second = { research "R-FIS-004" "research/d.md" "main-report" [ finding "R-FIS-004-F01" ] with Quality = "medium-high"; CommercialScope = "echelon-commercial" }
          let two = { wide with Research = { wide.Research.Head with Quality = "low" } :: second :: wide.Research.Tail; Trace = wide.Trace @ [ row "R-FIS-004-F01" argA "supports" ] }
          let gapOnly = { wide with Trace = []; Gaps = [ { model.Gaps.Head with OutlineIds = [ argB ] } ] }
          let t = Analysis.evidenceStrength two
          let g = Analysis.evidenceStrength gapOnly
          t[argA].Ceiling = "medium-high" && t[argA].Commercial = 1 && t["DAF-01.01.01"].Ceiling = "medium-high" && g[argB].Ceiling = "gap" && g[argA].Ceiling = "low"
          && (codes (Validate.strengthRules gapOnly)).Contains "STR-02"
      "placement: a relocated chapter is read in the target part after its 'after' chapter and leaves a pointer",
      fun () ->
          chapterOrder relocated "DAF-01" = [ "DAF-01.01"; "pointer:DAF-01.02" ]
          && chapterOrder relocated "DAF-02" = [ "DAF-02.01"; "moved:DAF-01.02"; "DAF-02.02" ]
          && (Analysis.chaptersInReadingOrder relocated |> List.map (fun ch -> ch.Id)) = [ "DAF-01.01"; "DAF-02.01"; "DAF-01.02"; "DAF-02.02" ]
          && Analysis.placedPart relocated argB = "DAF-02"
          && (Analysis.placedPartWords relocated)["DAF-01"] = 650 && (Analysis.placedPartWords relocated)["DAF-02"] = 1500
          && Validate.placementRules relocated = []
      "placement: 'after' may name a chapter relocated into the same part, in any file order; cycles are PLC-05",
      fun () ->
          let chained = { wide with Placements = [ place "DAF-01.02" "DAF-02" "DAF-01.01"; place "DAF-01.01" "DAF-02" "DAF-02.01" ] }
          let cyclic = { wide with Placements = [ place "DAF-01.02" "DAF-02" "DAF-01.01"; place "DAF-01.01" "DAF-02" "DAF-01.02" ] }
          chapterOrder chained "DAF-02" = [ "DAF-02.01"; "moved:DAF-01.01"; "moved:DAF-01.02"; "DAF-02.02" ]
          && Validate.placementRules chained = []
          && codes (Validate.placementRules cyclic) = set [ "PLC-05" ]
          && (chapterOrder cyclic "DAF-02").Length = 4
      "placement: unknown ids, non-chapters, duplicates and a foreign 'after' are PLC-01 to PLC-04",
      fun () ->
          let found ps = codes (Validate.placementRules { wide with Placements = ps })
          found [ place "DAF-09.01" "DAF-02" "" ] = set [ "PLC-01" ]
          && found [ place "DAF-01.02" "DAF-07" "" ] = set [ "PLC-01" ]
          && found [ place "DAF-01.02.01" "DAF-02" "" ] = set [ "PLC-02" ]
          && found [ place "DAF-01.02" "DAF-02" ""; place "DAF-01.02" "DAF-02" "DAF-02.01" ] = set [ "PLC-03" ]
          && found [ place "DAF-01.02" "DAF-02" "DAF-01.01" ] = set [ "PLC-04" ]
      "placement: generated part files print the chapter once, in the target part, and every link still resolves",
      fun () ->
          let out = Render.outputs relocated Map.empty
          let origin = out["report/outline/parts/DAF-01.md"]
          let target = out["report/outline/parts/DAF-02.md"]
          let anchor id = sprintf "<a id=\"%s\"></a>" id
          let docs = out |> Map.filter (fun k _ -> k.EndsWith ".md")
          let withOutputs = { relocated with Files = out |> Map.fold (fun files k _ -> Map.add k 1 files) relocated.Files }
          let master = out["report/outline/master-outline.md"]
          not (origin.Contains(anchor "DAF-01.02")) && not (origin.Contains(anchor argB))
          && origin.Contains "DAF-01.02 — t:** relocated to Part 2" && origin.Contains "/parts/DAF-02.md#DAF-01.02)"
          && target.Contains "Relocated from Part 1 (DAF-01 — t) (identifier unchanged)"
          && target.IndexOf(anchor "DAF-02.01") < target.IndexOf(anchor "DAF-01.02")
          && target.IndexOf(anchor "DAF-01.02") < target.IndexOf(anchor argB)
          && target.IndexOf(anchor argB) < target.IndexOf(anchor "DAF-02.02")
          && master.Contains(sprintf "/parts/DAF-02.md#%s)" argB)
          && master.IndexOf "parts/DAF-02.md#DAF-02.01)" < master.IndexOf "parts/DAF-02.md#DAF-01.02) — t**"
          && Validate.linkRules withOutputs docs = []
      "placement leaves traceability intact in both directions",
      fun () ->
          let out = Render.outputs relocated Map.empty
          let item = System.Text.Json.JsonDocument.Parse(out["report/outline/outline.json"]).RootElement.GetProperty("items").EnumerateArray() |> Seq.find (fun e -> e.GetProperty("id").GetString() = argB)
          let refs = item.GetProperty("evidence").EnumerateArray() |> Seq.map (fun e -> e.GetProperty("ref").GetString()) |> List.ofSeq
          let registerRow = out["report/evidence/finding-register.csv"].Split('\n') |> Array.find (fun l -> l.StartsWith "R-FIS-001-F01,")
          let matrix = out["report/evidence/traceability-matrix.csv"].Split('\n') |> Array.filter (fun l -> l.StartsWith(argB + ",")) |> Array.length
          refs = [ "R-FIS-001-F01" ] && item.GetProperty("placed_in").GetString() = "DAF-02" && registerRow.Contains(argA + "|" + argB) && matrix = 1
          && out["report/outline/parts/DAF-02.md"].Contains "R-FIS-001-F01, supports"
          && Validate.traceRules relocated = Validate.traceRules wide
      "PRR-05: a named-party statement needs a risk entry on the item, an ancestor or a descendant",
      fun () ->
          let named = { wide with Outline = wide.Outline |> List.map (fun o -> if o.Id = argA then { o with Limitations = "Named-party statement: disposition recorded in the publication risk register" } else o) }
          let found ids = codes (Validate.riskRules { named with Risks = [ risk ids ] })
          Validate.riskRules named = []
          && found [ argB ] = set [ "PRR-05" ]
          && found [ argA ] = Set.empty && found [ "DAF-01.01" ] = Set.empty
          && (codes (Validate.riskRules { named with Outline = named.Outline |> List.map (fun o -> if o.Id = "DAF-01.01" then { o with Limitations = "Named-party statement" } else o); Risks = [ risk [ argA ] ] })) = Set.empty
      "PRR-01 to PRR-04: duplicate ids, unknown items, unknown references and invalid enumerations",
      fun () ->
          let bad = { risk [ "DAF-77.01" ] with Supporting = [ "R-FIS-009-F09" ]; Contrary = [ "CON-404" ]; Category = "x"; Disposition = "y"; Strength = "z" }
          let issues = Validate.riskRules { wide with Risks = [ bad; bad ] }
          codes issues = set [ "PRR-01"; "PRR-02"; "PRR-03"; "PRR-04" ] && (issues |> List.filter (fun i -> i.Code = "PRR-04") |> List.length) = 6
      "DRF-03: a finding cited in a draft marker must be traced to that argument",
      fun () ->
          let draft text = { wide with Drafts = Map.ofList [ "report/draft/part-01/DAF-01.01.md", text ]; Governing = [ govern argA "R-FIS-001-F01" ] }
          let found text = codes (Validate.draftRules (draft text))
          found (sprintf "Claim one [[%s | R-FIS-001-F01, R-FIS-001-F02]]." argA) = Set.empty
          && found (sprintf "Claim [[%s | R-FIS-003-F01]]." argA) = set [ "DRF-03"; "DRF-04" ]
          && found (sprintf "Claim [[%s|R-FIS-001-F01]] and [[DAF-01.09.01.01 | R-FIS-404-F01]]." argA) = set [ "DRF-01"; "DRF-02" ]
          && found "No markers at all." = set [ "DRF-05" ]
          && Validate.draftRules wide = []
      "draft report handles no drafts and counts words, markers and covered arguments",
      fun () ->
          let m = { wide with Drafts = Map.ofList [ "report/draft/part-01/DAF-01.01.md", sprintf "One two three [[%s | R-FIS-001-F01]]." argA ] }
          (Render.draftReport wide []).Contains "No drafted chapters exist yet."
          && (Render.draftReport m (Validate.draftRules m)).Contains "| DAF-01.01 | `report/draft/part-01/DAF-01.01.md` | 4 | 1 | 1 / 1 | 1 | 0 | 0 |"
      "CAL and CON-06: unknown references, missing inputs, invalid status; open contradiction without a re-read",
      fun () ->
          let calc : Calculation =
              { Id = "CALC-001"; Quantity = "q"; OutlineIds = [ "DAF-55" ]; Refs = [ "R-FIS-001-F01" ]; Inputs = [ "data/none.csv"; "research/a.md" ]; Method = "m"; Reported = "1"; Reproduced = "1"; Status = "ok"; Note = "" }
          let con : Contradiction = { Id = "CON-001"; Topic = "t"; Sides = []; Refs = []; Status = "open"; Governing = ""; OutlineIds = []; GapIds = [ "GAP-001" ]; Reread = None }
          let reread = { con with Reread = Some { Date = "2026-12-10"; Sources = [ "research/a.md" ]; Result = "r" } }
          let found c = codes (Validate.registerRules { model with Contradictions = [ c ] })
          codes (Validate.calculationRules { wide with Calculations = [ calc ] }) = set [ "CAL-01"; "CAL-02"; "CAL-03" ]
          && (found con).Contains "CON-06" && not ((found reread).Contains "CON-06")
          && (Render.outputs { wide with Contradictions = [ reread ] } Map.empty |> Map.find "report/evidence/contradictory-evidence.md").Contains "**Primary source re-read (2026-12-10):** r; sources: [research/a.md](../../research/a.md)" ]

[<EntryPoint>]
let main _ =
    let failed = tests |> List.filter (fun (_, t) -> not (t ()))
    tests |> List.iter (fun (name, _) -> printfn "%s %s" (if failed |> List.exists (fun (n, _) -> n = name) then "FAIL" else "ok  ") name)
    printfn "%d tests, %d failed" tests.Length failed.Length
    if failed.IsEmpty then 0 else 1
