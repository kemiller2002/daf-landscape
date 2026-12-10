/// Reproduce.fsx — re-computation of the break-even results of the cost models built for the commissioning party,
/// and the data for exhibit EXH-035.
///
/// Run from the repository root:   dotnet fsi report/validation/reproduction/Reproduce.fsx
/// Writes:                         report/exhibits/data/EXH-035-break-even.csv
///
/// What this is: arithmetic re-run within the research programme by an agent of the same model family that wrote the
/// models. It is "reproduced" arithmetic, not independent verification, and no input in any model is measured.
///
/// Three kinds of row are produced, named in the `definition` column:
///   own/...            the model's own break-even definition. Two methods:
///                        - "source-engine": the model's published F# source is loaded unchanged (#load) and called;
///                        - "stated-inputs": a closed form built only from inputs the documents state in prose/tables.
///   common-cash/...    one definition applied to every model: five equal sponsors, fee on assets, recurring cash
///                      operating cost in each model's own cash view, persistent break-even on a common asset grid.
///   common-loaded/...  the same with each model's own fully loaded view (build amortised, unpaid founder time valued).
/// No input is altered to reach a reported figure. Where the common definition needs a model's view to be re-cut
/// (two cases, flagged in `note`), the own-definition rows keep the model exactly as published.

#load "Common.fsx"
// --- source engines, loaded unchanged (read-only) -------------------------------------------------------------
#load "../../../research/competitive-displacement/model/src/CompetitiveDisplacement/Csv.fs"
#load "../../../research/competitive-displacement/model/src/CompetitiveDisplacement/Inputs.fs"
#load "../../../research/competitive-displacement/model/src/CompetitiveDisplacement/Sampling.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Domain.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Volume.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Workload.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Simulation.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Staffing.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Infrastructure.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Beneficium.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Costs.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Revenue.fs"
#load "../../../research/zero-based-operational-economics/model/src/ZeroBased/Analysis.fs"
#load "../../../research/competitive-advantage-creation/zero-based-economics/model/src/ZeroBasedEconomics/Domain.fs"
#load "../../../research/competitive-advantage-creation/zero-based-economics/model/src/ZeroBasedEconomics/Csv.fs"
#load "../../../research/competitive-advantage-creation/zero-based-economics/model/src/ZeroBasedEconomics/Inputs.fs"
#load "../../../research/competitive-advantage-creation/zero-based-economics/model/src/ZeroBasedEconomics/Sampling.fs"
#load "../../../research/competitive-advantage-creation/zero-based-economics/model/src/ZeroBasedEconomics/Engine.fs"
#load "../../../research/competitive-advantage-creation/zero-based-economics/model/src/ZeroBasedEconomics/Analysis.fs"
#load "../../../research/commercial-opportunity/servicing-economics/model/src/ServicingEconomics/Domain.fs"
#load "../../../research/commercial-opportunity/servicing-economics/model/src/ServicingEconomics/Economics.fs"
#load "../../../research/commercial-opportunity/servicing-economics/model/src/ServicingEconomics/Parameters.fs"
#load "../../../research/commercial-opportunity/servicing-economics/model/src/ServicingEconomics/Analysis.fs"
#load "../../../research/commercial-opportunity/ai-native-capital-minimization/model/src/CapitalMinimization/Design.fs"
#load "../../../research/commercial-opportunity/ai-native-capital-minimization/model/src/CapitalMinimization/Layers.fs"
#load "../../../research/commercial-opportunity/ai-native-capital-minimization/model/src/CapitalMinimization/Development.fs"
#load "../../../research/commercial-opportunity/ai-native-capital-minimization/model/src/CapitalMinimization/Designs.fs"

open System
open System.IO
open Common

// ================================================================================================ grid and types

let fees = [ 10.0; 15.0; 20.0; 30.0 ]
let balances = [ 50000.0; 100000.0; 250000.0; 500000.0; 1000000.0 ]
let commonSponsors = 5

/// Common asset grid: $10m to $20bn in 1% steps (resolution of every common-definition figure).
let commonGrid =
    List.unfold (fun a -> if a > 20.0e9 * 1.0001 then None else Some(a, a * 1.01)) 1.0e7

/// Smallest x from which profit stays non-negative at every larger grid point (persistent break-even).
let persistent (points: (float * float) list) : float option =
    points
    |> List.rev
    |> List.takeWhile (fun (_, profit) -> profit >= 0.0)
    |> List.tryLast
    |> Option.map fst

/// Smallest x at which profit is non-negative at all (first crossing).
let firstCrossing (points: (float * float) list) : float option =
    points |> List.tryFind (fun (_, profit) -> profit >= 0.0) |> Option.map fst

type Verdict =
    | Reproduces
    | Differs
    | NoSource

type Row =
    { Model: string
      FeeBps: float
      MeanBalance: float option
      Definition: string
      Assets: float option
      Accounts: float option
      Verdict: Verdict
      Source: string
      Note: string }

/// A recomputed value reproduces a source value when within 0.05% (rounding of the published figure). Engine
/// re-runs are expected to match; closed forms from stated inputs are held to the same test and usually fail it.
let tolerance = 0.0005

let judge (recomputed: float option) (source: float option option) =
    match source with
    | None -> NoSource
    | Some None -> if recomputed.IsNone then Reproduces else Differs
    | Some(Some s) ->
        match recomputed with
        | Some r when abs (r - s) <= tolerance * s -> Reproduces
        | _ -> Differs

let sourceText (source: float option option) =
    match source with
    | None -> ""
    | Some None -> "never"
    | Some(Some s) -> f0 s

let diffNote (recomputed: float option) (source: float option option) =
    match recomputed, source with
    | Some r, Some(Some s) when s > 0.0 -> sprintf "difference %+.1f%%" ((r / s - 1.0) * 100.0)
    | None, Some(Some _) -> "recomputed never; source reports a value"
    | Some _, Some None -> "recomputed a value; source reports never"
    | _ -> ""

let joinNotes (parts: string list) = parts |> List.filter (fun p -> p <> "") |> String.concat "; "

// ================================================================================================ stated inputs
// Inputs that the documents themselves state, as immutable records. Paths are relative to the repository root.

/// Phase II displacement model, mode MD-5 (superseded on cost inputs by both zero-based rebuilds). Closed form:
/// A = (F + n*S + loaded extras) / (r - v/B). Source: research/zero-based-operational-economics/02-existing-model-reconstruction.md
/// §1-§2 and data/model-outputs/baseline-reconstruction.csv.
type ClosedForm =
    { Name: string
      Fixed: float
      PerSponsor: float
      Sponsors: float
      PerAccount: float
      /// Annual fixed additions in the fully loaded view (build / years + sponsors * (CAC + onboarding) / years).
      LoadedFixedExtra: float }

let md5Stated =
    { Name = "displacement-md5"
      Fixed = 2500000.0
      PerSponsor = 43679.0
      Sponsors = 5.0
      PerAccount = 146.766
      LoadedFixedExtra = 1940000.0 / 5.0 + 5.0 * (125000.0 + 48000.0) / 5.0 }

