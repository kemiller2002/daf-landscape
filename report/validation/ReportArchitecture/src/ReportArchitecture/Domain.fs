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
      Disclosure: string }

type Contradiction =
    { Id: string
      Topic: string
      Sides: string list
      Refs: string list
      Status: string
      Governing: string
      OutlineIds: string list
      GapIds: string list }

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

let isAppendix (id: string) = id.StartsWith "DAF-AP"

let private fidPattern = System.Text.RegularExpressions.Regex(@"^(R-[A-Z]+-\d+)-F\d+$")

/// "R-FIS-001-F02" -> "R-FIS-001"; a bare research id is returned unchanged.
let researchIdOfRef (r: string) =
    let m = fidPattern.Match r
    if m.Success then m.Groups[1].Value else r

let isFid (r: string) = fidPattern.IsMatch r
