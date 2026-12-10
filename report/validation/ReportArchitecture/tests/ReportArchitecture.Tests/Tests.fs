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
      Gaps = [ { Id = "GAP-001"; Class = "critical"; Title = "g"; OutlineIds = [ "DAF-01.02.01" ]; ExistingEvidence = ""; Question = ""; Investigation = ""; Disclosure = "" } ]
      Contradictions = []
      Syntheses = []
      Overrides = []
      Files = Map.ofList [ "research/a.md", 10; "research/b.md", 10; "research/c.md", 10; "research/d.md", 3 ]
      Headings = Map.ofList [ "research/a.md", set [ "H" ]; "research/b.md", set [ "H" ]; "research/c.md", Set.empty; "research/d.md", Set.empty ] }

let private codes (issues: Issue list) = issues |> List.map (fun i -> i.Code) |> Set.ofList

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
          (codes (Validate.researchRules bad)).Contains "RES-09" ]

[<EntryPoint>]
let main _ =
    let failed = tests |> List.filter (fun (_, t) -> not (t ()))
    tests |> List.iter (fun (name, _) -> printfn "%s %s" (if failed |> List.exists (fun (n, _) -> n = name) then "FAIL" else "ok  ") name)
    printfn "%d tests, %d failed" tests.Length failed.Length
    if failed.IsEmpty then 0 else 1
