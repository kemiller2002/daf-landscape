/// CLI: `build <repo>` regenerates report outputs; `check <repo>` verifies they are current and valid;
/// `strength-fix <repo>` prints the strength reductions that would clear STR-01.
module ReportArchitecture.Program

open System
open System.IO
open ReportArchitecture.Domain

let private readAll (root: string) (paths: string list) =
    paths |> List.map (fun p -> p, File.ReadAllText(Path.Combine(root, p))) |> Map.ofList

let private handwritten (root: string) (m: Model) (generated: Map<string, string>) =
    m.Files
    |> Map.toList
    |> List.map fst
    |> List.filter (fun p -> p.StartsWith "report/" && p.EndsWith ".md" && not (generated.ContainsKey p) && not (p.StartsWith "report/canonical/"))
    |> readAll root

type private Result = { Files: Map<string, string>; Issues: Issue list }

let private run (root: string) : Result =
    let m = Load.model root
    let docTexts = m.Research |> List.map (fun r -> r.Path) |> List.filter m.Files.ContainsKey |> readAll root
    let core = Render.outputs m docTexts
    let reportNames = [ "report/validation/coverage-report.md"; "report/validation/link-validation-report.md"; "report/validation/draft-validation-report.md" ]
    let reportDocs =
        Map.fold (fun acc k v -> Map.add k v acc) (handwritten root m core |> Map.filter (fun k _ -> not (List.contains k reportNames))) (core |> Map.filter (fun k _ -> k.EndsWith ".md"))
    // Generated files count as present, so links between them validate on a tree that has not been built yet.
    let withGenerated = { m with Files = core |> Map.fold (fun files path _ -> if Map.containsKey path files then files else Map.add path 0 files) m.Files }
    let issues = Validate.all withGenerated reportDocs
    let files =
        core
        |> Map.add reportNames[0] (Render.coverageReport m issues)
        |> Map.add reportNames[1] (Render.linkReport m reportDocs issues)
        |> Map.add reportNames[2] (Render.draftReport m issues)
    { Files = files; Issues = issues }

let private summarise (issues: Issue list) =
    issues
    |> List.groupBy (fun i -> i.Severity, i.Code)
    |> List.sortBy fst
    |> List.iter (fun ((sev, code), xs) ->
        printfn "%s %s x%d" (if sev = Error then "ERROR" else "warn ") code xs.Length
        xs |> List.truncate 8 |> List.iter (fun i -> printfn "    %s" i.Message))
    issues |> List.filter (fun i -> i.Severity = Error) |> List.length

[<EntryPoint>]
let main argv =
    match List.ofArray argv with
    | [ "build"; root ] ->
        let r = run (Path.GetFullPath root)
        r.Files
        |> Map.iter (fun rel content ->
            let full = Path.Combine(Path.GetFullPath root, rel)
            Directory.CreateDirectory(Path.GetDirectoryName full) |> ignore
            File.WriteAllText(full, content))
        printfn "wrote %d files" r.Files.Count
        let errors = summarise r.Issues
        printfn "%d errors, %d warnings" errors (r.Issues.Length - errors)
        0
    | [ "check"; root ] ->
        let full = Path.GetFullPath root
        let r = run full
        let stale =
            r.Files
            |> Map.toList
            |> List.filter (fun (rel, content) ->
                let p = Path.Combine(full, rel)
                not (File.Exists p) || File.ReadAllText p <> content)
            |> List.map fst
        stale |> List.iter (printfn "STALE generated file (run build): %s")
        let errors = summarise r.Issues
        printfn "%d errors, %d warnings, %d stale files" errors (r.Issues.Length - errors) stale.Length
        if errors = 0 && stale.IsEmpty then 0 else 1
    | [ "strength-fix"; root ] ->
        // Prints, and never writes, the reductions needed to clear STR-01; the lead applies them to canonical data.
        Load.model (Path.GetFullPath root)
        |> Analysis.overstated
        |> List.map (fun s -> sprintf "  {\"outline_id\": \"%s\", \"declared\": \"%s\", \"ceiling\": \"%s\"}" s.OutlineId s.Declared s.Ceiling)
        |> String.concat ",\n"
        |> fun body -> printfn "[%s]" (if body = "" then "" else "\n" + body + "\n")
        0
    | _ ->
        eprintfn "usage: ReportArchitecture (build|check|strength-fix) <repository-root>"
        2
