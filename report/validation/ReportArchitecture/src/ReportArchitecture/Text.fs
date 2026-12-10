/// Pure text helpers: CSV, Markdown and GitHub-style heading slugs.
module ReportArchitecture.Text

open System
open System.Text.RegularExpressions

let csvCell (s: string) =
    let v = (if isNull s then "" else s).Replace("\r", " ").Replace("\n", " ")
    if v.IndexOfAny [| ','; '"' |] >= 0 then "\"" + v.Replace("\"", "\"\"") + "\"" else v

let csvRow (cells: string list) = cells |> List.map csvCell |> String.concat ","

let csv (header: string list) (rows: string list list) =
    (header :: rows) |> List.map csvRow |> String.concat "\n" |> fun s -> s + "\n"

let joinPipe (xs: string list) = String.concat "|" xs

/// GitHub heading anchor: lower-case, drop punctuation, spaces to hyphens.
let slug (heading: string) =
    let lowered = heading.Trim().ToLowerInvariant()
    let kept = Regex.Replace(lowered, @"[^\p{L}\p{N}\s_-]", "")
    kept.Replace(' ', '-')

let mdCell (s: string) = (if isNull s then "" else s).Replace("|", "\\|").Replace("\n", " ")

let private linkPattern = Regex(@"\[[^\]]*\]\(([^)\s]+)\)")

/// Link targets of every inline Markdown link in a document.
let links (markdown: string) =
    linkPattern.Matches markdown |> Seq.map (fun m -> m.Groups[1].Value) |> List.ofSeq

let private headingPattern = Regex(@"^#{1,6}\s+(.*?)\s*$", RegexOptions.Multiline)

let headingSlugs (markdown: string) =
    headingPattern.Matches markdown |> Seq.map (fun m -> slug m.Groups[1].Value) |> Set.ofSeq

let private anchorPattern = Regex("<a id=\"([^\"]+)\"")

let explicitAnchors (markdown: string) =
    anchorPattern.Matches markdown |> Seq.map (fun m -> m.Groups[1].Value) |> Set.ofSeq

let truncate (n: int) (s: string) = if s.Length <= n then s else s.Substring(0, n - 1) + "…"

/// Normalised form used to detect verbatim duplicate findings.
let normalise (s: string) = Regex.Replace(s.ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim()

let relativeTo (fromDir: string) (target: string) =
    let up = fromDir.Split('/', StringSplitOptions.RemoveEmptyEntries) |> Array.map (fun _ -> "..") |> String.concat "/"
    if up = "" then target else up + "/" + target
