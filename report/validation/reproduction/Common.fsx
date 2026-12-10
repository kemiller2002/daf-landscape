/// Shared pure helpers for the reproduction scripts (Reproduce.fsx, ReproduceMarket.fsx).
/// Re-computation within the research programme; not independent verification.
module Common

open System
open System.Globalization
open System.IO
open System.Text

let inv = CultureInfo.InvariantCulture

/// Repository root, from this script's own directory (report/validation/reproduction).
let repoRoot = Path.GetFullPath(Path.Combine(__SOURCE_DIRECTORY__, "..", "..", ".."))

let repoPath (relative: string) = Path.Combine(repoRoot, relative)

// ---------------------------------------------------------------------------------------------- CSV (RFC 4180)

/// Parse CSV text into rows of fields. Handles quoted fields, doubled quotes and embedded newlines.
let parseCsv (text: string) : string list list =
    let text = if text.Length > 0 && int text.[0] = 0xFEFF then text.Substring 1 else text
    let rec go (i: int) (inQuotes: bool) (field: StringBuilder) (row: string list) (rows: string list list) =
        if i >= text.Length then
            let row' = field.ToString() :: row
            let rows' = if row' = [ "" ] then rows else List.rev row' :: rows
            List.rev rows'
        else
            let c = text.[i]
            if inQuotes then
                if c = '"' && i + 1 < text.Length && text.[i + 1] = '"' then go (i + 2) true (field.Append '"') row rows
                elif c = '"' then go (i + 1) false field row rows
                else go (i + 1) true (field.Append c) row rows
            else
                match c with
                | '"' -> go (i + 1) true field row rows
                | ',' -> go (i + 1) false (StringBuilder()) (field.ToString() :: row) rows
                | '\r' -> go (i + 1) false field row rows
                | '\n' -> go (i + 1) false (StringBuilder()) [] (List.rev (field.ToString() :: row) :: rows)
                | _ -> go (i + 1) false (field.Append c) row rows
    go 0 false (StringBuilder()) [] []

type Table = { Header: string list; Rows: Map<string, string> list }

let readTable (relative: string) : Table =
    match parseCsv (File.ReadAllText(repoPath relative)) with
    | [] -> { Header = []; Rows = [] }
    | header :: rows ->
        { Header = header
          Rows = rows |> List.map (fun r -> List.zip header (r @ List.replicate (max 0 (header.Length - r.Length)) "" |> List.truncate header.Length) |> Map.ofList) }

let col (name: string) (row: Map<string, string>) = Map.tryFind name row |> Option.defaultValue ""

let tryNum (s: string) =
    match Double.TryParse(s.Trim(), NumberStyles.Float, inv) with
    | true, v when not (Double.IsNaN v) -> Some v
    | _ -> None

let num (name: string) (row: Map<string, string>) = tryNum (col name row)

let numOr0 (name: string) (row: Map<string, string>) = num name row |> Option.defaultValue 0.0

let csvField (s: string) =
    if s.IndexOfAny [| ','; '"'; '\n'; '\r' |] >= 0 then "\"" + s.Replace("\"", "\"\"") + "\"" else s

let csvText (header: string list) (rows: string list list) =
    (header :: rows) |> List.map (List.map csvField >> String.concat ",") |> String.concat "\n" |> fun t -> t + "\n"

// ---------------------------------------------------------------------------------------------- formatting

let f0 (x: float) = x.ToString("0", inv)
let f1 (x: float) = x.ToString("0.0", inv)
let f2 (x: float) = x.ToString("0.00", inv)
let f3 (x: float) = x.ToString("0.000", inv)
let f4 (x: float) = x.ToString("0.0000", inv)
let n0 (x: float) = x.ToString("#,##0", inv)
let pct1 (x: float) = (x * 100.0).ToString("0.0", inv) + "%"
let pct2 (x: float) = (x * 100.0).ToString("0.00", inv) + "%"
let bn2 (x: float) = "$" + (x / 1e9).ToString("0.00", inv) + "bn"
let bn3 (x: float) = "$" + (x / 1e9).ToString("0.000", inv) + "bn"
let mn1 (x: float) = "$" + (x / 1e6).ToString("0.0", inv) + "m"
let mn2 (x: float) = "$" + (x / 1e6).ToString("0.00", inv) + "m"
let usd (x: float) = "$" + n0 x

// ---------------------------------------------------------------------------------------------- JSON (write only)

let jsonString (s: string) =
    let sb = StringBuilder("\"")
    for c in s do
        match c with
        | '"' -> sb.Append "\\\"" |> ignore
        | '\\' -> sb.Append "\\\\" |> ignore
        | '\n' -> sb.Append "\\n" |> ignore
        | '\r' -> sb.Append "\\r" |> ignore
        | '\t' -> sb.Append "\\t" |> ignore
        | c when c < ' ' -> sb.Append(sprintf "\\u%04x" (int c)) |> ignore
        | c -> sb.Append c |> ignore
    sb.Append("\"").ToString()

let jsonList (items: string list) = "[" + (items |> List.map jsonString |> String.concat ", ") + "]"

// ---------------------------------------------------------------------------------------------- statistics

let median (xs: float list) =
    match List.sort xs with
    | [] -> nan
    | s ->
        let n = s.Length
        if n % 2 = 1 then s.[n / 2] else (s.[n / 2 - 1] + s.[n / 2]) / 2.0

/// Sum of the k largest values.
let topSum (k: int) (xs: float list) = xs |> List.sortDescending |> List.truncate k |> List.sum

/// Herfindahl-Hirschman index on a 0-10,000 scale for the given shares' denominator.
let hhi (total: float) (xs: float list) = xs |> List.sumBy (fun x -> let s = x / total * 100.0 in s * s)