/// Superseded bottom-up budget memo: $1,177,750 fixed and $75 per account, no sponsor term.
/// Source: research/commercial-opportunity/daf-servicer-bottom-up-operating-budget-2026-11-25.md line 48.
let memoStated =
    { Name = "superseded-budget-memo"; Fixed = 1177750.0; PerSponsor = 0.0; Sponsors = 0.0; PerAccount = 75.0; LoadedFixedExtra = 0.0 }

let closedForm (extraFixed: float) (m: ClosedForm) (feeBps: float) (balance: float) : float option =
    let margin = feeBps / 10000.0 - m.PerAccount / balance
    if margin <= 0.0 then None else Some((m.Fixed + m.Sponsors * m.PerSponsor + extraFixed) / margin)

/// Zero-based enterprise model: the two analytic cost points its summary states for full administration at a
/// $250k balance (00-executive-findings.md, answer 12: "$2.20M and $2.71M at $500M and $1B"), one sponsor per $500m.
type TwoPoint = { AssetsA: float; CostA: float; AssetsB: float; CostB: float }
let zbeStated = { AssetsA = 0.5e9; CostA = 2.20e6; AssetsB = 1.0e9; CostB = 2.71e6 }

/// Linear extrapolation of the two stated cost points: assets at which fee revenue equals cost.
let twoPointBreakEven (p: TwoPoint) (feeBps: float) : float option =
    let slope = (p.CostB - p.CostA) / (p.AssetsB - p.AssetsA)
    let intercept = p.CostA - slope * p.AssetsA
    let margin = feeBps / 10000.0 - slope
    if margin <= 0.0 then None else Some(intercept / margin)

/// Constraint-led commercial model: stated run-rate for the first full-service customer ($325k; 00-answers.md
/// answer 2), stated marginal cost per added customer ($89k base, 10 to 25 customers; 07-commercial-models.md), and
/// the mixed-order customer profiles (data/inputs/profiles.csv, mixes.csv): assets per customer in $.
type CustomerLadder = { FirstCustomerCost: float; MarginalPerCustomer: float; AssetsByCustomer: float list }
let cacStated =
    let profileAssets =
        Map.ofList [ "XS", 60.0 * 150000.0; "S", 300.0 * 200000.0; "M", 1500.0 * 180000.0; "L", 6000.0 * 120000.0 ]
    let pattern = [ "S"; "M"; "S"; "XS"; "M"; "S"; "L"; "S"; "M"; "XS" ]
    { FirstCustomerCost = 325000.0
      MarginalPerCustomer = 89000.0
      AssetsByCustomer = List.init 40 (fun i -> profileAssets.[pattern.[i % pattern.Length]]) }

/// Persistent break-even customers and assets from the stated ladder.
let ladderBreakEven (l: CustomerLadder) (feeBps: float) : (int * float) option =
    let cumulative = l.AssetsByCustomer |> List.scan (+) 0.0 |> List.tail
    let points =
        cumulative
        |> List.mapi (fun i assets ->
            let n = i + 1
            (float n, assets), assets * feeBps / 10000.0 - (l.FirstCustomerCost + float (n - 1) * l.MarginalPerCustomer))
    points
    |> List.rev
    |> List.takeWhile (fun (_, profit) -> profit >= 0.0)
    |> List.tryLast
    |> Option.map (fun ((n, assets), _) -> int n, assets)

// ================================================================================================ ZBE engine

module Zbe =
    open CompetitiveDisplacement.Inputs
    open ZeroBased.Domain
    open ZeroBased.Analysis

    let private rows (path: string) = File.ReadAllText path |> CompetitiveDisplacement.Csv.parse |> snd
    let dataDir = repoPath "research/zero-based-operational-economics/data"

    let inputs : Inputs =
        let mi f = Path.Combine(dataDir, "model-inputs", f)
        let rg f = Path.Combine(dataDir, "registers", f)
        let many f path = rows path |> List.map f |> collect
        match many parseActivity (rg "operational-activities.csv"), parseAssumptions (rows (mi "parameters.csv")),
              many parseRole (mi "roles.csv"), many parseConfig (mi "configurations.csv"), many parseFixed (mi "fixed-costs.csv"),
              many parseProgramme (mi "programmes.csv"), parseAssumptions (rows (mi "infrastructure-parameters.csv")),
              parseAssumptions (rows (mi "beneficium-parameters.csv")) with
        | Ok a, Ok p, Ok r, Ok c, Ok f, Ok pr, Ok i, Ok b ->
            { Activities = a; Params = p; Roles = r; Configs = c; Fixed = f; Programmes = pr; Infra = i; Beneficium = b }
        | _ -> failwith "zero-based enterprise model: inputs did not parse"

    let vals = baseVals inputs
    let iv = infraVals inputs

    /// The model's reference case: full administration (CFG-5), PG-HNW programme, deployment C1, analytic staffing.
    let eval (accounts: float) (sponsors: float) (balance: float) =
        evaluate false Base vals iv inputs (config inputs "CFG-5") ZeroBased.Infrastructure.C1
            (scenario vals (programme inputs "PG-HNW") accounts sponsors balance)

    /// The model's own sponsor rule (Outputs.fs): one sponsor per $500m, at least one, at most 20.
    let sponsorsFor (assets: float) = max 1.0 (min 20.0 (Math.Round(assets / 500e6)))

    /// One-time investment amortised, as Outputs.amortisedInvestment: cash lines for view 1; economic build value
    /// plus readiness and legal for views 2 and 3.
    let amortised (view: int) =
        let years = ZeroBased.Volume.v vals "amortisation_years"
        let lines = ZeroBased.Costs.oneTime Base inputs.Fixed
        let cash = lines |> List.filter (fun (_, _, vw, _) -> vw = "incremental") |> List.sumBy (fun (_, _, _, a) -> a)
        let econ =
            lines
            |> List.filter (fun (id, _, vw, _) -> vw = "allocated" || (vw = "incremental" && id <> "FC-301"))
            |> List.sumBy (fun (_, _, _, a) -> a)
        (if view = 1 then cash else econ) / years

    /// Own definition: 70-point log account grid, own sponsor rule, persistent.
    let ownCurve (balance: float) = breakEvenGrid |> List.map (fun a -> a, eval a (sponsorsFor (a * balance)) balance)

    let ownBreakEven (curve: (float * Eval) list) (balance: float) (view: int) (feeBps: float) (amort: float) =
        curve
        |> List.map (fun (a, e) -> a, a * balance * feeBps / 10000.0 - viewCost view e - amort)
        |> persistent

// ================================================================================================ CAC engine

module Cac =
    open ZeroBasedEconomics.Domain
    open ZeroBasedEconomics.Engine

    let private dir = repoPath "research/competitive-advantage-creation/zero-based-economics/data/inputs"

    let raw =
        let read (name: string) =
            let p = Path.Combine(dir, name)
            File.ReadAllText(if File.Exists p then p else Path.Combine(dir, "..", "registers", name))
        match ZeroBasedEconomics.Inputs.build read with
        | Ok i -> i
        | Error e -> failwithf "constraint-led commercial model: %s" e

    /// Base level, as the model's own headline tables use (Analysis.leveled, oriented base).
    let inp = realize (atOriented Base) raw

    /// A synthetic customer for the common definition: the model's own Phase II comparison profile (P2000:
    /// 9 grants and 2.5 contributions per account, exception intensity 1.0) at the stated accounts and balance.
    let customer (accounts: float) (balance: float) : CustomerVolume =
        { ProfileId = "common"
          Accounts = accounts
          AuaUsd = accounts * balance
          Grants = accounts * 9.0
          Contribs = accounts * 2.5
          Exceptions = accounts * 11.5 }

    let evalEqual (n: int) (assets: float) (balance: float) =
        let v = volumeOf inp F (List.init n (fun _ -> customer (assets / balance / float n) balance))
        evaluateVolume inp F { Customers = n; MixId = "mixed"; Factors = baseFactors; Tier = 1 } v

