/// Immutable records for the report architecture: research inventory, outline, traceability, exhibits and gaps.
module ReportArchitecture.Domain

type Finding =
    { Fid: string
      Statement: string
      ClaimClass: string
      Quality: string
      Heading: string
      LineStart: int
      LineEnd: int
      Sources: string
      Caveat: string
      Restates: string }

type ExternalSource = { Name: string; Kind: string; Ref: string }

type DocContradiction = { WithPath: string; Description: string }

type ResearchItem =
    { Id: string
      Path: string
      Batch: string
      Subject: string
      DocType: string
      ResearchDate: string
      Quality: string
      CommercialScope: string
      Topics: string list
      OriginalSources: ExternalSource list
      DerivedFrom: string list
      Related: string list
      Contradictions: DocContradiction list
      Supersession: string
      SupersededBy: string list
      Limitations: string
      Disposition: string
      DispositionReason: string
      Findings: Finding list }

type OutlineItem =
    { Id: string
      Title: string
      Purpose: string
      Questions: string list
      Arguments: string list
      Contradictory: string
      Strength: string
      Limitations: string
      DependsOn: string list
      Words: int
      Readiness: string
      Scope: string
      ClaimClass: string
      Substantive: bool
      Exclusions: string
      Acceptance: string list
      Reviews: string list }

type TraceRow = { Ref: string; OutlineId: string; Relation: string; Note: string }

/// One entry per argument: the single finding that governs the claim and the kind of evidence it rests on.
type GoverningEntry = { OutlineId: string; Governing: string; Note: string; Basis: string; WouldChange: string }

/// Reading-order placement of a chapter in another part; identifiers never change.
type Placement = { Id: string; PlacedIn: string; After: string; PointerWords: int; Reason: string; ReviewFindings: string list }

type PublicationRisk =
    { Id: string
      OutlineIds: string list
      Chapter: string
      Subject: string
      Category: string
      Claim: string
      Supporting: string list
      Contrary: string list
      Harm: string
      Strength: string
      Mitigation: string
      Residual: string
      Disposition: string }

type Calculation =
    { Id: string
      Quantity: string
      OutlineIds: string list
      Refs: string list
      Inputs: string list
      Method: string
      Reported: string
      Reproduced: string
      Status: string
      Note: string }

/// Record of a primary source being read again to settle or describe a contradiction.
type Reread = { Date: string; Sources: string list; Result: string }

type Exhibit =
    { Id: string
      OutlineIds: string list
      Title: string
      Purpose: string
      RequiredData: string
      Sources: string list
      Method: string
      Format: string
      Readiness: string
      AdditionalWork: string }

type Gap =
    { Id: string
      Class: string
      Title: string
      OutlineIds: string list
      ExistingEvidence: string
      Question: string
      Investigation: string
      Disclosure: string
      CompensatingEvidence: string
      WouldChange: string }

type Contradiction =
    { Id: string
      Topic: string
      Sides: string list
      Refs: string list
      Status: string
      Governing: string
      OutlineIds: string list
      GapIds: string list
      Reread: Reread option }

type Synthesis =
    { Id: string
      Statement: string
      Disciplines: string list
      Constituents: string list
      Reasoning: string
      Limitations: string
      Competing: string
      OutlineIds: string list }

type Override = { ResearchId: string; Disposition: string; Reason: string }

type Baseline = { Repository: string; Commit: string; Date: string }

type Model =
    { Baseline: Baseline
      Research: ResearchItem list
      Outline: OutlineItem list
      Trace: TraceRow list
      Exhibits: Exhibit list
      Gaps: Gap list
      Contradictions: Contradiction list
      Syntheses: Synthesis list
      Overrides: Override list
      /// Governing-finding entries (optional input) and the part ids that have a governing file.
      Governing: GoverningEntry list
      GoverningParts: Set<string>
      Placements: Placement list
      Risks: PublicationRisk list
      Calculations: Calculation list
      /// Hand-written chapter drafts under report/draft (relative path -> text).
      Drafts: Map<string, string>
      /// Optional canonical files that could not be parsed.
      LoadErrors: string list
      /// Every tracked file in the repository (relative path, line count for text files).
      Files: Map<string, int>
      /// Heading texts of every Markdown file, used to verify finding anchors.
      Headings: Map<string, Set<string>> }

type Severity =
    | Error
    | Warning

type Issue = { Severity: Severity; Code: string; Message: string }

let levelOf (id: string) =
    match id.Split('.').Length with
    | 1 -> "part"
    | 2 -> "chapter"
    | 3 -> "section"
    | _ -> "argument"

let parentOf (id: string) =
    match id.LastIndexOf '.' with
    | -1 -> None
    | i -> Some(id.Substring(0, i))

let partOf (id: string) = id.Split('.')[0]

/// "DAF-07" -> "Part 7"; "DAF-AP" -> "the appendices".
let partLabel (partId: string) =
    match partId.Replace("DAF-", "") with
    | "AP" -> "the appendices"
    | n -> "Part " + n.TrimStart('0')

let isAppendix (id: string) = id.StartsWith "DAF-AP"

let private fidPattern = System.Text.RegularExpressions.Regex(@"^(R-[A-Z]+-\d+)-F\d+$")

/// "R-FIS-001-F02" -> "R-FIS-001"; a bare research id is returned unchanged.
let researchIdOfRef (r: string) =
    let m = fidPattern.Match r
    if m.Success then m.Groups[1].Value else r

let isFid (r: string) = fidPattern.IsMatch r
