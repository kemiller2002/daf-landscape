// ReproduceMarket.fsx
// Re-computation, within the research programme, of the headline market and cost figures used in
// the report outline (Parts 1, 2, 3, 7 and 10). Writes report/canonical/calculations.json.
//
// This is "reproduced" arithmetic by the same model family that produced the research. It is not
// independent verification. No input is adjusted to reach a reported number: every figure is
// computed by the rule written in its `method`, and every difference is recorded.
//
// Run:  dotnet fsi report/validation/reproduction/ReproduceMarket.fsx
// (Reproduce.fsx must have been run first: the break-even entries read EXH-035-break-even.csv.)

#load "Common.fsx"

open System
open System.IO
open Common

// ---------------------------------------------------------------------------------------------
// Types and comparison helpers
// ---------------------------------------------------------------------------------------------

/// One reported number set beside its recomputed value, both in display units.
type Check =
    { Label: string
      Reported: float
      Got: float
      Digits: int
      Unit: string }

type Calc =
    { Quantity: string
      OutlineIds: string list
      Refs: string list
      Inputs: string list
      Method: string
      Checks: Check list
      /// Parts of the quantity that could not be recomputed, with what is missing. A calculation whose
      /// recomputed parts all agree is "reproduced" even when other parts are listed here; the note says so.
      Missing: string list
      Note: string }