// ================================================================================================ CapMin engine

module Cap =
    open ServicingEconomics.Domain
    open ServicingEconomics.Economics
    open ServicingEconomics.Analysis
    open ServicingEconomics.Parameters
    open CapitalMinimization.Design
    open CapitalMinimization.Layers
    open CapitalMinimization.Development
    open CapitalMinimization.Designs

    let shape (n: int) (b: float) = equalSponsors n (sponsor "sponsor" 1000.0 b)

    /// As Program.designScenario: the layer charge is the view's cost less the design's own cost at the model's
    /// reference portfolio ($1bn, 5 sponsors, $250k) and is then a fixed annual amount.
    let designScenario (d: Design) (target: float) (view: View) (lc: LayerCosts) : Price -> Sponsor list -> Result =
        let ss = (shape 5 250000.0).Build 1.0e9
        let totalAt (x: Design) = (evaluateDesign x target (price 20.0) noStress ss).Base.TotalCost
        let evalDesign = match view with Standalone -> d | _ -> servicingOnly d
        let charge = servicingCost view lc totalAt d - totalAt evalDesign
        fun p sp -> (evaluateDesign evalDesign target p { noStress with Name = "layer charge"; ExtraordinaryCost = charge } sp).Base

    let independent = { baseLayers with UnboundBuild = minimumProductCost unboundBaseline 1.5; EchelonAnnual = 0.0 }

    /// Variants, named as the model's own scenario matrix (results.md section 13) names them.
    let variants : (string * string * (Price -> Sponsor list -> Result)) list =
        [ "capital-minimisation/F5-standalone-MSP", "AI-native independent (F5", designScenario f5 50.0 Standalone independent
          "capital-minimisation/F5-standalone-MSP+adjustments", "AI-native F5, standalone + steady-state adjustments", designScenario (withAdjustments f5) 50.0 Standalone baseLayers
          "capital-minimisation/F5-standalone-full-scope", "AI-native F5, standalone, full-scope platform base", designScenario f5 50.0 Standalone lyrLayers
          "capital-minimisation/F5-standalone-full-scope+adjustments", "AI-native F5, standalone + adjustments, full-scope", designScenario (withAdjustments f5) 50.0 Standalone lyrLayers
          "capital-minimisation/F3-standalone-MSP", "Founder-led staged (F3", designScenario f3 50.0 Standalone baseLayers ]

    /// Cash view for the common definition: F5 with steady-state adjustments, standalone on the MSP platform base,
    /// with the build amortisation line removed (it is not a recurring cash cost). Every other line is as published.
    let commonCash = designScenario (withAdjustments f5) 50.0 Standalone { baseLayers with UnboundBuild = 0.0 }
    let commonLoaded = designScenario (withAdjustments f5) 50.0 Standalone baseLayers

    let own (eval: Price -> Sponsor list -> Result) (feeBps: float) (balance: float) =
        assetsForMargin (eval (price feeBps)) (shape 5 balance) 0.0

    /// First-study organisation "Model B" (servicing-economics), operating and with its fully loaded lines.
    let modelB (org: Organization) : Price -> Sponsor list -> Result =
        fun p sp -> evaluate org sponsorActivities AiNative p noStress sp

// ================================================================================================ sources

let zbeSource =
    (readTable "research/zero-based-operational-economics/data/model-outputs/break-even.csv").Rows
    |> List.filter (fun r -> col "config" r = "CFG-5")

/// Source value from the model's own break-even.csv: Some None = "never" (Infinity), Some (Some x) = value.
let zbeSourceValue (balance: float) (view: int) (feeBps: float) (column: string) : float option option =
    zbeSource
    |> List.tryFind (fun r -> num "mean_balance" r = Some balance && num "view" r = Some(float view) && num "bps" r = Some feeBps)
    |> Option.map (fun r ->
        match col column r with
        | "Infinity" -> None
        | s -> tryNum s)

let cacSource = (readTable "research/competitive-advantage-creation/zero-based-economics/data/outputs/break-even.csv").Rows

let cacSourceValue (mix: string) (feeBps: float) (column: string) : float option option =
    cacSource
    |> List.tryFind (fun r -> col "mix" r = mix && col "model" r = "F" && num "bps" r = Some feeBps)
    |> Option.map (fun r -> num column r |> Option.map (fun musd -> musd * 1e6))

let parseMoney (cell: string) : float option =
    let c = cell.Trim()
    if c.StartsWith "not reached" then None
    else
        let body = c.TrimStart('$')
        let scale, digits =
            if body.EndsWith "B" then 1e9, body.TrimEnd('B')
            elif body.EndsWith "M" then 1e6, body.TrimEnd('M')
            elif body.EndsWith "k" then 1e3, body.TrimEnd('k')
            else 1.0, body
        tryNum digits |> Option.map (fun x -> x * scale)

let capResults = File.ReadAllLines(repoPath "research/commercial-opportunity/ai-native-capital-minimization/model/out/results.md") |> List.ofArray

/// Cells of the capital-minimisation scenario matrix (results.md section 13) for the row starting with `prefix`.
let capMatrixRow (prefix: string) : string list option =
    capResults
    |> List.skipWhile (fun l -> not (l.StartsWith "## 13."))
    |> List.tryFind (fun l -> l.StartsWith("| " + prefix))
    |> Option.map (fun l -> l.Split('|') |> List.ofArray |> List.map (fun c -> c.Trim()) |> List.filter (fun c -> c <> ""))

/// Published break-even for a (fee, balance) cell, where the matrix has that column.
let capSourceValue (prefix: string) (feeBps: float) (balance: float) : float option option =
    let column =
        match feeBps, balance with
        | 20.0, 250000.0 -> Some 3
        | 20.0, 100000.0 -> Some 4
        | 20.0, 500000.0 -> Some 5
        | 15.0, 250000.0 -> Some 6
        | _ -> None
    match capMatrixRow prefix, column with
    | Some cells, Some i when cells.Length > i -> Some(parseMoney cells.[i])
    | _ -> None

let capBaselineValue (label: string) : float option =
    capResults
    |> List.tryFind (fun l -> l.StartsWith("| " + label))
    |> Option.bind (fun l -> l.Split('|') |> Array.map (fun c -> c.Trim()) |> Array.filter (fun c -> c <> "") |> Array.tryLast)
    |> Option.bind parseMoney

let md5Source =
    (readTable "research/zero-based-operational-economics/data/model-outputs/baseline-reconstruction.csv").Rows
    |> List.find (fun r -> col "mode" r = "MD-5")

// ================================================================================================ own-definition rows