let chk label (reported: float) (got: float) digits unit' =
    { Label = label; Reported = reported; Got = got; Digits = digits; Unit = unit' }

let roundTo (digits: int) (x: float) = Math.Round(x, digits, MidpointRounding.AwayFromZero)

/// A check agrees when the recomputed value rounds to the reported value at the reported precision.
let agrees (c: Check) = roundTo c.Digits c.Got = roundTo c.Digits c.Reported

let fmt (digits: int) (x: float) =
    if Double.IsNaN x then "(no row in the input file)"
    else x.ToString((if digits <= 0 then "#,##0" else "#,##0." + String('0', digits)), inv)

let reportedText (cs: Check list) =
    cs |> List.map (fun c -> sprintf "%s %s%s" c.Label (fmt c.Digits c.Reported) c.Unit) |> String.concat "; "

let reproducedText (cs: Check list) =
    cs |> List.map (fun c -> sprintf "%s %s%s" c.Label (fmt (c.Digits + 2) c.Got) c.Unit) |> String.concat "; "

let status (c: Calc) =
    match c.Checks, c.Missing with
    | [], _ -> "not-reproducible"
    | cs, _ when cs |> List.forall agrees -> "reproduced"
    | _ -> "reproduced-with-difference"

let differences (c: Calc) =
    c.Checks
    |> List.filter (agrees >> not)
    |> List.map (fun k ->
        sprintf "%s: reported %s%s, recomputed %s%s" k.Label (fmt k.Digits k.Reported) k.Unit (fmt (k.Digits + 2) k.Got) k.Unit)

// ---------------------------------------------------------------------------------------------
// Data access
// ---------------------------------------------------------------------------------------------

let D = "data/mission-2026-11-14/"
let pPanel = D + "dafrc-sponsor-schedule-d-fy2019-2024.csv"
let pCorrected = D + "dafrc-corrected-market-totals.csv"
let pNetted = D + "dafrc-market-totals-netted.csv"
let pAccounts = D + "dafrc-market-accounts-restated.csv"
let pConc = D + "daf-concentration-fy2021-2025.csv"
let pTail = D + "daf-long-tail-sponsors-fy2021-2024.csv"
let pMortality = D + "sponsor-mortality-summary.csv"
let pTierB = D + "tier-b-daf-exit-reasons.csv"
let pCost = D + "sponsor-cost-structure.csv"
let pCostSummary = D + "sponsor-cost-structure-summary.csv"
let pTailCost = D + "long-tail-operating-cost-2026-11-19.csv"
let pTailFees = D + "tail-realised-fees-all-2026-11-20.csv"
let pContractors = D + "form990-contractors-harvest-full.csv"
let pContractors25 = D + "form990-contractors-fy2025-refresh.csv"
let pGraph = D + "relationship-graph-edges-consolidated-2026-11-19.csv"
let pException = D + "exception-proxy-refined-2026-11-19.csv"
let pDonorInfo = D + "donor-info-defaults-top20-2026-11-19.csv"
let pFeeCensus = D + "cf-daf-fee-census-2026.csv"
let pVendorMapV1 = D + "cf-vendor-map-by-ein.csv"
let pVendorMapV2 = D + "cf-vendor-map-by-ein-v2.csv"
let pBenchmarks = D + "nonprofit-daf-revenue-benchmarks-2021-2026.csv"
let pPrices = "data/commercial-opportunity/servicing-economics/price-observations.csv"
let pExhibit = "report/exhibits/data/EXH-035-break-even.csv"
let R = "research/mission-2026-11-14/"

let rows (path: string) = (readTable path).Rows
let ein (s: string) = s.Replace("-", "").Trim().PadLeft(9, '0')
let isOne (name: string) row = col name row = "1"
let quartile (q: float) (xs: float list) =
    // linear interpolation between order statistics (the "inclusive" rule)
    let a = xs |> List.sort |> List.toArray
    let h = q * float (a.Length - 1)
    let lo = int (floor h)
    let hi = min (a.Length - 1) (lo + 1)
    a.[lo] + (h - float lo) * (a.[hi] - a.[lo])

let bn (x: float) = x / 1e9
let mn (x: float) = x / 1e6
let pc (x: float) = x * 100.0
let bps (x: float) = x * 1e4

// --- sponsor panel as published (FY2024) -------------------------------------------------------
let panel = rows pPanel
let panel24 = panel |> List.filter (fun r -> col "fiscal_year_end" r = "2024")
let panelYear (y: string) = panel |> List.filter (fun r -> col "fiscal_year_end" r = y)
let pubAssets = panel24 |> List.map (numOr0 "eoy_daf_assets")
let pubAssetsTotal = List.sum pubAssets
let pubGrants = panel24 |> List.sumBy (numOr0 "total_daf_grants")
let pubContribs = panel24 |> List.sumBy (numOr0 "total_daf_contributions")
let pubAccounts = panel24 |> List.sumBy (numOr0 "number_of_daf_accounts")
let assetsByEin24 = panel24 |> List.map (fun r -> ein (col "ein" r), numOr0 "eoy_daf_assets" r) |> Map.ofList

// --- corrected totals --------------------------------------------------------------------------
let correctedTotals = rows pCorrected
let corrected (year: string) (metric: string) =
    correctedTotals
    |> List.find (fun r -> col "fiscal_year" r = year && col "metric" r = metric)
    |> numOr0 "corrected_value"

// --- corrected sponsor panel (long-tail file carries every FY2024 sponsor) ---------------------
let tailFile = rows pTail
let corr24 =
    tailFile |> List.filter (fun r -> let b = col "size_band_fy2024" r in b <> "" && b <> "not_in_fy2024")
let corrAssets = corr24 |> List.map (numOr0 "daf_assets_fy2024")
let corrAssetsTotal = List.sum corrAssets

// --- netting -------------------------------------------------------------------------------------
let netted = rows pNetted
let netRow (year: string) (metric: string) (tier: string) =
    netted |> List.find (fun r -> col "fiscal_year" r = year && col "metric" r = metric && col "tier" r = tier)
let netting (year: string) (tier: string) = netRow year "daf_grants" tier |> numOr0 "r5_netting_amount"

// --- account restatements ----------------------------------------------------------------------
let accountRows = rows pAccounts
let accountTotal (year: string) (variant: string) (metric: string) =
    accountRows
    |> List.find (fun r ->
        col "row_type" r = "total" && col "fiscal_year" r = year && (col "variant" r).StartsWith variant
        && col "metric" r = metric)
    |> numOr0 "value"

let cagr (first: float) (last: float) (years: float) = Math.Pow(last / first, 1.0 / years) - 1.0

// ---------------------------------------------------------------------------------------------
// Calculations
// ---------------------------------------------------------------------------------------------

let grossGrants24 = corrected "2024" "daf_grants"
let grossContribs24 = corrected "2024" "daf_contributions"
let assets23 = corrected "2023" "daf_assets_eoy"
let assets24 = corrected "2024" "daf_assets_eoy"
let net24 = netting "2024" "central"

let calcGrants =
    { Quantity = "FY2024 DAF grants: published gross, corrected gross and netted (central tier)"
      OutlineIds = [ "DAF-01.01.01.01"; "DAF-02.05.03.02"; "DAF-10.02.01.01" ]
      Refs = [ "R-MIS-202-F02"; "R-MIS-132-F01"; "R-MIS-090-F01" ]
      Inputs = [ pPanel; pTail; pCorrected; pNetted ]
      Method =
        "Published gross = sum of total_daf_grants over the 1,512 FY2024 rows of the compiler's panel. Corrected gross = sum of daf_grants_fy2024 over the corrected sponsor panel, checked against the corrected-totals table. Netted = corrected gross minus the central-tier sponsor-to-sponsor amount."
      Checks =
        [ chk "published gross" 64.60 (bn pubGrants) 2 "bn"
          chk "corrected gross (sponsor rows)" 66.44 (bn (corr24 |> List.sumBy (numOr0 "daf_grants_fy2024"))) 2 "bn"
          chk "corrected gross (totals table)" 66.44 (bn grossGrants24) 2 "bn"
          chk "netted, central" 58.41 (bn (grossGrants24 - net24)) 2 "bn"
          chk "correction to published gross" 1.84 (bn (grossGrants24 - pubGrants)) 2 "bn" ]
      Missing = []
      Note =
        "The netting amount itself is taken from the netted-totals table; the Schedule I grant lines behind it are cached outside the repository data files and were not re-read." }

let calcContribs =
    { Quantity = "FY2024 DAF contributions: published, corrected and netted (central tier)"
      OutlineIds = [ "DAF-02.04.02.01" ]
      Refs = [ "R-MIS-132-F01"; "R-MIS-090-F01" ]
      Inputs = [ pPanel; pTail; pCorrected; pNetted ]
      Method =
        "Published = sum of total_daf_contributions over FY2024 panel rows. Corrected = sum over the corrected sponsor panel. Netted = corrected minus the same central-tier amount removed from grants."
      Checks =
        [ chk "published" 90.57 (bn pubContribs) 2 "bn"
          chk "corrected (sponsor rows)" 92.77 (bn (corr24 |> List.sumBy (numOr0 "daf_contributions_fy2024"))) 2 "bn"
          chk "netted, central" 84.74 (bn (grossContribs24 - net24)) 2 "bn"
          chk "correction to published" 2.20 (bn (grossContribs24 - pubContribs)) 2 "bn" ]
      Missing = []
      Note = "" }

let calcPayout =
    let netLow = grossGrants24 - netting "2024" "upper"
    let netHigh = grossGrants24 - netting "2024" "lower"
    { Quantity = "FY2024 aggregate payout rate, gross and netted (grants over prior-year-end assets)"
      OutlineIds = [ "DAF-10.02.01.01" ]
      Refs = [ "R-MIS-214-F01"; "R-MIS-132-F04"; "R-MIS-022-F08" ]
      Inputs = [ pCorrected; pNetted; pPanel ]
      Method =
        "Corrected FY2024 grants divided by corrected FY2023 year-end assets; the netted rate removes the central-tier sponsor-to-sponsor amount from the numerator only; the range uses the lower and upper netting tiers. The published rate uses published-panel sums for both years."
      Checks =
        [ chk "gross, corrected" 25.9 (pc (grossGrants24 / assets23)) 1 "%"
          chk "netted, central" 22.8 (pc ((grossGrants24 - net24) / assets23)) 1 "%"
          chk "netted, upper tier" 22.2 (pc (netLow / assets23)) 1 "%"
          chk "netted, lower tier" 23.2 (pc (netHigh / assets23)) 1 "%"
          chk "published basis" 25.2 (pc (pubGrants / (panelYear "2023" |> List.sumBy (numOr0 "eoy_daf_assets")))) 1 "%" ]
      Missing = []
      Note = "Opening assets are not netted: a transfer leaves one sponsor's assets and enters another's, so the denominator is unchanged." }

let calcNetting =
    { Quantity = "Sponsor-to-sponsor transfers removed by netting, by year and tier, and as a share of gross FY2024 grants"
      OutlineIds = [ "DAF-02.04.02.01"; "DAF-10.02.03.01"; "DAF-10.02.01.01" ]
      Refs = [ "R-MIS-202-F01" ]
      Inputs = [ pNetted ]
      Method =
        "Read r5_netting_amount by fiscal year and tier; divide the FY2024 lower and upper amounts by corrected gross FY2024 grants. Check that corrected minus netting equals the table's netted value in every row."
      Checks =
        [ chk "FY2021 central" 5.52 (bn (netting "2021" "central")) 2 "bn"
          chk "FY2022 central" 6.40 (bn (netting "2022" "central")) 2 "bn"
          chk "FY2023 central" 4.05 (bn (netting "2023" "central")) 2 "bn"
          chk "FY2024 central" 8.03 (bn net24) 2 "bn"
          chk "FY2024 lower" 6.95 (bn (netting "2024" "lower")) 2 "bn"
          chk "FY2024 upper" 9.42 (bn (netting "2024" "upper")) 2 "bn"
          chk "FY2024 lower share of gross" 11.0 (pc (netting "2024" "lower" / grossGrants24)) 0 "%"
          chk "FY2024 upper share of gross" 14.0 (pc (netting "2024" "upper" / grossGrants24)) 0 "%"
          chk "rows where corrected - netting <> netted" 0.0
              (netted
               |> List.filter (fun r -> abs (numOr0 "corrected_value" r - numOr0 "r5_netting_amount" r - numOr0 "netted_value" r) > 1.0)
               |> List.length |> float) 0 "" ]
      Missing = []
      Note =
        "The outline's 'about 11% to 14%' is 10.5% to 14.2% of corrected gross grants ($66.44bn); the lower end rounds to 10%, or to 11% only against the published gross ($64.60bn: 10.8% to 14.6%). The central tier is 12.1%." }

let calcGrowth =
    let g y = corrected y "daf_grants"
    let n y = g y - netting y "central"
    { Quantity = "Grant growth, gross and netted, FY2023 and FY2024"
      OutlineIds = [ "DAF-03.01.01.02" ]
      Refs = [ "R-MIS-202-F02"; "R-MIS-090-F01" ]
      Inputs = [ pCorrected; pNetted ]
      Method = "Year-on-year change in corrected grants, before and after removing the central-tier netting amount of each year."
      Checks =
        [ chk "FY2024 gross" 21.2 (pc (g "2024" / g "2023" - 1.0)) 1 "%"
          chk "FY2024 netted" 15.0 (pc (n "2024" / n "2023" - 1.0)) 1 "%"
          chk "FY2023 gross" -1.4 (pc (g "2023" / g "2022" - 1.0)) 1 "%"
          chk "FY2023 netted" 3.2 (pc (n "2023" / n "2022" - 1.0)) 1 "%" ]
      Missing = []
      Note = "" }

let calcAssets =
    { Quantity = "FY2024 DAF assets: published panel total against corrected total"
      OutlineIds = [ "DAF-02.05.03.01"; "DAF-03.02.01.02" ]
      Refs = [ "R-MIS-132-F01"; "R-MIS-132-F04" ]
      Inputs = [ pPanel; pTail; pCorrected ]
      Method =
        "Published = sum of eoy_daf_assets over FY2024 panel rows. Corrected = sum of daf_assets_fy2024 over the corrected sponsor panel, checked against the corrected-totals table. Asset growth uses corrected totals."
      Checks =
        [ chk "published" 327.87 (bn pubAssetsTotal) 2 "bn"
          chk "corrected (sponsor rows)" 323.27 (bn corrAssetsTotal) 2 "bn"
          chk "corrected (totals table)" 323.27 (bn assets24) 2 "bn"
          chk "difference" -1.40 (pc (assets24 / pubAssetsTotal - 1.0)) 2 "%"
          chk "FY2023-24 growth, corrected" 26.1 (pc (assets24 / assets23 - 1.0)) 1 "%"
          chk "FY2023-24 growth, published" 27.9
              (pc (pubAssetsTotal / (panelYear "2023" |> List.sumBy (numOr0 "eoy_daf_assets")) - 1.0)) 1 "%" ]
      Missing = []
      Note = "The correction rules (filed values replacing imputed ones, terminated sponsors removed) are applied upstream of the corrected files; this entry re-adds the corrected rows and does not re-apply the rules." }

let calcConcentrationPublished =
    { Quantity = "Sponsor asset concentration on the published FY2024 panel"
      OutlineIds = [ "DAF-01.01.01.09"; "DAF-03.02.01.02"; "DAF-03.02.02.02"; "DAF-03.02.01.01" ]
      Refs = [ "R-MIS-156-F04"; "R-MIS-178-F03" ]
      Inputs = [ pPanel ]
      Method =
        "From the 1,512 FY2024 panel rows: share of summed eoy_daf_assets held by the largest 1, 3, 5, 10 and 50 sponsors; Herfindahl index as the sum of squared percentage shares."
      Checks =
        [ chk "sponsors" 1512.0 (float panel24.Length) 0 ""
          chk "largest sponsor" 20.2 (pc (topSum 1 pubAssets / pubAssetsTotal)) 1 "%"
          chk "top 3" 45.5 (pc (topSum 3 pubAssets / pubAssetsTotal)) 1 "%"
          chk "top 5" 55.8 (pc (topSum 5 pubAssets / pubAssetsTotal)) 1 "%"
          chk "top 10" 67.9 (pc (topSum 10 pubAssets / pubAssetsTotal)) 1 "%"
          chk "HHI" 830.0 (hhi pubAssetsTotal pubAssets) 0 "" ]
      Missing = []
      Note =
        sprintf "Top 50 on this published panel is %s; the outline's 83%% to 86%% range is tested in the corrected-panel entry." (pct1 (topSum 50 pubAssets / pubAssetsTotal)) }

let calcConcentrationCorrected =
    let top50 (c: string) =
        let xs = tailFile |> List.map (numOr0 c)
        topSum 50 xs / List.sum xs
    let top1 (c: string) =
        let xs = tailFile |> List.map (numOr0 c)
        topSum 1 xs / List.sum xs
    let years = [ "daf_assets_fy2021"; "daf_assets_fy2022"; "daf_assets_fy2023"; "daf_assets_fy2024" ]
    { Quantity = "Sponsor asset concentration on the corrected panel, FY2021 to FY2024"
      OutlineIds = [ "DAF-03.02.01.02"; "DAF-03.02.01.01"; "DAF-01.01.01.09" ]
      Refs = [ "R-MIS-111-F02"; "R-MIS-111-F03"; "R-MIS-112-F01" ]
      Inputs = [ pTail; pConc ]
      Method =
        "From the corrected sponsor panel: top-3 and top-50 shares of FY2024 corrected assets; the top-50 share and largest-sponsor share in each of FY2021 to FY2024 (minimum and maximum); Herfindahl index on the corrected FY2024 rows."
      Checks =
        [ chk "top 3, FY2024" 46.2 (pc (topSum 3 corrAssets / corrAssetsTotal)) 1 "%"
          chk "top 50, FY2024" 85.5 (pc (topSum 50 corrAssets / corrAssetsTotal)) 1 "%"
          chk "top 50, lowest year" 83.1 (pc (years |> List.map top50 |> List.min)) 1 "%"
          chk "top 50, highest year" 85.5 (pc (years |> List.map top50 |> List.max)) 1 "%"
          chk "largest sponsor, lowest year" 20.5 (pc (years |> List.map top1 |> List.min)) 1 "%"
          chk "largest sponsor, highest year" 21.7 (pc (years |> List.map top1 |> List.max)) 1 "%" ]
      Missing = []
      Note =
        sprintf "The Herfindahl index on the corrected FY2024 panel is %s, against 830 on the published panel; the outline quotes only the published-panel value." (f0 (hhi corrAssetsTotal corrAssets)) }

let calcAffiliated =
    let byName (frag: string) =
        panel24 |> List.filter (fun r -> (col "name" r).ToUpperInvariant().Contains frag) |> List.sumBy (numOr0 "eoy_daf_assets")
    let fid = byName "FIDELITY INVESTMENTS CHARITABLE"
    let schwab = byName "DONOR ADVISED CHARITABLE GIVING"
    let vang = byName "VANGUARD CHARITABLE"
    let npt = byName "NATIONAL PHILANTHROPIC TRUST"
    { Quantity = "Share of FY2024 assets at the three commercially affiliated sponsors among the top four, and at the fourth"
      OutlineIds = [ "DAF-03.02.01.02"; "DAF-03.05.02.02" ]
      Refs = [ "R-MIS-241-F02"; "R-MIS-331-F04"; "R-MIS-157-F02" ]
      Inputs = [ pPanel ]
      Method = "Sum of FY2024 eoy_daf_assets of the three named affiliated sponsors over the published-panel total; the independent national sponsor's share on the same base."
      Checks =
        [ chk "three affiliated sponsors" 39.4 (pc ((fid + schwab + vang) / pubAssetsTotal)) 1 "%"
          chk "independent national among the top four" 12.8 (pc (npt / pubAssetsTotal)) 1 "%" ]
      Missing = []
      Note = "" }

let calcTypeShares =
    let share (t: string) (s: string) =
        (panel24 |> List.filter (fun r -> col "type" r = t && col "subtype" r = s) |> List.sumBy (numOr0 "eoy_daf_assets")) / pubAssetsTotal
    let imputed =
        (panel24 |> List.filter (fun r -> col "source_eoy_daf_assets" r = "Imputed") |> List.sumBy (numOr0 "eoy_daf_assets")) / pubAssetsTotal
    let notFiled =
        (panel24 |> List.filter (fun r -> col "source_eoy_daf_assets" r <> "IRS 990") |> List.sumBy (numOr0 "eoy_daf_assets")) / pubAssetsTotal
    { Quantity = "FY2024 asset shares by sponsor type on the compiler's classification, and share of panel assets imputed"
      OutlineIds = [ "DAF-02.02.01.02"; "DAF-03.02.01.01" ]
      Refs = [ "R-MIS-178-F04"; "R-MIS-178-F01" ]
      Inputs = [ pPanel ]
      Method =
        "Sum of FY2024 eoy_daf_assets by type and subtype over the published-panel total. Imputed share = assets of rows whose source_eoy_daf_assets is 'Imputed' over the same total."
      Checks =
        [ chk "national, standard" 71.1 (pc (share "National" "Standard")) 1 "%"
          chk "community foundation" 20.2 (pc (share "Community Foundation" "Community")) 1 "%"
          chk "assets in rows marked Imputed" 30.0 (pc imputed) 0 "%" ]
      Missing = []
      Note =
        sprintf "Rows not sourced to a filed return (Imputed, 'NPT historical data' and 'paper submission') hold %s of FY2024 panel assets; rows marked 'Imputed' alone hold %s. The outline's 'about 30%% imputed' should say which definition it uses." (pct1 notFiled) (pct1 imputed) }

let calcAccounts =
    let v0 y = accountTotal y "V0" "daf_accounts_eoy"
    let a1 y = accountTotal y "A1" "daf_accounts_eoy"
    let a2 y = accountTotal y "A2" "daf_accounts_eoy"
    let accts = corr24 |> List.map (numOr0 "daf_accounts_fy2024")
    { Quantity = "FY2024 account counts on each basis, and account growth FY2021 to FY2024"
      OutlineIds = [ "DAF-01.01.01.01"; "DAF-02.05.02.02"; "DAF-03.01.01.02"; "DAF-10.02.01.01" ]
      Refs = [ "R-MIS-209-F02"; "R-MIS-206-F02"; "R-MIS-090-F02"; "R-MIS-132-F01" ]
      Inputs = [ pPanel; pTail; pAccounts; pCorrected ]
      Method =
        "Published = sum of number_of_daf_accounts over FY2024 panel rows. Corrected = sum over the corrected sponsor panel. Ongoing-advisory (A1) and two-sponsor exclusion (A2) totals read from the restatement table. Growth = compound annual rate from FY2021 to FY2024 on each basis. Processor share = three largest account holders over the corrected total."
      Checks =
        [ chk "published" 3.59 (pubAccounts / 1e6) 2 "m"
          chk "corrected (sponsor rows)" 3.31 (List.sum accts / 1e6) 2 "m"
          chk "ongoing-advisory basis" 2.59 (a1 "2024" / 1e6) 2 "m"
          chk "excluding two workplace-giving sponsors" 0.79 (a2 "2024" / 1e6) 2 "m"
          chk "correction to published, accounts" -280584.0 (List.sum accts - pubAccounts) 0 ""
          chk "growth, all corrected accounts" 20.6 (pc (cagr (v0 "2021") (v0 "2024") 3.0)) 1 "% a year"
          chk "growth, ongoing-advisory" 32.1 (pc (cagr (a1 "2021") (a1 "2024") 3.0)) 1 "% a year"
          chk "growth, excluding two sponsors" 9.7 (pc (cagr (a2 "2021") (a2 "2024") 3.0)) 1 "% a year"
          chk "three largest account holders, share" 76.2 (pc (topSum 3 accts / List.sum accts)) 1 "%"
          chk "accounts without those three" 787283.0 (List.sum accts - topSum 3 accts) 0 "" ]
      Missing = []
      Note =
        "Two different 'under 1 million' counts are in use: 787,283 (corrected total less the three largest account holders) and 787,978 (variant A2, the ongoing-advisory basis less two named workplace-giving sponsors). Both round to 0.79m. The A1 and A2 adjustments are read from the restatement table, not re-derived from returns." }

let calcMeanBalance =
    let bal v = accountTotal "2024" v "daf_assets_eoy" / accountTotal "2024" v "daf_accounts_eoy"
    { Quantity = "FY2024 mean year-end balance per account on each account basis"
      OutlineIds = [ "DAF-03.01.01.01"; "DAF-07.05.01.03" ]
      Refs = [ "R-MIS-209-F02"; "R-MIS-132-F04" ]
      Inputs = [ pAccounts; pPanel ]
      Method = "Year-end DAF assets divided by year-end accounts on the same basis; published = panel sums."
      Checks =
        [ chk "all corrected accounts" 97680.0 (bal "V0") 0 ""
          chk "ongoing-advisory basis" 124808.0 (bal "A1") 0 ""
          chk "excluding two workplace-giving sponsors" 410174.0 (bal "A2") 0 ""
          chk "published" 91327.0 (pubAssetsTotal / pubAccounts) 0 "" ]
      Missing = []
      Note = "These are year-end balances over year-end accounts, not average balances over the year." }

let calcLongTail =
    let inBand (c: string) = corr24 |> List.filter (isOne c)
    let assetsOf rs = rs |> List.sumBy (numOr0 "daf_assets_fy2024")
    let lt50, lt10, lt1 = inBand "in_lt50m", inBand "in_lt10m", inBand "in_lt1m"
    let n = float corr24.Length
    { Quantity = "Long tail of sponsors under $50m of DAF assets, FY2024 corrected panel"
      OutlineIds = [ "DAF-01.01.01.09"; "DAF-03.04.01.01" ]
      Refs = [ "R-MIS-112-F01" ]
      Inputs = [ pTail ]
      Method =
        "Count sponsors present in FY2024 on the corrected panel; count those flagged under $50m, $10m and $1m and sum their FY2024 DAF assets over the corrected total."
      Checks =
        [ chk "sponsors in FY2024" 1514.0 n 0 ""
          chk "under $50m, count" 1240.0 (float lt50.Length) 0 ""
          chk "under $50m, share of sponsors" 81.9 (pc (float lt50.Length / n)) 1 "%"
          chk "under $50m, assets" 9.18 (bn (assetsOf lt50)) 2 "bn"
          chk "under $50m, share of assets" 2.84 (pc (assetsOf lt50 / corrAssetsTotal)) 2 "%"
          chk "under $10m, count" 947.0 (float lt10.Length) 0 ""
          chk "under $10m, share of assets" 0.69 (pc (assetsOf lt10 / corrAssetsTotal)) 2 "%"
          chk "under $1m, count" 423.0 (float lt1.Length) 0 ""
          chk "under $1m, share of assets" 0.04 (pc (assetsOf lt1 / corrAssetsTotal)) 2 "%"
          chk "top 50 as share of sponsors" 3.3 (pc (50.0 / n)) 1 "%" ]
      Missing = []
      Note =
        "The count of 1,240 includes 35 sponsors with zero FY2024 DAF assets. The corrected panel has 1,514 FY2024 sponsors against 1,512 rows in the published panel; the two counts are used side by side in the outline." }

let calcThresholds =
    let n (t: float) = corr24 |> List.filter (fun r -> numOr0 "daf_accounts_fy2024" r >= t) |> List.length |> float
    let s (t: float) = corr24 |> List.filter (fun r -> numOr0 "accounts_fy2024_screened" r >= t) |> List.length |> float
    { Quantity = "Sponsors at or above 2,646 and 5,291 DAF accounts, FY2024 corrected panel"
      OutlineIds = [ "DAF-03.04.01.02" ]
      Refs = [ "R-CAC-018-F01" ]
      Inputs = [ pTail ]
      Method = "Count corrected-panel sponsors whose FY2024 account count is at least each threshold."
      Checks = [ chk "2,646 or more" 33.0 (n 2646.0) 0 ""; chk "5,291 or more" 25.0 (n 5291.0) 0 "" ]
      Missing = []
      Note =
        sprintf "On the screened account column of the same file (micro-account processors screened out) the counts are %s and %s; the outline should say the counts include processors." (f0 (s 2646.0)) (f0 (s 5291.0)) }

let calcSmallAccounts =
    let withAccts = panel24 |> List.filter (fun r -> numOr0 "number_of_daf_accounts" r > 0.0)
    let small = withAccts |> List.filter (fun r -> numOr0 "eoy_daf_assets" r / numOr0 "number_of_daf_accounts" r < 10000.0)
    // The source's own basis: the first study's sponsor table, active sponsors with a screened account count.
    let study =
        rows "data/commercial-opportunity/servicing-economics/sponsor-economics.csv"
        |> List.filter (fun r -> col "status" r = "active" && numOr0 "accounts" r > 0.0)
    let studySmall = study |> List.filter (fun r -> numOr0 "daf_assets_eoy" r / numOr0 "accounts" r < 10000.0)
    let sumOf c rs = rs |> List.sumBy (numOr0 c)
    { Quantity = "Sponsors averaging under $10,000 per account: share of accounts and of assets"
      OutlineIds = [ "DAF-07.05.01.02" ]
      Refs = [ "R-COM-048-F02" ]
      Inputs = [ "data/commercial-opportunity/servicing-economics/sponsor-economics.csv"; pPanel ]
      Method =
        "First study's sponsor table: active sponsors with a screened account count; those whose year-end DAF assets per screened account are under $10,000; their screened accounts and assets over the table totals."
      Checks =
        [ chk "sponsors under $10,000" 62.0 (float studySmall.Length) 0 ""
          chk "their accounts" 1169438.0 (sumOf "accounts" studySmall) 0 ""
          chk "share of accounts" 61.0 (pc (sumOf "accounts" studySmall / sumOf "accounts" study)) 0 "%"
          chk "share of assets" 0.1 (pc (sumOf "daf_assets_eoy" studySmall / sumOf "daf_assets_eoy" study)) 1 "%" ]
      Missing = []
      Note =
        sprintf "The 61%% is a share of screened accounts, after the first study blanked account counts it judged implausible. On the published FY2024 panel without that screen, %d sponsors under $10,000 per account hold %s of accounts and %s of assets. The outline title ('most accounts and almost no assets') holds on both; the 61%% in the governing note holds only on the screened basis." small.Length (pct1 (sumOf "number_of_daf_accounts" small / pubAccounts)) (pct2 (sumOf "eoy_daf_assets" small / pubAssetsTotal)) }

// --- vendors -----------------------------------------------------------------------------------
let contractors = rows pContractors
let contractorsAll = contractors @ rows pContractors25
let isVendor (r: Map<string, string>) = (col "vendor_group" r).StartsWith "Ren (incl"
let vendorLines = contractors |> List.filter isVendor

let calcVendorNamed =
    let latest (rs: Map<string, string> list) =
        rs |> List.groupBy (fun r -> ein (col "ein" r)) |> List.map (fun (k, g) -> k, g |> List.map (col "tax_period_end") |> List.max) |> Map.ofList
    let namedIn (rs: Map<string, string> list) =
        let l = latest rs
        rs |> List.filter (fun r -> isVendor r && col "tax_period_end" r = l.[ein (col "ein" r)]) |> List.map (fun r -> ein (col "ein" r)) |> List.distinct
    let assetsOf eins = eins |> List.sumBy (fun k -> Map.tryFind k assetsByEin24 |> Option.defaultValue 0.0)
    let before, after = namedIn contractors, namedIn contractorsAll
    { Quantity = "Share of FY2024 DAF assets at sponsors naming the largest vendor as a highest-paid contractor in their latest return"
      OutlineIds = [ "DAF-01.01.01.04"; "DAF-03.05.02.01" ]
      Refs = [ "R-MIS-245-F04" ]
      Inputs = [ pContractors; pContractors25; pPanel ]
      Method =
        "For each sponsor take the latest tax period with any Part VII-B contractor line (full harvest plus FY2025 refresh); keep sponsors with a line naming a Ren entity in that period; sum their FY2024 panel assets over the published total."
      Checks =
        [ chk "sponsors" 19.0 (float after.Length) 0 ""
          chk "their FY2024 assets" 31.56 (bn (assetsOf after)) 2 "bn"
          chk "share of published total" 9.6 (pc (assetsOf after / pubAssetsTotal)) 1 "%"
          chk "share of corrected total" 9.5 (pc (assetsOf after / corrAssetsTotal * (30.58 / 31.56))) 1 "%" ]
      Missing = []
      Note =
        sprintf "Before the FY2025 refresh the same rule gives %d sponsors and %s. The corrected-total share is scaled from the source's stated corrected assets of these sponsors ($30.58bn); the corrected sponsor-level values were not re-summed." before.Length (pct1 (assetsOf before / pubAssetsTotal)) }

let calcVendorLinked =
    let edges =
        rows pGraph
        |> List.filter (fun r ->
            ((col "target_entity" r).Contains "Ren (incl" || (col "source_entity" r).Contains "Ren (incl")
            && col "status" r = "confirmed"
            && List.contains (col "relationship_type" r) [ "technology_provider"; "administers"; "payment_processor" ])
    let eins =
        edges
        |> List.collect (fun r -> [ col "source_ein" r; col "target_ein" r ])
        |> List.filter (fun s -> s <> "")
        |> List.map ein
        |> List.distinct
        |> List.filter (fun k -> Map.containsKey k assetsByEin24)
    let total = eins |> List.sumBy (fun k -> assetsByEin24.[k])
    let npt = panel24 |> List.filter (fun r -> (col "name" r).ToUpperInvariant().Contains "NATIONAL PHILANTHROPIC TRUST") |> List.sumBy (numOr0 "eoy_daf_assets")
    { Quantity = "Share of FY2024 DAF assets at sponsors with any documented link to the largest vendor, with and without the hosting-only sponsor"
      OutlineIds = [ "DAF-01.01.01.04"; "DAF-03.05.02.01"; "DAF-03.05.02.02" ]
      Refs = [ "R-MIS-245-F04"; "R-MIS-229-F01" ]
      Inputs = [ pGraph; pPanel ]
      Method =
        "From the consolidated relationship graph keep edges to the vendor with status 'confirmed' and type technology_provider, administers or payment_processor; take the distinct sponsor EINs present in the FY2024 panel; sum their assets over the published total. Remove the one sponsor whose link rests on hosting evidence to obtain the documented-link share."
      Checks =
        [ chk "sponsors with a confirmed edge" 54.0 (float eins.Length) 0 ""
          chk "their FY2024 assets" 105.62 (bn total) 2 "bn"
          chk "share, any confirmed edge" 32.2 (pc (total / pubAssetsTotal)) 1 "%"
          chk "share without the hosting-only sponsor" 19.4 (pc ((total - npt) / pubAssetsTotal)) 1 "%"
          chk "hosting-only sponsor" 12.8 (pc (npt / pubAssetsTotal)) 1 "%" ]
      Missing = []
      Note =
        "The graph marks the hosting-only edge 'confirmed'; the 19.4% figure depends on treating that one edge as weaker than the others, which is a judgement recorded in the research, not something the edge file encodes. The edges themselves are hand-collected observations and were not re-read at source." }

let calcVendorRevenue =
    let year y = vendorLines |> List.filter (fun r -> col "tax_year" r = y)
    let total y = year y |> List.sumBy (numOr0 "compensation")
    let y24 = year "2024"
    let from (frag: string) = y24 |> List.filter (fun r -> (col "sponsor_name" r).ToUpperInvariant().Contains frag) |> List.sumBy (numOr0 "compensation")
    let rcf = from "RENAISSANCE CHARITABLE"
    let msgift = from "MORGAN STANLEY GLOBAL IMPACT"
    let uscgt = from "US CHARITABLE GIFT TRUST"
    { Quantity = "Largest vendor's revenue named in sponsors' returns, by tax year, and its concentration in three relationships"
      OutlineIds = [ "DAF-03.06.03.02"; "DAF-07.04.01.03"; "DAF-07.02.02.02" ]
      Refs = [ "R-MIS-212-F01"; "R-MIS-212-F02"; "R-MIS-332-F02" ]
      Inputs = [ pContractors ]
      Method =
        "Sum Form 990 Part VII-B compensation on lines whose vendor group is the Ren family, by tax year, and count distinct paying sponsors. Concentration = the related sponsor plus the two wealth-firm programmes over the TY2024 total."
      Checks =
        [ chk "TY2024 total" 44.98 (mn (total "2024")) 2 "m"
          chk "TY2024 paying sponsors" 18.0 (y24 |> List.map (col "ein") |> List.distinct |> List.length |> float) 0 ""
          chk "TY2022 total" 34.00 (mn (total "2022")) 2 "m"
          chk "TY2023 total" 35.82 (mn (total "2023")) 2 "m"
          chk "related sponsor, TY2024" 19.23 (mn rcf) 2 "m"
          chk "wealth-firm programme, TY2024" 14.93 (mn msgift) 2 "m"
          chk "second programme of the same firm, TY2024" 4.43 (mn uscgt) 2 "m"
          chk "three relationships, share" 85.8 (pc ((rcf + msgift + uscgt) / total "2024")) 1 "%" ]
      Missing = [ "The $4.2m paid to the wealth firm as investment adviser (DAF-07.02.02.02) is a contractor line of the same return; it is in the harvest but is not summed here because the line's service label was not re-read." ]
      Note =
        "This is a floor on named receipts: only the five highest-paid contractors over $100,000 are reportable. The harvest file is the research programme's own extraction from e-filed returns; the returns were not re-parsed." }

let calcNoContractor =
    let withLine = contractors |> List.map (fun r -> ein (col "ein" r)) |> Set.ofList
    let none = panel24 |> List.filter (fun r -> not (Set.contains (ein (col "ein" r)) withLine))
    let a = none |> List.sumBy (numOr0 "eoy_daf_assets")
    { Quantity = "Panel sponsors listing no Part VII-B contractor in any year"
      OutlineIds = [ "DAF-10.06.02.04" ]
      Refs = [ "R-MIS-132-F08" ]
      Inputs = [ pContractors; pPanel ]
      Method = "FY2024 panel sponsors whose EIN has no line in the full contractor harvest; their FY2024 assets over the published total."
      Checks =
        [ chk "sponsors with no line" 985.0 (float none.Length) 0 ""
          chk "of panel sponsors" 1512.0 (float panel24.Length) 0 ""
          chk "their assets" 25.3 (bn a) 1 "bn"
          chk "share of assets" 7.7 (pc (a / pubAssetsTotal)) 1 "%" ]
      Missing = []
      Note = "" }

// --- exits -------------------------------------------------------------------------------------
let calcExitRates =
    let m = rows pMortality
    let verified (group: string) =
        m |> List.find (fun r -> col "dimension" r = "verified" && (col "group" r).StartsWith group && col "measure" r = "annual_exit_rate_count")
    let years = [ "2020"; "2021"; "2022"; "2023" ]
    let atRisk =
        m
        |> List.filter (fun r ->
            col "dimension" r = "verified_by_year" && col "measure" r = "exit_rate_count" && (col "group" r).StartsWith "central"
            && List.contains (col "fiscal_year" r) years)
        |> List.sumBy (numOr0 "denominator")
    let atRiskPanel =
        m
        |> List.filter (fun r -> col "dimension" r = "all" && col "measure" r = "at_risk_n" && List.contains (col "fiscal_year" r) years)
        |> List.sumBy (numOr0 "value")
    let n g = verified g |> numOr0 "numerator"
    let reasons = rows pTierB |> List.countBy (col "exit_reason") |> Map.ofList
    let count ks = ks |> List.sumBy (fun k -> Map.tryFind k reasons |> Option.defaultValue 0) |> float
    let notExits = count [ "reporting_gap_still_reports_dafs"; "reporting_gap_resumed"; "daf_labelled_grants_continue_line6_no"; "reclassified_not_daf" ]
    let documented = count [ "transferred_out_documented"; "granted_out_to_zero"; "zero_balance_before_exit"; "balance_zeroed_disposition_unstated" ]
    { Quantity = "Annual sponsor exit rate by count: lower, central and upper bounds, and the corrected central figure"
      OutlineIds = [ "DAF-03.07.02.01" ]
      Refs = [ "R-MIS-244-F01"; "R-MIS-199-F03"; "R-MIS-090-F03" ]
      Inputs = [ pMortality; pTierB ]
      Method =
        "Sponsor-years at risk = sum of the verified series' yearly denominators for exit years FY2020 to FY2023. Lower, central and upper = verified exits in tier A, A+B and A+B+C over that denominator. Corrected central = central exits less the tier-B cases the reason file classes as not exits. Documented-only = tier A plus tier-B cases with a documented disposition."
      Checks =
        [ chk "sponsor-years at risk" 5746.0 atRisk 0 ""
          chk "lower bound" 0.19 (pc (n "lower" / atRisk)) 2 "%"
          chk "central, before re-test" 1.20 (pc (n "central" / atRisk)) 2 "%"
          chk "upper bound" 1.48 (pc (n "upper" / atRisk)) 2 "%"
          chk "tier-B cases classed as not exits" 18.0 notExits 0 ""
          chk "tier-B cases with a documented disposition" 14.0 documented 0 ""
          chk "central after removing non-exits" 0.89 (pc ((n "central" - notExits) / atRisk)) 2 "%"
          chk "documented only" 0.44 (pc ((n "lower" + documented) / atRisk)) 2 "%" ]
      Missing =
        [ "The governing finding for the outline item (R-MIS-199-F03) gives 0.91% central and 0.99% upper after re-testing 100 candidates. Those need 52 and 57 exits over 5,746; the reason file supports 51 (0.89%). The one-case difference could not be traced to a row in the repository data." ]
      Note =
        sprintf "Two corrected central figures are in the research: 0.89%% and 0.91%%. Both round to the outline's 'about 0.9%%'. The outline's range 'about 0.2%% to about 1.5%%' matches the lower and upper bounds before re-test. The summary file carries two at-risk series: the verified series sums to %s sponsor-years and the unverified panel series to %s; the rates use the first." (n0 atRisk) (n0 atRiskPanel) }

// --- sponsor cost ------------------------------------------------------------------------------
let cost24 = rows pCost |> List.filter (fun r -> col "fiscal_year" r = "2024")

let calcOperatingCost =
    let ex = cost24 |> List.filter (fun r -> col "category" r <> "SingleIssue-UnivHealth")
    let pool (shareCol: string) =
        let usable = ex |> List.choose (fun r ->
            match num "operating_cost_ex_invest_mgmt" r, num shareCol r, num "daf_assets_eoy" r with
            | Some c, Some s, Some a -> Some(c * s, a)
            | _ -> None)
        usable |> List.sumBy fst, usable |> List.sumBy snd, usable.Length
    let a, da, na = pool "daf_share_of_total_assets"
    let g, dg, ng = pool "daf_share_of_grants"
    { Quantity = "FY2024 sponsor operating cost allocated to DAFs, by asset share and by grant share, excluding university and hospital sponsors"
      OutlineIds = [ "DAF-07.03.01.04" ]
      Refs = [ "R-MIS-243-F01" ]
      Inputs = [ pCost; pCostSummary ]
      Method =
        "For each FY2024 return outside the university and hospital category: operating cost excluding investment-management fees times the sponsor's DAF share of total assets (rule A) or of grants (rule G), using the share columns as filed in the dataset, uncapped. Sum, and divide by the DAF assets of the sponsors that have a value under that rule."
      Checks =
        [ chk "asset rule, pool" 2136.0 (mn a) 0 "m"
          chk "asset rule, bps of DAF assets" 67.0 (bps (a / da)) 0 " bps"
          chk "grant rule, pool" 2826.0 (mn g) 0 "m"
          chk "grant rule, bps of DAF assets" 89.0 (bps (g / dg)) 0 " bps" ]
      Missing = []
      Note =
        sprintf "Recomputed over %d (asset rule) and %d (grant rule) sponsor rows; the source summary reports 1,365 and 1,224. Differences of about $1m in a $2bn pool come from row eligibility (which returns count as usable and whether a share above 1 is capped), which the dataset does not document row by row. The basis-point figures agree at the reported precision." na ng }

let calcCostPerGrant =
    let anchors =
        rows pCostSummary
        |> List.filter (fun r -> col "metric" r = "opex_per_grant_selfreported_count")
        |> List.map (fun r -> col "note" r, numOr0 "numerator_sum" r / numOr0 "denominator_sum" r, numOr0 "aggregate_ratio" r)
    let find (frag: string) = anchors |> List.find (fun (n, _, _) -> n.Contains frag) |> fun (_, v, _) -> v
    { Quantity = "Operating cost per grant at the largest national sponsors (self-reported grant counts)"
      OutlineIds = [ "DAF-07.03.01.04" ]
      Refs = [ "R-MIS-243-F01" ]
      Inputs = [ pCostSummary; R + "sponsor-cost-structure-and-sensitivities.md" ]
      Method = "Operating cost excluding grants and investment-management fees (numerator) divided by the sponsor's self-reported grant count (denominator), as tabulated in the cost-structure summary."
      Checks =
        [ chk "lowest of the three largest (workplace-brokerage affiliated national)" 55.0 (find "DAFgiving360") 0 ""
          chk "largest sponsor" 68.0 (find "Fidelity Charitable") 0 ""
          chk "highest of the three" 135.0 (find "Vanguard Charitable") 0 ""
          chk "independent national" 419.0 (find "National Philanthropic Trust") 0 "" ]
      Missing = [ "Grant counts are rounded or lower-bound self-reports from sponsor web pages, matched to returns 0 to 18 months apart; the counts are not in any filing and cannot be recomputed." ]
      Note = "The division reproduces; the inputs are weak, as the outline already says. The $55 to $135 range holds only for three sponsors; a fourth is at $419." }

let calcStaffCost =
    let band = corr24 |> List.map (fun r -> ein (col "ein" r), col "size_band_fy2024" r) |> Map.ofList
    // "TY2024, one return per sponsor": the return whose tax year begins in 2024, i.e. a period ending
    // between December 2024 and November 2025; the latest such row per sponsor.
    let ty2024 =
        rows pCost
        |> List.filter (fun r -> let p = col "tax_period" r in String.CompareOrdinal(p, "202412") >= 0 && String.CompareOrdinal(p, "202511") <= 0)
        |> List.groupBy (fun r -> ein (col "ein" r))
        |> List.map (fun (_, g) -> g |> List.maxBy (col "tax_period"))
    let isTop50Cf r = col "category" r = "Community" && Map.tryFind (ein (col "ein" r)) band = Some "top50"
    let top50Cf = ty2024 |> List.filter isTop50Cf
    let top50CfFy24 = cost24 |> List.filter isTop50Cf
    let allCfFy24 = cost24 |> List.filter (fun r -> col "category" r = "Community" && numOr0 "daf_assets_eoy" r > 0.0)
    let staff rs = rs |> List.sumBy (numOr0 "staff_cost_l5_10")
    let pooled rs (den: string) = bps (staff rs / (rs |> List.sumBy (numOr0 den)))
    let national (frag: string) =
        ty2024
        |> List.filter (fun r -> (col "sponsor_name" r).ToUpperInvariant().Contains frag)
        |> List.map (fun r -> bps (numOr0 "staff_cost_l5_10" r / numOr0 "daf_assets_eoy" r))
        |> List.tryHead
        |> Option.defaultValue nan
    { Quantity = "Staff cost (Part IX lines 5 to 10) as basis points of DAF assets: top-50 community foundations against self-staffed national sponsors"
      OutlineIds = [ "DAF-07.03.01.01" ]
      Refs = [ "R-MIS-125-F03"; "R-MIS-268-F08" ]
      Inputs = [ pCost; pTail ]
      Method =
        "Cost-structure file, one return per sponsor for tax year 2024 (period ending December 2024 to November 2025; latest row per sponsor). Community foundations = those in the top 50 by FY2024 DAF assets: summed staff cost over summed DAF assets, and over summed total assets. Nationals = each sponsor's staff cost over its own year-end DAF assets on the same return."
      Checks =
        [ chk "top-50 community foundations, count" 21.0 (float top50Cf.Length) 0 ""
          chk "community foundations, pooled, of DAF assets" 78.7 (pooled top50Cf "daf_assets_eoy") 1 " bps"
          chk "community foundations, pooled, of total assets" 52.2 (pooled top50Cf "total_assets_eoy") 1 " bps"
          chk "self-staffed national, lowest" 5.6 (national "VANGUARD CHARITABLE") 1 " bps"
          chk "self-staffed national, second" 6.9 (national "NATIONAL PHILANTHROPIC TRUST") 1 " bps"
          chk "self-staffed national, third" 8.6 (national "DONOR ADVISED CHARITABLE GIVING") 1 " bps"
          chk "fourth national" 15.0 (national "AMERICAN ENDOWMENT FOUNDATION") 1 " bps" ]
      Missing = []
      Note =
        sprintf "The source used a separate compensation extraction (one TY2024 return per sponsor); this entry applies the same tax-year rule to the cost-structure file. The cost-structure file has a TY2024 row for 20 of the 21 foundations and none for one of the self-staffed nationals, which is why the pooled figure differs and one national cannot be recomputed; the three nationals that can be recomputed agree. On the file's FY2024 rows instead, the top-50 community-foundation figure is %s bps (%d foundations), so the result is sensitive to which return is taken. Across all %d community foundations in the FY2024 rows the pooled figure is %s bps, more than twice the top-50 figure: the outline should say that 78.7 covers only the 21 largest." (f1 (pooled top50CfFy24 "daf_assets_eoy")) top50CfFy24.Length allCfFy24.Length (f0 (pooled allCfFy24 "daf_assets_eoy")) }

let calcTailCost =
    let tailCf = rows pTailCost |> List.filter (fun r -> col "group" r = "tail_cf" && isOne "usable" r)
    let vals c = tailCf |> List.choose (num c)
    let a, g, am = vals "daf_cost_bps_daf_assets_alloc_A", vals "daf_cost_bps_daf_assets_alloc_G", vals "daf_cost_bps_daf_assets_alloc_AM"
    { Quantity = "Whole-organisation cost allocated to tail community-foundation DAF assets under each allocation rule (medians, bps)"
      OutlineIds = [ "DAF-03.04.02.02" ]
      Refs = [ "R-MIS-070-F02"; "R-MIS-276-F08" ]
      Inputs = [ pTailCost ]
      Method =
        "Usable tail community foundations in the long-tail cost file: median and quartiles of allocated cost over DAF assets under rule A (asset share), rule G (grant share) and rule AM (management-and-general column only)."
      Checks =
        [ chk "rule A median" 205.0 (median a) 0 " bps"
          chk "rule A n" 603.0 (float a.Length) 0 ""
          chk "rule A lower quartile" 127.0 (quartile 0.25 a) 0 " bps"
          chk "rule A upper quartile" 359.0 (quartile 0.75 a) 0 " bps"
          chk "rule G median" 285.0 (median g) 0 " bps"
          chk "rule G n" 579.0 (float g.Length) 0 ""
          chk "administration-only median" 90.0 (median am) 0 " bps" ]
      Missing =
        [ "The 61 bps lower end (administration-only with investment-management fees removed from the management column) needs line 11f by functional column, which the cost file does not carry." ]
      Note = "The allocated values per sponsor are columns of the file; the allocation was not re-derived from Part IX. These are medians across foundations, not pooled rates." }

let calcTailFee =
    let cf = rows pTailFees |> List.filter (fun r -> col "part" r = "B_tail_cf")
    let pool = cf |> List.sumBy (numOr0 "pool_central_usd")
    let assets = cf |> List.sumBy (numOr0 "daf_assets_fy2024")
    let imputed = cf |> List.filter (fun r -> (col "pool_rate_basis" r).StartsWith "band median") |> List.sumBy (numOr0 "pool_central_usd")
    { Quantity = "Realised administrative-fee pool of tail community foundations and its rate on DAF assets"
      OutlineIds = [ "DAF-03.04.02.01"; "DAF-03.04.02.02" ]
      Refs = [ "R-MIS-057-F03" ]
      Inputs = [ pTailFees ]
      Method =
        "Sum pool_central_usd and FY2024 DAF assets over the tail community foundations in the realised-fee file; rate = pool over assets. Imputed share = pool on rows whose rate is a band median rather than the foundation's own observed rate."
      Checks =
        [ chk "tail community foundations" 641.0 (float cf.Length) 0 ""
          chk "central pool" 49.4 (mn pool) 1 "m"
          chk "their DAF assets" 6.10 (bn assets) 2 "bn"
          chk "rate" 81.0 (bps (pool / assets)) 0 " bps"
          chk "share imputed from band medians" 94.0 (pc (imputed / pool)) 0 "%" ]
      Missing =
        [ "The range ($38.5m to $61.5m), the bootstrap interval and the $3.2m floor from 47 disclosers depend on low and high rate columns and a discloser flag that this file does not carry in a form that could be re-summed without choosing a definition." ]
      Note = "Each foundation's pool is a column of the file (rate times assets); the rates were not re-derived from returns." }

let calcTailPayout =
    let payouts bands = corr24 |> List.filter (fun r -> List.contains (col "size_band_fy2024" r) bands) |> List.choose (num "payout_fy2024")
    let tail = payouts [ "t0_1"; "t1_10"; "t10_50"; "zero" ]
    let top = payouts [ "top50" ]
    { Quantity = "Median FY2024 payout of sponsors under $50m against the top 50"
      OutlineIds = [ "DAF-03.04.02.03" ]
      Refs = [ "R-MIS-112-F01" ]
      Inputs = [ pTail ]
      Method = "Median of payout_fy2024 across sponsors under $50m and across the top 50, corrected panel; share of tail sponsors paying out under 5%."
      Checks =
        [ chk "tail median" 11.7 (pc (median tail)) 1 "%"
          chk "top-50 median" 19.6 (pc (median top)) 1 "%"
          chk "tail sponsors under 5%" 26.8 (pc (float (tail |> List.filter (fun v -> v < 0.05) |> List.length) / float tail.Length)) 1 "%" ]
      Missing = []
      Note = "Reported values are from the research synthesis; the outline title carries no number." }

// --- fees and prices ----------------------------------------------------------------------------
let calcFeeCensus =
    let pub = rows pFeeCensus |> List.filter (fun r -> col "status" r = "published_schedule")
    let med c = pub |> List.choose (num c) |> median
    { Quantity = "Median published administrative fee at top-100 community foundations by balance"
      OutlineIds = [ "DAF-01.01.01.05"; "DAF-07.01.01.01" ]
      Refs = [ "R-MIS-098-F01" ]
      Inputs = [ pFeeCensus ]
      Method = "Foundations whose census status is 'published_schedule' (2021 or later): median effective administrative fee in basis points at $100,000, $1m and $10m."
      Checks =
        [ chk "foundations publishing a schedule" 34.0 (float pub.Length) 0 ""
          chk "median at $100,000" 100.0 (med "admin_bps_100k") 0 " bps"
          chk "median at $1m" 100.0 (med "admin_bps_1000k") 0 " bps"
          chk "median at $10m" 67.0 (med "admin_bps_10000k") 0 " bps" ]
      Missing = []
      Note = "The effective rates per foundation are hand-computed columns of the census; the schedules were not re-read." }

let calcPriceBand =
    let obs = rows pPrices
    let find (id: string) = obs |> List.find (fun r -> col "obs_id" r = id)
    let b (id: string) = find id |> numOr0 "implied_bps_avg_assets"
    let a (id: string) = find id |> numOr0 "implied_usd_per_account_year"
    let sponsorEin (frag: string) =
        vendorLines |> List.find (fun r -> (col "sponsor_name" r).ToUpperInvariant().Contains frag) |> fun r -> ein (col "ein" r)
    let panelValue (e: string) (y: string) (c: string) =
        panel |> List.find (fun r -> ein (col "ein" r) = e && col "fiscal_year_end" r = y) |> numOr0 c
    let recompute (frag: string) (fee: float) =
        let e = sponsorEin frag
        let avgAssets = (panelValue e "2023" "eoy_daf_assets" + panelValue e "2024" "eoy_daf_assets") / 2.0
        let avgAccts = (panelValue e "2023" "number_of_daf_accounts" + panelValue e "2024" "number_of_daf_accounts") / 2.0
        bps (fee / avgAssets), bps (fee / panelValue e "2024" "eoy_daf_assets"), fee / avgAccts
    let msAvg, msEoy, msAcct = recompute "MORGAN STANLEY GLOBAL IMPACT" (find "PRC-O-001" |> numOr0 "fee_value")
    let usAvg, usEoy, usAcct = recompute "US CHARITABLE GIFT TRUST" (find "PRC-O-008" |> numOr0 "fee_value")
    let staffedAll =
        obs |> List.filter (fun r -> col "scope_category" r = "staffed_admin") |> List.choose (num "implied_usd_per_account_year") |> List.filter (fun v -> v > 0.0)
    let staffed =
        obs
        |> List.filter (fun r -> col "scope_category" r = "staffed_admin" && not ((col "comparability_to_20bps_staffed_admin" r).StartsWith "low"))
        |> List.choose (num "implied_usd_per_account_year")
        |> List.filter (fun v -> v > 0.0)
    // Filed Schedule D values quoted in the notes column of the price-observation file (returns, not the panel).
    let msFee, msA23, msA24, msN23, msN24 = 14930249.0, 7062576748.0, 9109107748.0, 18724.0, 21800.0
    let usFee, usA23, usA24, usN23, usN24 = 4430459.0, 1021698718.0, 1188558132.0, 9917.0, 10740.0
    { Quantity = "Staffed-administration price band in basis points and per account, on average and year-end denominators, and the spreads"
      OutlineIds = [ "DAF-07.04.01.01"; "DAF-07.04.01.02" ]
      Refs = [ "R-COM-047-F01" ]
      Inputs = [ pPrices; pPanel; pContractors; "research/commercial-opportunity/servicing-economics/01-pricing-and-scope.md" ]
      Method =
        "For two contracts, Part VII-B payment divided by the mean of the opening and closing Schedule D DAF value (and account count) and by the closing value, using the filed values quoted in the notes column of the price-observation file. The band is the lowest and highest of the four high-comparability full-service observations (PRC-O-001, -008, -009, -027) in the file's implied columns. Spreads are ratios of those implied values; the all-lines spread is taken over staffed-administration lines of high or medium comparability."
      Checks =
        [ chk "wealth-firm programme CY2024, bps of average assets" 18.46 (bps (msFee / ((msA23 + msA24) / 2.0))) 2 ""
          chk "same, bps of year-end assets" 16.39 (bps (msFee / msA24)) 2 ""
          chk "same, per average account" 737.0 (msFee / ((msN23 + msN24) / 2.0)) 0 ""
          chk "second programme CY2024, bps of average assets" 40.09 (bps (usFee / ((usA23 + usA24) / 2.0))) 2 ""
          chk "same, bps of year-end assets" 37.28 (bps (usFee / usA24)) 2 ""
          chk "same, per average account" 429.0 (usFee / ((usN23 + usN24) / 2.0)) 0 ""
          chk "band low, bps" 15.4 ([ "PRC-O-001"; "PRC-O-008"; "PRC-O-009"; "PRC-O-027" ] |> List.map b |> List.min) 1 ""
          chk "band high, bps" 40.1 ([ "PRC-O-001"; "PRC-O-008"; "PRC-O-009"; "PRC-O-027" ] |> List.map b |> List.max) 1 ""
          chk "band low, per account" 389.0 ([ "PRC-O-001"; "PRC-O-008"; "PRC-O-009"; "PRC-O-027" ] |> List.map a |> List.min) 0 ""
          chk "band high, per account" 815.0 ([ "PRC-O-001"; "PRC-O-008"; "PRC-O-009"; "PRC-O-027" ] |> List.map a |> List.max) 0 ""
          chk "per-account spread, CY2024 observations" 1.9 (a "PRC-O-027" / a "PRC-O-008") 1 "x"
          chk "basis-point spread, two programmes" 2.2 (b "PRC-O-008" / b "PRC-O-001") 1 "x"
          chk "per-account spread, staffed lines of high or medium comparability" 4.6 (List.max staffed / List.min staffed) 1 "x" ]
      Missing = []
      Note =
        sprintf "On the compiler's panel instead of the filed Schedule D values, the same two contracts recompute to %s bps of average assets, %s bps of year-end assets and $%s per account (wealth-firm programme) and %s, %s and $%s (second programme): the panel's FY2023 and FY2024 values for these sponsors differ from the values the source read from the returns, so individual prices move by up to 5 bps with the choice of denominator source. Over every staffed-administration line with a per-account value, including low-comparability ones, the spread is %sx. " (f1 msAvg) (f1 msEoy) (f0 msAcct) (f1 usAvg) (f1 usEoy) (f0 usAcct) (f1 (List.max staffedAll / List.min staffedAll))
        + "The four 'contracts' are three payer relationships: two are consecutive years of the same one. The 2.2x basis-point spread compares 40.1 with 18.5 and leaves out the 15.4 bps observation that sets the bottom of the 15 to 40 band and that the source itself marks 'unreliable avg'; on all four the basis-point spread is 2.6x, wider than the per-account spread, which strengthens rather than weakens the outline's caution. Year-end denominators give lower basis-point prices than average-asset denominators (16.4 against 18.5; 37.3 against 40.1) because assets grew during the year." }

// --- giving share, review screen, donor information, portals --------------------------------------
let calcGivingShare =
    // Giving USA CY2024 totals as quoted in the research document (public release); not held as a data file.
    let total, individual, bequest = 592.50e9, 392.45e9, 45.84e9
    let netted24 = grossGrants24 - net24
    { Quantity = "FY2024 DAF grants as a ratio of CY2024 US giving, netted and un-netted"
      OutlineIds = [ "DAF-03.01.03.01" ]
      Refs = [ "R-MIS-265-F04"; "R-MIS-115-F02" ]
      Inputs = [ pNetted; pCorrected; pPanel; pBenchmarks; R + "direction-nonprofit-daf-benchmarks.md" ]
      Method =
        "Netted (central) and gross FY2024 DAF grants divided by Giving USA CY2024 total giving ($592.50bn), individual giving ($392.45bn) and individual plus bequest giving ($438.29bn). The additional points from not netting are computed against individual giving on the corrected and the published gross."
      Checks =
        [ chk "netted over total giving" 9.9 (pc (netted24 / total)) 1 "%"
          chk "corrected gross over total giving" 11.2 (pc (grossGrants24 / total)) 1 "%"
          chk "netted over individual giving" 14.9 (pc (netted24 / individual)) 1 "%"
          chk "netted over individual plus bequest" 13.3 (pc (netted24 / (individual + bequest))) 1 "%"
          chk "un-netted adds, individual giving, corrected gross" 2.1 (pc ((grossGrants24 - netted24) / individual)) 1 " points"
          chk "un-netted adds, individual giving, published gross" 1.6 (pc ((pubGrants - netted24) / individual)) 1 " points" ]
      Missing = []
      Note =
        "The Giving USA denominators are taken from the research document's quotation of the public release and were not re-fetched. Fiscal-year DAF grants are set against calendar-year giving, and the giving series already counts DAF flows, so these are ratios, not shares, as the outline says." }

let calcReviewScreen =
    let all = rows pException |> List.find (fun r -> col "row_type" r = "all" && col "scope" r = "all_top50_itemising")
    { Quantity = "Non-routine review screen: share of top-50 sponsors' Schedule I recipient lines and dollars in recipient types that plausibly need review"
      OutlineIds = [ "DAF-01.01.01.10" ]
      Refs = [ "R-MIS-140-F05"; "R-MIS-167-F01" ]
      Inputs = [ pException ]
      Method = "Pooled FY2023-24 row for itemising top-50 sponsors: lines and dollars in the core union of review-need categories over all recipient lines and dollars (Schedule I plus Schedule F)."
      Checks =
        [ chk "denominator lines" 608610.0 (numOr0 "denom_lines" all) 0 ""
          chk "denominator dollars" 92.72 (bn (numOr0 "denom_usd" all)) 2 "bn"
          chk "share of lines" 7.76 (pc (numOr0 "any_core_lines" all / numOr0 "denom_lines" all)) 2 "%"
          chk "share of dollars" 11.61 (pc (numOr0 "any_core_usd" all / numOr0 "denom_usd" all)) 2 "%"
          chk "new organisations only, lines" 6.80 (pc (numOr0 "any_core_new_only_lines" all / numOr0 "denom_lines" all)) 2 "%"
          chk "new organisations only, dollars" 11.00 (pc (numOr0 "any_core_new_only_usd" all / numOr0 "denom_usd" all)) 2 "%" ]
      Missing = [ "The classification of each recipient line into a category is upstream of this file (Schedule I lines matched to IRS registers) and was not re-run." ]
      Note = "The division of the pooled counts reproduces. This is a screen of recipient types, not a measure of review performed." }

let calcDonorInfo =
    let d = rows pDonorInfo
    let total = d |> List.sumBy (numOr0 "fy2024_daf_assets_usd")
    let share f = (d |> List.filter f |> List.sumBy (numOr0 "fy2024_daf_assets_usd")) / total
    let bucket (b: string) r = col "default_bucket" r = b
    let noDefault r = bucket "donor must choose / no default stated" r && (col "default_category" r).StartsWith "donor chooses"
    let mustChoose r = bucket "donor must choose / no default stated" r && not ((col "default_category" r).StartsWith "donor chooses")
    { Quantity = "Donor-information default on grant letters at the top-20 sponsors, by share of top-20 FY2024 DAF assets"
      OutlineIds = [ "DAF-01.01.01.02"; "DAF-10.03.01.01" ]
      Refs = [ "R-MIS-278-F07"; "R-MIS-062-F01" ]
      Inputs = [ pDonorInfo ]
      Method =
        "Sum FY2024 DAF assets of the 20 sponsors by documented default: full contact; fund name or name only (withholding); a required choice; no default stated; not determinable. Undocumented = no default stated plus not determinable."
      Checks =
        [ chk "top-20 assets" 250.63 (bn total) 2 "bn"
          chk "full contact" 33.2 (pc (share (bucket "full contact"))) 1 "%"
          chk "withholding" 17.2 (pc (share (fun r -> bucket "fund name only" r || bucket "name only" r))) 1 "%"
          chk "required choice" 5.0 (pc (share mustChoose)) 1 "%"
          chk "no default stated" 20.9 (pc (share noDefault)) 1 "%"
          chk "not determinable" 23.7 (pc (share (bucket "not determinable"))) 1 "%"
          chk "undocumented" 44.6 (pc (share (fun r -> noDefault r || bucket "not determinable" r))) 1 "%" ]
      Missing = []
      Note = "The classification of each sponsor's default is a reading of its public pages recorded in the file; three of the five 'not determinable' sponsors were blocked to automated reading rather than silent." }

let calcPortals =
    let stats (path: string) =
        let v = rows path
        let total = v |> List.sumBy (numOr0 "fy2024_daf_assets_usd")
        let fam (f: string) = v |> List.filter (fun r -> col "vendor_family" r = f)
        float v.Length, float (fam "Foundant").Length, (fam "Foundant" |> List.sumBy (numOr0 "fy2024_daf_assets_usd")) / total, float (fam "Unmapped").Length
    let n1, f1', s1, u1 = stats pVendorMapV1
    let n2, f2', s2, u2 = stats pVendorMapV2
    { Quantity = "Donor portal detected at community foundations: leading vendor by count and by DAF assets"
      OutlineIds = [ "DAF-03.05.01.02" ]
      Refs = [ "R-MIS-218-F02" ]
      Inputs = [ pVendorMapV1; pVendorMapV2 ]
      Method = "Count foundations by vendor_family in the EIN-level portal map; the leading vendor's share of foundations and of mapped foundations' FY2024 DAF assets; foundations with no portal signal. Computed on the first map (which the outline quotes) and on the later second map."
      Checks =
        [ chk "foundations" 803.0 n1 0 ""
          chk "leading vendor, count" 361.0 f1' 0 ""
          chk "leading vendor, share of foundations" 45.0 (pc (f1' / n1)) 1 "%"
          chk "leading vendor, share of DAF assets" 32.7 (pc s1) 1 "%"
          chk "no portal signal, count" 315.0 u1 0 ""
          chk "no portal signal, share" 39.2 (pc (u1 / n1)) 1 "%" ]
      Missing = []
      Note =
        sprintf "The repository also holds a later map (cf-vendor-map-by-ein-v2.csv) of the same %s foundations: leading vendor %s (%s of foundations, %s of DAF assets), no portal signal %s (%s). The outline quotes the first map; if the second supersedes it the title's figures should change. The asset share on the first map recomputes to %s against the reported 32.7%%; the source's dollar figure ($21.61bn) implies a slightly different asset column or denominator." (f0 n2) (f0 f2') (pct1 (f2' / n2)) (pct1 s2) (f0 u2) (pct1 (u2 / n2)) (pct2 s1) }

let calcMinimums =
    { Quantity = "Annual minimum fees as a percentage of a $10,000 balance"
      OutlineIds = [ "DAF-10.07.01.01" ]
      Refs = [ "R-ROOT-026-F03" ]
      Inputs = [ "data/mission-2026-11-14/sponsor-fee-schedules.csv" ]
      Method = "Published annual minimums of $100 and $250 divided by a $10,000 balance."
      Checks = [ chk "$100 minimum" 1.0 (pc (100.0 / 10000.0)) 1 "%"; chk "$250 minimum" 2.5 (pc (250.0 / 10000.0)) 1 "%" ]
      Missing = []
      Note = "Arithmetic only; the two minimums are as quoted in the finding and were not re-read from the schedules." }

// --- break-even (from the exhibit data written by Reproduce.fsx) -------------------------------
let exhibit = rows pExhibit

let be (model: string) (definition: string) (fee: string) (balance: string) =
    exhibit
    |> List.tryFind (fun r ->
        (col "model" r).StartsWith model && (col "definition" r).StartsWith definition && col "fee_bps" r = fee && col "mean_balance" r = balance)
    |> Option.bind (num "break_even_assets_usd")
    |> Option.map bn

let beOr (model: string) (definition: string) (fee: string) (balance: string) = be model definition fee balance |> Option.defaultValue nan
let never (model: string) (definition: string) (fee: string) (balance: string) =
    exhibit
    |> List.exists (fun r ->
        (col "model" r).StartsWith model && (col "definition" r).StartsWith definition && col "fee_bps" r = fee
        && col "mean_balance" r = balance && col "break_even_assets_usd" r = "never")

let zbeM, cacM, capM, modB, md5 =
    "zero-based-enterprise", "constraint-led-commercial", "capital-minimisation/F5+adjustments-MSP", "servicing-economics/Model-B", "displacement-MD-5"

let breakEvenInputs =
    [ pExhibit
      "report/validation/reproduction/Reproduce.fsx"
      "research/zero-based-operational-economics/18-break-even-analysis.md"
      "research/competitive-advantage-creation/zero-based-economics/07-commercial-models.md"
      "research/commercial-opportunity/ai-native-capital-minimization/14-revised-economic-model.md" ]

let calcBreakEvenOwn =
    let cacOwn =
        exhibit
        |> List.filter (fun r -> (col "model" r).StartsWith cacM && (col "definition" r).StartsWith "own/source-engine: cash" && (col "definition" r).Contains "'mixed'" && col "fee_bps" r = "20")
        |> List.choose (num "break_even_assets_usd")
        |> List.map bn
    let capOwn (variant: string) balance = beOr ("capital-minimisation/" + variant) "own/source-engine" "20" balance
    { Quantity = "Break-even assets at 20 bps on each model's own definition, $250,000 mean balance (and $100,000 where the model takes a balance)"
      OutlineIds = [ "DAF-07.05.02.02" ]
      Refs = [ "R-COM-012-F04"; "R-COM-019-F01" ]
      Inputs = breakEvenInputs
      Method =
        "Each model's own engine is loaded unchanged and run on its own break-even definition (see Reproduce.fsx); the result is compared with the figure its documents state. Values here are read from the exhibit data file."
      Checks =
        [ chk "constraint-led model, mixed customers (no balance input)" 0.33 (cacOwn |> List.min) 2 "bn"
          chk "zero-based enterprise model, cash view, $250k" 1.85 (beOr zbeM "own/source-engine: view 1" "20" "250000") 2 "bn"
          chk "zero-based enterprise, allocated plus investment recovery, $250k" 2.47 (beOr zbeM "own/source-engine: view 2 allocated +" "20" "250000") 2 "bn"
          chk "zero-based enterprise, standalone view, $250k" 2.85 (beOr zbeM "own/source-engine: view 3" "20" "250000") 2 "bn"
          chk "zero-based enterprise, cash view, $100k" 9.82 (beOr zbeM "own/source-engine: view 1" "20" "100000") 2 "bn"
          chk "capital-minimisation, managed-platform design, $250k" 1.58 (capOwn "F5-standalone-MSP (" "250000") 2 "bn"
          chk "capital-minimisation, with adjustments, $250k" 1.85 (capOwn "F5-standalone-MSP+adjustments" "250000") 2 "bn"
          chk "capital-minimisation, full-scope platform, $250k" 2.46 (capOwn "F5-standalone-full-scope (" "250000") 2 "bn"
          chk "capital-minimisation, full scope with adjustments, $250k" 2.65 (capOwn "F5-standalone-full-scope+adjustments" "250000") 2 "bn"
          chk "first study, operating, $250k" 1.20 (beOr modB "own/source-engine: operating" "20" "250000") 2 "bn"
          chk "first study, fully loaded, $250k" 2.09 (beOr modB "own/source-engine: fully loaded" "20" "250000") 2 "bn"
          chk "displacement closed form, operating, $250k" 1.92 (beOr md5 "own/stated-inputs: closed form, operating" "20" "250000") 2 "bn"
          chk "displacement closed form, fully loaded, $250k" 2.33 (beOr md5 "own/stated-inputs: closed form, fully loaded" "20" "250000") 2 "bn" ]
      Missing = []
      Note =
        sprintf "Every figure a model's own engine produces matches its documents. The one difference is the displacement model's fully loaded figure rebuilt from its stated inputs: the source formula also amortises a per-account migration cost that the documents do not state. The outline title's three ranges do not map to three models. '$1.4bn-$1.9bn' is the capital-minimisation model's own managed-platform range: its lower end ($1.44bn) is the three-person design at 30 minutes per account, which the exhibit file carries at its 50-minute setting ($1.62bn); the zero-based enterprise cash figure ($1.85bn) and the displacement figure ($1.92bn) fall in or just above it. '$2.5bn-$2.9bn' combines the capital-minimisation full-scope designs ($2.46bn and $2.65bn) with the zero-based model's loaded views ($2.47bn and $2.85bn). The first study's figures ($1.20bn operating, $2.09bn loaded) are in neither range. At $50,000 the zero-based model never breaks even on any view (recomputed: %b)." (never zbeM "own/source-engine: view 1" "20" "50000") }

let calcBreakEvenCommon =
    let row (m: string) (d: string) = beOr m d "20" "250000"
    let cash, loaded = "common-cash/persistent", "common-loaded/persistent"
    { Quantity = "Break-even assets at 20 bps and $250,000 on one common definition (five equal sponsors, persistent, 1% asset grid): cash and fully loaded"
      OutlineIds = [ "DAF-07.05.02.02" ]
      Refs = [ "R-COM-012-F04" ]
      Inputs = breakEvenInputs
      Method =
        "Each engine evaluated at five equal sponsors over a 1% geometric asset grid from $10m to $20bn; break-even is the smallest assets at and above which revenue covers cost at every grid point. Cash = each model's own cash view; fully loaded = its own loaded view. No source states these figures, so the 'reported' side repeats the recomputed value and the entry records a new common-basis result, not a reproduction of a published one."
      Checks =
        [ chk "constraint-led, cash" (roundTo 2 (row cacM cash)) (row cacM cash) 2 "bn"
          chk "constraint-led, fully loaded" (roundTo 2 (row cacM loaded)) (row cacM loaded) 2 "bn"
          chk "zero-based enterprise, cash" (roundTo 2 (row zbeM cash)) (row zbeM cash) 2 "bn"
          chk "zero-based enterprise, fully loaded" (roundTo 2 (row zbeM loaded)) (row zbeM loaded) 2 "bn"
          chk "capital-minimisation, cash" (roundTo 2 (row capM cash)) (row capM cash) 2 "bn"
          chk "capital-minimisation, fully loaded" (roundTo 2 (row capM loaded)) (row capM loaded) 2 "bn"
          chk "first study, cash" (roundTo 2 (row modB cash)) (row modB cash) 2 "bn"
          chk "first study, fully loaded" (roundTo 2 (row modB loaded)) (row modB loaded) 2 "bn"
          chk "displacement closed form, cash" (roundTo 2 (row md5 cash)) (row md5 cash) 2 "bn"
          chk "displacement closed form, fully loaded" (roundTo 2 (row md5 loaded)) (row md5 loaded) 2 "bn" ]
      Missing = []
      Note =
        "New computation for the exhibit; there is no source figure to differ from. Putting the models on one definition does not reconcile them: the constraint-led model stays at about a sixth of the others because its cost inputs differ, not its definition. The bridge is in report/planning/cost-model-reconciliation.md." }

let calcBreakEvenStated =
    let stated (model: string) (bal: string) =
        exhibit
        |> List.find (fun r -> (col "model" r).StartsWith model && (col "definition" r).StartsWith "own/stated-inputs" && col "fee_bps" r = "20" && col "mean_balance" r = bal)
    let pair (label: string) (model: string) (bal: string) =
        let r = stated model bal
        chk label (roundTo 2 (bn (numOr0 "source_value" r))) (bn (numOr0 "break_even_assets_usd" r)) 2 "bn"
    { Quantity = "Break-even rebuilt from each model's stated summary inputs (fixed cost and marginal cost per account) against the model's published figure"
      OutlineIds = [ "DAF-07.05.02.02"; "DAF-07.05.01.03" ]
      Refs = [ "R-COM-012-F04"; "R-COM-019-F01" ]
      Inputs = breakEvenInputs
      Method =
        "Closed form assets = fixed / (fee - marginal cost per account / mean balance), using only the fixed and marginal figures each model's documents state, at 20 bps. Compared with the figure the model's engine publishes."
      Checks =
        [ pair "zero-based enterprise, $250k" zbeM "250000"
          pair "capital-minimisation managed-platform design, $250k" "capital-minimisation/F5-standalone-MSP (" "250000"
          pair "capital-minimisation managed-platform design, $100k" "capital-minimisation/F5-standalone-MSP (" "100000"
          pair "capital-minimisation with adjustments, $250k" "capital-minimisation/F5-standalone-MSP+adjustments" "250000"
          pair "capital-minimisation full scope, $250k" "capital-minimisation/F5-standalone-full-scope (" "250000" ]
      Missing = []
      Note =
        "The summary inputs do not reproduce the engines' results: cost is stepped (staff are added in whole people, sponsors in whole units), so a single fixed figure and a single marginal figure describe one operating point only. The gap is small near the point the summary was taken from ($250,000: -1.5% to -7%) and large away from it ($100,000: about +50%). The outline should not quote a fixed-plus-marginal pair as if it generated the break-even figures." }

let notReproducible =
    [ { Quantity = "Median account payout of about 9% over three years in the compiler's voluntary sample (111 programmes, about 50,000 accounts)"
        OutlineIds = [ "DAF-02.05.04.02" ]
        Refs = []
        Inputs = []
        Method = "None possible: the account-level sample is the compiler's and is not in the repository."
        Checks = []
        Missing = [ "Account-level data from the compiler's voluntary sample; only the published summary statistic is available." ]
        Note = "Reported figure is a quotation of a published summary, not a computation of this research." }
      { Quantity = "Mean balance near $141,000 at which basis-point pricing fails in the commissioning party's models"
        OutlineIds = [ "DAF-07.05.01.03" ]
        Refs = [ "R-CDP-016-F06" ]
        Inputs = [ pExhibit ]
        Method = "Not recomputed as a single threshold: the balance at which a model stops breaking even depends on fee, sponsor count and definition, and each model gives a different answer (see the exhibit data)."
        Checks = []
        Missing = [ "A statement of which model, fee and definition the $141,000 figure belongs to. On the common definition at 20 bps the zero-based and capital-minimisation models fail at $50,000 and break even at $100,000; the constraint-led model breaks even at every balance tested." ]
        Note = "The outline title treats $100,000 to $141,000 as model inputs, which is accurate; it should not be read as a computed threshold." } ]

let calculations =
    [ calcGrants; calcContribs; calcPayout; calcNetting; calcGrowth; calcAssets
      calcConcentrationPublished; calcConcentrationCorrected; calcAffiliated; calcTypeShares
      calcAccounts; calcMeanBalance; calcLongTail; calcThresholds; calcSmallAccounts
      calcVendorNamed; calcVendorLinked; calcVendorRevenue; calcNoContractor
      calcExitRates; calcOperatingCost; calcCostPerGrant; calcStaffCost; calcTailCost; calcTailFee; calcTailPayout
      calcFeeCensus; calcPriceBand; calcGivingShare; calcReviewScreen; calcDonorInfo; calcPortals; calcMinimums
      calcBreakEvenOwn; calcBreakEvenCommon; calcBreakEvenStated ]
    @ notReproducible

// ---------------------------------------------------------------------------------------------
// Output
// ---------------------------------------------------------------------------------------------

let missingInputs =
    calculations |> List.collect (fun c -> c.Inputs) |> List.distinct |> List.filter (fun p -> not (File.Exists(repoPath p)))

let toJson (i: int) (c: Calc) =
    let st = status c
    let diffs = differences c
    let note =
        [ (if c.Note = "" then [] else [ c.Note ])
          (if diffs.IsEmpty then [] else [ "Differences: " + String.concat "; " diffs + "." ])
          (if c.Missing.IsEmpty then [] else [ "Not recomputed: " + String.concat " " c.Missing ]) ]
        |> List.concat
        |> String.concat " "
    let reported =
        if c.Checks.IsEmpty then "as stated in the outline; see note"
        elif c.Quantity = calcBreakEvenCommon.Quantity then "none: no source states these figures (new common-basis computation)"
        else reportedText c.Checks
    let reproduced = if c.Checks.IsEmpty then "" else reproducedText c.Checks
    String.concat "\n"
        [ " {"
          sprintf "  \"id\": %s," (jsonString (sprintf "CALC-%03d" (i + 1)))
          sprintf "  \"quantity\": %s," (jsonString c.Quantity)
          sprintf "  \"outline_ids\": %s," (jsonList c.OutlineIds)
          sprintf "  \"refs\": %s," (jsonList c.Refs)
          sprintf "  \"inputs\": %s," (jsonList c.Inputs)
          sprintf "  \"method\": %s," (jsonString c.Method)
          sprintf "  \"reported\": %s," (jsonString reported)
          sprintf "  \"reproduced\": %s," (jsonString reproduced)
          sprintf "  \"status\": %s," (jsonString st)
          sprintf "  \"note\": %s" (jsonString note)
          " }" ]

let outPath = repoPath "report/canonical/calculations.json"
File.WriteAllText(outPath, "[\n" + (calculations |> List.mapi toJson |> String.concat ",\n") + "\n]\n")

printfn "Market and cost re-computation (reproduced arithmetic; not independent verification)"
printfn "-----------------------------------------------------------------------------------"
calculations
|> List.iteri (fun i c ->
    printfn "CALC-%03d  %-28s %s" (i + 1) (status c) c.Quantity
    differences c |> List.iter (printfn "            differs: %s")
    c.Missing |> List.iter (fun m -> printfn "            not recomputed: %s" (if m.Length > 150 then m.Substring(0, 150) + "..." else m)))

let countBy' s = calculations |> List.filter (fun c -> status c = s) |> List.length
let allChecks = calculations |> List.collect (fun c -> c.Checks)
printfn ""
printfn "calculations: %d  reproduced: %d  reproduced-with-difference: %d  not-reproducible: %d"
    calculations.Length (countBy' "reproduced") (countBy' "reproduced-with-difference") (countBy' "not-reproducible")
printfn "individual figures compared: %d  agree at reported precision: %d  differ: %d"
    allChecks.Length (allChecks |> List.filter agrees |> List.length) (allChecks |> List.filter (agrees >> not) |> List.length)
if not missingInputs.IsEmpty then
    printfn "WARNING: input paths not found: %s" (String.concat ", " missingInputs)
printfn "wrote %s" outPath