let zbeOwnRows : Row list =
    [ for b in balances do
        let curve = Zbe.ownCurve b
        let variants =
            [ "own/source-engine: view 1 cash, persistent, one sponsor per $500m, 70-point log account grid", 1, 0.0, "break_even_assets"
              "own/source-engine: view 2 allocated, persistent, one sponsor per $500m", 2, 0.0, "break_even_assets"
              "own/source-engine: view 3 standalone, persistent, one sponsor per $500m", 3, 0.0, "break_even_assets"
              "own/source-engine: view 2 allocated + investment recovery over 5 years, persistent", 2, Zbe.amortised 2, "with_investment_assets" ]
        for (definition, view, amort, column) in variants do
            for fee in fees do
                let accounts = Zbe.ownBreakEven curve b view fee amort
                let assets = accounts |> Option.map (fun a -> a * b)
                let source = zbeSourceValue b view fee column
                yield
                    { Model = "zero-based-enterprise (R-ZBE)"
                      FeeBps = fee
                      MeanBalance = Some b
                      Definition = definition
                      Assets = assets
                      Accounts = accounts
                      Verdict = judge assets source
                      Source = sourceText source
                      Note = joinNotes [ "source: data/model-outputs/break-even.csv, CFG-5"; "source grid step about 15%"; (if judge assets source = Differs then diffNote assets source else "") ] } ]

let zbeStatedRows : Row list =
    [ for fee in fees do
        let assets = twoPointBreakEven zbeStated fee
        let source = zbeSourceValue 250000.0 1 fee "break_even_assets"
        yield
            { Model = "zero-based-enterprise (R-ZBE)"
              FeeBps = fee
              MeanBalance = Some 250000.0
              Definition = "own/stated-inputs: line through the two analytic cost points the summary states ($2.20m at $500m, $2.71m at $1bn)"
              Assets = assets
              Accounts = assets |> Option.map (fun a -> a / 250000.0)
              Verdict = judge assets source
              Source = sourceText source
              Note =
                joinNotes
                    [ "not reproducible from stated inputs: the documents give cost points, not the 183-activity staffing step function"
                      diffNote assets source ] } ]

let cacOwnRows : Row list =
    [ for mix in [ "mixed"; "small"; "anchor"; "tiny" ] do
        for fee in fees do
            let be = ZeroBasedEconomics.Analysis.breakEvenFor Cac.inp mix ZeroBasedEconomics.Domain.F (Some fee)
            let outcome (n: int) = ZeroBasedEconomics.Engine.evaluate Cac.inp ZeroBasedEconomics.Domain.F (ZeroBasedEconomics.Analysis.sc n mix ZeroBasedEconomics.Domain.baseFactors 1)
            let views =
                [ "cash (founder unpaid up to 1,200 h)", be.CashCustomers, be.CashAuaM, "cash_aua_musd"
                  "fully loaded (founder at $123/h, build amortised over 5 years)", be.LoadedCustomers, be.LoadedAuaM, "loaded_aua_musd" ]
            for (view, customers, auaM, column) in views do
                let assets = auaM |> Option.map (fun m -> m * 1e6)
                let accounts = customers |> Option.map (fun n -> (outcome n).Volume.Accounts)
                let source = cacSourceValue mix fee column
                yield
                    { Model = "constraint-led-commercial (R-CAC)"
                      FeeBps = fee
                      MeanBalance = (match assets, accounts with Some a, Some n when n > 0.0 -> Some(Math.Round(a / n)) | _ -> None)
                      Definition = sprintf "own/source-engine: %s, persistent over 1-400 customers, customer mix '%s'" view mix
                      Assets = assets
                      Accounts = accounts
                      Verdict = judge assets source
                      Source = sourceText source
                      Note =
                        joinNotes
                            [ (match customers with Some n -> sprintf "%d customers" n | None -> "never within 400 customers")
                              "mean balance is not an input of this model; the value shown is assets / accounts of the profile mix at break-even"
                              "source: data/outputs/break-even.csv"
                              (if judge assets source = Differs then diffNote assets source else "") ] } ]

/// Single-customer break-even (the first mixed-order profile, a mid-size community foundation at $200k per
/// account, scaled up in 3% steps), as Analysis.singleCustomerBreakEvenAua. Source values are the prose figures.
let cacSingleRows : Row list =
    let published = Map.ofList [ (20.0, "cash"), 162.0e6; (30.0, "cash"), 114.0e6; (20.0, "loaded"), 360.0e6; (30.0, "loaded"), 231.0e6; (10.0, "cash"), 360.0e6 ]
    [ for fee in fees do
        let cash, loaded = ZeroBasedEconomics.Analysis.singleCustomerBreakEvenAua Cac.inp fee
        for (view, value) in [ "cash", cash; "loaded", loaded ] do
            let assets = value |> Option.map (fun m -> m * 1e6)
            let source = Map.tryFind (fee, view) published |> Option.map Some
            // Prose figures are rounded to $1m, so compare at that precision.
            let verdict =
                match assets, source with
                | Some a, Some(Some s) -> if abs (a - s) < 0.5e6 then Reproduces else Differs
                | _ -> judge assets source
            yield
                { Model = "constraint-led-commercial (R-CAC)"
                  FeeBps = fee
                  MeanBalance = Some 200000.0
                  Definition = sprintf "own/source-engine: single customer, %s, first crossing on a 3%% scale ladder" view
                  Assets = assets
                  Accounts = assets |> Option.map (fun a -> a / 200000.0)
                  Verdict = verdict
                  Source = sourceText source
                  Note = joinNotes [ "source: 07-commercial-models.md and 00-answers.md prose, rounded to $1m"; (if verdict = Differs then diffNote assets source else "") ] } ]

let cacStatedRows : Row list =
    [ for fee in fees do
        let be = ladderBreakEven cacStated fee
        let assets = be |> Option.map snd
        let source = cacSourceValue "mixed" fee "cash_aua_musd"
        yield
            { Model = "constraint-led-commercial (R-CAC)"
              FeeBps = fee
              MeanBalance = None
              Definition = "own/stated-inputs: first full-service customer $325k a year plus $89k per added customer, mixed customer order"
              Assets = assets
              Accounts = None
              Verdict = judge assets source
              Source = sourceText source
              Note =
                joinNotes
                    [ (match be with Some(n, _) -> sprintf "%d customers" n | None -> "never within 40 customers")
                      "the stated marginal cost is an average over customers 10 to 25 and does not describe customers 2 to 9"
                      (if judge assets source = Differs then diffNote assets source else "") ] } ]

let capOwnRows : Row list =
    [ for (model, prefix, eval) in Cap.variants do
        for b in balances do
            for fee in fees do
                let first, sustained = Cap.own eval fee b
                let source = capSourceValue prefix fee b
                yield
                    { Model = model + " (R-COM-019)"
                      FeeBps = fee
                      MeanBalance = Some b
                      Definition = "own/source-engine: fully costed standalone view, persistent, five equal sponsors, $10m asset grid to $20bn"
                      Assets = sustained
                      Accounts = sustained |> Option.map (fun a -> a / b)
                      Verdict = judge sustained source
                      Source = sourceText source
                      Note =
                        joinNotes
                            [ (if source.IsNone then "this cell is not published by the model (it publishes 20 bps at $100k/$250k/$500k and 15/25 bps at $250k)" else "source: model/out/results.md section 13")
                              (match first, sustained with
                               | Some f, Some s when f <> s -> sprintf "first crossing %s" (bn2 f)
                               | _ -> "")
                              (if judge sustained source = Differs then diffNote sustained source else "") ] } ]

/// Closed form from the fixed cost and marginal cost per account-year that the scenario matrix states (rounded).
let capStatedRows : Row list =
    [ for (model, prefix, _) in Cap.variants do
        match capMatrixRow prefix with
        | Some cells when cells.Length > 2 ->
            match parseMoney cells.[1], parseMoney cells.[2] with
            | Some fixedCost, Some marginal ->
                let stated = { Name = model; Fixed = fixedCost; PerSponsor = 0.0; Sponsors = 0.0; PerAccount = marginal; LoadedFixedExtra = 0.0 }
                for (fee, b) in [ 20.0, 250000.0; 20.0, 100000.0; 20.0, 500000.0; 15.0, 250000.0 ] do
                    let assets = closedForm 0.0 stated fee b
                    let source = capSourceValue prefix fee b
                    yield
                        { Model = model + " (R-COM-019)"
                          FeeBps = fee
                          MeanBalance = Some b
                          Definition = sprintf "own/stated-inputs: closed form from the stated fixed cost (%s) and marginal cost per account-year (%s)" (mn2 fixedCost) (usd marginal)
                          Assets = assets
                          Accounts = assets |> Option.map (fun a -> a / b)
                          Verdict = judge assets source
                          Source = sourceText source
                          Note =
                            joinNotes
                                [ "the stated marginal cost is measured between $1bn and $2bn at a $250k balance; staffing steps, per-sponsor costs and the balance-dependent account mix are not in the two stated figures"
                                  diffNote assets source ] }
            | _ -> ()
        | _ -> () ]

let servOwnRows : Row list =
    [ for (label, org, sourceLabel) in
          [ "operating", ServicingEconomics.Parameters.modelB, "Model B break-even, 5 sponsors, $250k balance, 20 bps"
            "fully loaded ($1.0m build amortisation + $250k sales)", ServicingEconomics.Parameters.fullyLoaded ServicingEconomics.Parameters.modelB, "Model B fully loaded break-even" ] do
        for b in balances do
            for fee in fees do
                let first, sustained = Cap.own (Cap.modelB org) fee b
                let source = if fee = 20.0 && b = 250000.0 then Some(capBaselineValue sourceLabel) else None
                yield
                    { Model = "servicing-economics/Model-B (first study, R-COM-046..)"
                      FeeBps = fee
                      MeanBalance = Some b
                      Definition = sprintf "own/source-engine: %s, persistent, five equal sponsors, $10m asset grid to $20bn" label
                      Assets = sustained
                      Accounts = sustained |> Option.map (fun a -> a / b)
                      Verdict = judge sustained source
                      Source = sourceText source
                      Note =
                        joinNotes
                            [ (if source.IsNone then "cell not published" else "source: ai-native-capital-minimization/model/out/results.md section 1 (the first study re-run unchanged)")
                              (match first, sustained with
                               | Some f, Some s when f <> s -> sprintf "first crossing %s" (bn2 f)
                               | _ -> "")
                              (if judge sustained source = Differs then diffNote sustained source else "") ] } ]

let md5OwnRows : Row list =
    [ for (label, extra, column) in
          [ "operating", 0.0, "break_even_assets"
            "fully loaded (build, acquisition and onboarding amortised over 5 years)", md5Stated.LoadedFixedExtra, "fully_loaded_assets" ] do
        for b in balances do
            for fee in fees do
                let assets = closedForm extra md5Stated fee b
                let source = if fee = 20.0 && b = 250000.0 then Some(num column md5Source) else None
                yield
                    { Model = "displacement-MD-5 (Phase II, R-CDP-016; superseded on cost inputs)"
                      FeeBps = fee
                      MeanBalance = Some b
                      Definition = sprintf "own/stated-inputs: closed form, %s; fixed $2.5m + 5 sponsors x $43,679 + $146.766 per account" label
                      Assets = assets
                      Accounts = assets |> Option.map (fun a -> a / b)
                      Verdict = judge assets source
                      Source = sourceText source
                      Note =
                        joinNotes
                            [ (if source.IsNone then "cell not published" else "source: zero-based-operational-economics/data/model-outputs/baseline-reconstruction.csv (the Phase II code re-run by the zero-based enterprise model)")
                              (if judge assets source = Differs then diffNote assets source + "; the source formula also amortises a per-account one-time migration cost that the documents do not state" else "") ] } ]

let memoOwnRows : Row list =
    let published = Map.ofList [ 50000.0, 2.356e9; 100000.0, 942.0e6; 200000.0, 725.0e6; 500000.0, 637.0e6 ]
    [ for b in [ 50000.0; 100000.0; 200000.0; 250000.0; 500000.0; 1000000.0 ] do
        for fee in fees do
            let assets = closedForm 0.0 memoStated fee b
            let source = if fee = 20.0 then Map.tryFind b published |> Option.map Some else None
            let verdict =
                match assets, source with
                | Some a, Some(Some s) -> if abs (a - s) <= 0.6e6 then Reproduces else Differs
                | _ -> judge assets source
            yield
                { Model = "superseded-budget-memo (2026-11-25; withdrawn by its own correction notice)"
                  FeeBps = fee
                  MeanBalance = Some b
                  Definition = "own/stated-inputs: closed form, $1,177,750 fixed + $75 per account, no sponsor term"
                  Assets = assets
                  Accounts = assets |> Option.map (fun a -> a / b)
                  Verdict = verdict
                  Source = sourceText source
                  Note =
                    joinNotes
                        [ (if source.IsNone then "cell not published" else "source: daf-servicer-bottom-up-operating-budget-2026-11-25.md, rounded to $1m")
                          (if verdict = Differs then diffNote assets source else "") ] } ]

// ================================================================================================ common definition

type CommonModel =
    { Label: string
      /// (balance, assets) -> recurring cash operating cost, fully loaded cost
      Cost: float -> float -> float * float
      CashNote: string
      LoadedNote: string }

let commonModels : CommonModel list =
    [ { Label = "zero-based-enterprise (R-ZBE)"
        Cost =
          fun b a ->
              let e = Zbe.eval (a / b) (float commonSponsors) b
              e.Views.View1, e.Views.View2 + Zbe.amortised 2
        CashNote = "view 1 incremental cash (founder 400 h unpaid; no build amortisation)"
        LoadedNote = "view 2 allocated plus $1.94m build value, readiness and legal amortised over 5 years" }
      { Label = "constraint-led-commercial (R-CAC)"
        Cost =
          fun b a ->
              let o = Cac.evalEqual commonSponsors a b
              o.EfCash, o.FullyLoaded
        CashNote = "cash (founder unpaid up to 1,200 h; sponsor bears payment-rail fees and reserved decisions); five synthetic customers on the model's own Phase II comparison profile (9 grants, 2.5 contributions per account)"
        LoadedNote = "fully loaded (founder hours at $123/h, shared allocation, qualification build amortised over 5 years)" }
      { Label = "capital-minimisation/F5+adjustments-MSP (R-COM-019)"
        Cost =
          fun b a ->
              let sp = (Cap.shape commonSponsors b).Build a
              (Cap.commonCash (ServicingEconomics.Parameters.price 20.0) sp).TotalCost, (Cap.commonLoaded (ServicingEconomics.Parameters.price 20.0) sp).TotalCost
        CashNote = "RE-CUT for the common definition: standalone F5 with steady-state adjustments, with the build-amortisation line removed; salaried founder and CTO at loaded cost remain"
        LoadedNote = "standalone F5 with steady-state adjustments on the MSP platform base, as published ($1.85bn headline)" }
      { Label = "servicing-economics/Model-B (first study, R-COM-046..)"
        Cost =
          fun b a ->
              let sp = (Cap.shape commonSponsors b).Build a
              let p = ServicingEconomics.Parameters.price 20.0
              (Cap.modelB ServicingEconomics.Parameters.modelB p sp).TotalCost, (Cap.modelB (ServicingEconomics.Parameters.fullyLoaded ServicingEconomics.Parameters.modelB) p sp).TotalCost
        CashNote = "operating view: assumes a platform already exists; lead and one engineer"
        LoadedNote = "adds $1.0m a year build amortisation and $250k sales" }
      { Label = "displacement-MD-5 (Phase II, R-CDP-016; superseded on cost inputs)"
        Cost =
          fun b a ->
              let accounts = a / b
              let operating = md5Stated.Fixed + md5Stated.Sponsors * md5Stated.PerSponsor + accounts * md5Stated.PerAccount
              // The $2.5m fixed cost contains $388k of build amortisation (zero-based enterprise report 02, section 3).
              operating - 388000.0, operating + md5Stated.LoadedFixedExtra
        CashNote = "RE-CUT for the common definition: closed form less the $388k build amortisation that the zero-based enterprise reconstruction found inside the $2.5m fixed cost"
        LoadedNote = "closed form plus build, acquisition and onboarding amortised over 5 years; build amortisation is then counted twice ($388k inside fixed cost and again here), as the reconstruction notes" } ]

let commonRows : Row list =
    [ for m in commonModels do
        for b in balances do
            let costs = commonGrid |> List.map (fun a -> a, m.Cost b a)
            for fee in fees do
                let profit pick = costs |> List.map (fun (a, c) -> a, a * fee / 10000.0 - pick c)
                let cash = persistent (profit fst)
                let cashFirst = firstCrossing (profit fst)
                let loaded = persistent (profit snd)
                let row definition assets note =
                    { Model = m.Label
                      FeeBps = fee
                      MeanBalance = Some b
                      Definition = definition
                      Assets = assets
                      Accounts = assets |> Option.map (fun a -> a / b)
                      Verdict = NoSource
                      Source = ""
                      Note = joinNotes [ note; (if assets.IsNone then "never within $20bn" else ""); "no source value exists on this definition" ] }
                yield row "common-cash/persistent: five equal sponsors, recurring cash operating cost, 1% asset grid $10m-$20bn" cash m.CashNote
                yield row "common-cash/first-crossing: as common-cash but the first grid point at which revenue covers cost" cashFirst m.CashNote
                yield row "common-loaded/persistent: five equal sponsors, each model's fully loaded view, 1% asset grid $10m-$20bn" loaded m.LoadedNote ]

// ================================================================================================ output

let allRows =
    zbeOwnRows @ zbeStatedRows @ cacOwnRows @ cacSingleRows @ cacStatedRows @ capOwnRows @ capStatedRows
    @ servOwnRows @ md5OwnRows @ memoOwnRows @ commonRows

let verdictText (v: Verdict) =
    match v with
    | Reproduces -> "true"
    | Differs -> "false"
    | NoSource -> "n/a"

let csvRows =
    allRows
    |> List.map (fun r ->
        [ r.Model
          f0 r.FeeBps
          (match r.MeanBalance with Some b -> f0 b | None -> "")
          r.Definition
          (match r.Assets with Some a -> f0 a | None -> "never")
          (match r.Accounts with Some a -> f0 a | None -> "")
          verdictText r.Verdict
          r.Source
          r.Note ])

let outPath = repoPath "report/exhibits/data/EXH-035-break-even.csv"
Directory.CreateDirectory(Path.GetDirectoryName outPath) |> ignore
File.WriteAllText(
    outPath,
    csvText
        [ "model"; "fee_bps"; "mean_balance"; "definition"; "break_even_assets_usd"; "break_even_accounts"; "reproduces_source"; "source_value"; "note" ]
        csvRows)

// ---------------------------------------------------------------------------------------------- printed comparison

let show (a: float option) = match a with Some x -> bn3 x | None -> "never"

printfn ""
printfn "=== 1. Recomputed against source-reported values (rows that have a source value) ==="
printfn "%-62s %4s %9s  %-12s %-12s %-5s %s" "model" "bps" "balance" "recomputed" "source" "ok" "definition"
allRows
|> List.filter (fun r -> r.Verdict <> NoSource)
|> List.iter (fun r ->
    printfn "%-62s %4.0f %9s  %-12s %-12s %-5s %s"
        (r.Model.Substring(0, min 62 r.Model.Length)) r.FeeBps
        (match r.MeanBalance with Some b -> f0 b | None -> "-") (show r.Assets)
        (match tryNum r.Source with Some s -> bn3 s | None -> r.Source) (verdictText r.Verdict)
        (r.Definition.Substring(0, min 70 r.Definition.Length)))

let counts = allRows |> List.countBy (fun r -> r.Verdict)
printfn ""
printfn "rows: %d; reproduce source: %d; differ: %d; no source value on that definition: %d"
    allRows.Length
    (counts |> List.tryFind (fun (v, _) -> v = Reproduces) |> Option.map snd |> Option.defaultValue 0)
    (counts |> List.tryFind (fun (v, _) -> v = Differs) |> Option.map snd |> Option.defaultValue 0)
    (counts |> List.tryFind (fun (v, _) -> v = NoSource) |> Option.map snd |> Option.defaultValue 0)

printfn ""
printfn "=== 2. Common definition, break-even assets by model (persistent cash | first crossing | fully loaded) ==="
for fee in fees do
    printfn "--- %.0f bps" fee
    printfn "%-62s %s" "model" (balances |> List.map (fun b -> sprintf "%-30s" ("$" + n0 b)) |> String.concat "")
    for m in commonModels do
        let cell (b: float) (kind: string) =
            commonRows
            |> List.tryFind (fun r -> r.Model = m.Label && r.FeeBps = fee && r.MeanBalance = Some b && r.Definition.StartsWith kind)
            |> Option.map (fun r -> match r.Assets with Some a -> (a / 1e9).ToString("0.00", inv) | None -> "never")
            |> Option.defaultValue "?"
        printfn "%-62s %s" (m.Label.Substring(0, min 62 m.Label.Length))
            (balances |> List.map (fun b -> sprintf "%-30s" (sprintf "%s | %s | %s" (cell b "common-cash/persistent") (cell b "common-cash/first") (cell b "common-loaded"))) |> String.concat "")

// ---------------------------------------------------------------------------------------------- cost bridge
// Annual cost at one operating point, by category, from each engine: the Phase II model's own break-even point
// (7,696 accounts, five sponsors, $250k mean balance, $1.924bn; fee revenue at 20 bps = $3.85m).

let pointAccounts = 7696.0
let pointBalance = 250000.0
let pointAssets = pointAccounts * pointBalance

let zbeAt = Zbe.eval pointAccounts 5.0 pointBalance
let cacAt = Cac.evalEqual 5 pointAssets pointBalance
let capAt = (CapitalMinimization.Design.evaluateDesign (CapitalMinimization.Designs.withAdjustments CapitalMinimization.Designs.f5) 50.0 (ServicingEconomics.Parameters.price 20.0) ServicingEconomics.Domain.noStress ((Cap.shape 5 pointBalance).Build pointAssets))
let capLoadedAt = (Cap.commonLoaded (ServicingEconomics.Parameters.price 20.0) ((Cap.shape 5 pointBalance).Build pointAssets)).TotalCost
let capCashAt = (Cap.commonCash (ServicingEconomics.Parameters.price 20.0) ((Cap.shape 5 pointBalance).Build pointAssets)).TotalCost

let zbePool (names: string list) = zbeAt.Staffing.Pools |> List.filter (fun p -> List.contains p.Pool names) |> List.sumBy (fun p -> p.Cost)
let zbePoolHours (names: string list) = zbeAt.Staffing.Pools |> List.filter (fun p -> List.contains p.Pool names) |> List.sumBy (fun p -> p.Hours)
let zbePoolFte (names: string list) = zbeAt.Staffing.Pools |> List.filter (fun p -> List.contains p.Pool names) |> List.sumBy (fun p -> p.DedicatedFte)
let zbeFixed (categories: string list) = zbeAt.Views.Lines |> List.filter (fun l -> l.View = "incremental" && List.contains l.Category categories) |> List.sumBy (fun l -> l.Amount)
let cacRole (names: string list) = cacAt.Roles |> List.filter (fun r -> List.contains r.RoleId names) |> List.sumBy (fun r -> r.Cash)
let cacRoleHours (names: string list) = cacAt.Roles |> List.filter (fun r -> List.contains r.RoleId names) |> List.sumBy (fun r -> r.Hours)
let cacRoleFounder (names: string list) = cacAt.Roles |> List.filter (fun r -> List.contains r.RoleId names) |> List.sumBy (fun r -> r.FounderHours)
let cacRoleEmployees (names: string list) = cacAt.Roles |> List.filter (fun r -> List.contains r.RoleId names) |> List.sumBy (fun r -> r.Employees)
let cacExpense (categories: string list) =
    cacAt.Lines |> List.filter (fun l -> l.Bearer = ZeroBasedEconomics.Engine.EF && List.contains l.Expense.Category categories) |> List.sumBy (fun l -> l.Cash)
let cacCoverage = cacAt.Coverage |> List.sumBy (fun c -> c.Annual)
let cacSponsorPayments =
    cacAt.Lines |> List.filter (fun l -> l.Bearer = ZeroBasedEconomics.Engine.Sponsor) |> List.sumBy (fun l -> l.Gross)

/// (category, constraint-led cash, zero-based enterprise view 1 cash, what the line contains)
let bridgeLines : (string * float * float * string) list =
    let cacInfra = cacExpense [ "database"; "hosting"; "storage"; "networking"; "monitoring"; "email"; "security"; "ai" ]
    let cacAssurance = cacExpense [ "audit"; "compliance"; "insurance"; "legal"; "legal-acquisition" ]
    let cacOther = cacAt.EfNonLaborCash - cacInfra - cacAssurance
    let zbeAssurance = zbeFixed [ "assurance"; "insurance"; "legal" ]
    let zbeOtherFixed = zbeAt.Views.FixedIncremental - zbeAssurance - zbeFixed [ "labour" ]
    [ "platform engineering", cacRole [ "engineering" ] + cacCoverage, zbePool [ "ENG" ] + zbeFixed [ "labour" ],
      sprintf "constraint-led: %.0f h, %d employee, founder %.0f h unpaid, review retainer; enterprise: %.0f h on %.0f dedicated engineers plus on-call pay" (cacRoleHours [ "engineering" ]) (cacRoleEmployees [ "engineering" ]) (cacRoleFounder [ "engineering" ]) (zbePoolHours [ "ENG" ]) (zbePoolFte [ "ENG" ])
      "operations, finance, control, authorisation, support", cacRole [ "operations"; "support" ], zbePool [ "OPS"; "FINANCE"; "CONTROL"; "AUTH" ] + zbeAt.Views.BackupCash,
      sprintf "constraint-led: %.0f h, %d employees; enterprise: %.0f h on %.0f dedicated staff plus backup cover" (cacRoleHours [ "operations"; "support" ]) (cacRoleEmployees [ "operations"; "support" ]) (zbePoolHours [ "OPS"; "FINANCE"; "CONTROL"; "AUTH" ]) (zbePoolFte [ "OPS"; "FINANCE"; "CONTROL"; "AUTH" ])
      "charity and compliance analysis", cacRole [ "compliance" ], zbePool [ "COMPLIANCE" ],
      sprintf "constraint-led: %.0f h contracted; enterprise: %.0f h on %.0f dedicated staff" (cacRoleHours [ "compliance" ]) (zbePoolHours [ "COMPLIANCE" ]) (zbePoolFte [ "COMPLIANCE" ])
      "management, sales, implementation", cacRole [ "management"; "implementation" ], zbePool [ "COMM"; "EXT" ],
      sprintf "constraint-led: %.0f h of which founder %.0f h unpaid; enterprise: %.0f h on %.0f dedicated staff, founder 400 h unpaid" (cacRoleHours [ "management"; "implementation" ]) (cacRoleFounder [ "management"; "implementation" ]) (zbePoolHours [ "COMM"; "EXT" ]) (zbePoolFte [ "COMM"; "EXT" ])
      "assurance, insurance, counsel", cacAssurance, zbeAssurance, "SOC examinations, penetration test, insurance, counsel"
      "per-event external cost (payment rails, screening, mail)", 0.0, zbeAt.Views.ExternalCash,
      sprintf "constraint-led places payment-rail fees with the sponsor (%s a year at this point); enterprise charges per-event external cost to the servicer" (usd cacSponsorPayments)
      "infrastructure and charity-data upkeep", cacInfra, zbeAt.Views.InfraCash + zbeAt.Views.CharityDataUpkeep, "cloud, monitoring, AI inference, public-data pipeline"
      "recruiting and turnover of dedicated staff", 0.0, zbeAt.Views.LabourCash - (zbeAt.Staffing.Pools |> List.sumBy (fun p -> p.Cost)),
      sprintf "enterprise: $8,000 a year for each of %.0f dedicated staff; constraint-led carries $6,000 per employee inside its role costs" zbeAt.Staffing.DedicatedFte
      "other fixed lines", cacOther, zbeOtherFixed, "tooling, administration, sales programme, risk retainers, escrow, key-person cover" ]

printfn ""
printfn "=== 3. Annual cost at one operating point (%s accounts, 5 sponsors, $%s mean balance, %s; fee revenue at 20 bps %s) ===" (n0 pointAccounts) (n0 pointBalance) (bn3 pointAssets) (mn2 (pointAssets * 0.002))
printfn "displacement MD-5 (stated closed form):                         %s" (mn2 (md5Stated.Fixed + 5.0 * md5Stated.PerSponsor + pointAccounts * md5Stated.PerAccount))
printfn "zero-based enterprise, view 1 cash / view 2 / view 3:           %s / %s / %s" (mn2 zbeAt.Views.View1) (mn2 zbeAt.Views.View2) (mn2 zbeAt.Views.View3)
printfn "constraint-led commercial, cash / fully loaded:                 %s / %s" (mn2 cacAt.EfCash) (mn2 cacAt.FullyLoaded)
printfn "capital-minimisation F5+adjustments: design / cash re-cut / standalone MSP: %s / %s / %s" (mn2 capAt.Base.TotalCost) (mn2 capCashAt) (mn2 capLoadedAt)
printfn ""
printfn "%-58s %14s %14s %12s  %s" "category" "constraint-led" "enterprise" "difference" "content"
bridgeLines |> List.iter (fun (name, c, z, what) -> printfn "%-58s %14s %14s %12s  %s" name (usd c) (usd z) (usd (z - c)) what)
let bridgeCac = bridgeLines |> List.sumBy (fun (_, c, _, _) -> c)
let bridgeZbe = bridgeLines |> List.sumBy (fun (_, _, z, _) -> z)
printfn "%-58s %14s %14s %12s" "sum of lines" (usd bridgeCac) (usd bridgeZbe) (usd (bridgeZbe - bridgeCac))
printfn "%-58s %14s %14s" "engine total (check)" (usd cacAt.EfCash) (usd zbeAt.Views.View1)

printfn ""
printfn "hours and people at the operating point"
printfn "  enterprise: vendor hours %.0f (%.0f minutes per account), sponsor hours %.0f, dedicated FTE %.0f, founder hours %.0f"
    zbeAt.Totals.VendorHours (zbeAt.Totals.VendorHours * 60.0 / pointAccounts) zbeAt.Totals.SponsorHours zbeAt.Staffing.DedicatedFte (zbeAt.Staffing.Pools |> List.sumBy (fun p -> p.FounderHours))
printfn "  enterprise staffed pool hours %.0f; labour cash per staffed pool hour %s" (zbeAt.Staffing.Pools |> List.sumBy (fun p -> p.Hours)) (usd (zbeAt.Views.LabourCash / (zbeAt.Staffing.Pools |> List.sumBy (fun p -> p.Hours))))
let cacHours = cacAt.Roles |> List.sumBy (fun r -> r.Hours)
printfn "  constraint-led: servicer hours %.0f (%.0f minutes per account) of which founder %.0f unpaid; sponsor hours %.0f; employees %d; contract hours %.0f"
    cacHours (cacHours * 60.0 / pointAccounts) cacAt.FounderHours cacAt.SponsorHours cacAt.Employees cacAt.ContractHours
printfn "  constraint-led labour cash per paid hour %s; sponsor-borne cost %s a year" (usd (cacAt.LaborCash / (cacHours - cacAt.FounderHours))) (usd cacAt.SponsorCost)
printfn "  capital-minimisation F5+adjustments: employees %.1f, contracted FTE %.1f, account-level minutes per account %.1f"
    capAt.Headcount capAt.ContractedFte capAt.HumanMinutesPerAccount
printfn "  grants per account: enterprise %.2f; constraint-led 9.00 (common profile)" (zbeAt.Counts.Grants / pointAccounts)

// Labour difference split into volume (hours) and price (cost per paid hour, which carries minimum staffing and idle capacity).
let zbeStaffedHours = zbeAt.Staffing.Pools |> List.sumBy (fun p -> p.Hours)
let zbePaidHours = zbeStaffedHours - (zbeAt.Staffing.Pools |> List.sumBy (fun p -> p.FounderHours))
let cacPaidHours = cacHours - cacAt.FounderHours
let cacRate = cacAt.LaborCash / cacPaidHours
let zbeRate = zbeAt.Views.LabourCash / zbePaidHours
printfn "  labour cash: enterprise %s on %.0f paid hours (%s an hour); constraint-led %s on %.0f paid hours (%s an hour)" (usd zbeAt.Views.LabourCash) zbePaidHours (usd zbeRate) (usd cacAt.LaborCash) cacPaidHours (usd cacRate)
printfn "  labour difference %s = hours effect %s (extra paid hours at the constraint-led rate) + rate and capacity effect %s (enterprise hours at the rate difference)"
    (usd (zbeAt.Views.LabourCash - cacAt.LaborCash)) (usd ((zbePaidHours - cacPaidHours) * cacRate)) (usd (zbePaidHours * (zbeRate - cacRate)))
printfn "  dedicated capacity: enterprise %.0f FTE for %.0f staffed hours (%.0f hours per FTE); constraint-led %d employees plus %.0f contract hours"
    zbeAt.Staffing.DedicatedFte zbeStaffedHours (zbeStaffedHours / zbeAt.Staffing.DedicatedFte) cacAt.Employees cacAt.ContractHours

// Break-even bridge: start from the constraint-led cash cost curve (common definition, 20 bps, $250k) and add each
// category difference measured at the operating point as a fixed annual charge, cumulatively.
let cacCurve = commonGrid |> List.map (fun a -> a, fst (commonModels.[1].Cost pointBalance a))
let zbeCommon = commonGrid |> List.map (fun a -> a, a * 0.002 - fst (commonModels.[0].Cost pointBalance a)) |> persistent
let bridgeSteps =
    bridgeLines
    |> List.scan (fun (_, charge) (name, c, z, _) -> name, charge + (z - c)) ("constraint-led commercial, common-cash", 0.0)
    |> List.map (fun (name, charge) -> name, charge, cacCurve |> List.map (fun (a, cost) -> a, a * 0.002 - cost - charge) |> persistent)
printfn ""
printfn "=== 4. Break-even bridge at 20 bps, $250k, five sponsors (category differences applied as fixed charges, cumulative) ==="
bridgeSteps |> List.iter (fun (name, charge, be) -> printfn "%-58s cumulative charge %12s  break-even %s" name (usd charge) (show be))
printfn "%-58s %31s  break-even %s" "zero-based enterprise, common-cash (engine)" "" (show zbeCommon)
printfn "%-58s %31s  break-even %s" "zero-based enterprise, own definition (1 sponsor per $500m)" "" (zbeOwnRows |> List.find (fun r -> r.FeeBps = 20.0 && r.MeanBalance = Some 250000.0 && r.Definition.Contains "view 1") |> fun r -> show r.Assets)

// Scale sensitivity of each cash cost curve (common definition, $250k): cost at $0.5bn, $1bn, $2bn, $4bn.
printfn ""
printfn "=== 5. Cash cost by scale, common definition ($250k, five sponsors), $m ==="
for m in commonModels do
    let at a = fst (m.Cost pointBalance a) / 1e6
    printfn "%-62s  $0.25bn %.2f  $0.5bn %.2f  $1bn %.2f  $2bn %.2f  $4bn %.2f  slope $2bn-$4bn per account %s"
        (m.Label.Substring(0, min 62 m.Label.Length)) (at 0.25e9) (at 0.5e9) (at 1e9) (at 2e9) (at 4e9) (usd ((at 4e9 - at 2e9) * 1e6 / (2e9 / pointBalance)))

printfn ""
printfn "wrote %s (%d rows)" outPath allRows.Length
