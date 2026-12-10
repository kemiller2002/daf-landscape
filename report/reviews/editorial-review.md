# Editorial review

> **Status of this document.** This is an independent review of the report outline, written by a reviewer who did not build the outline and was instructed to find faults. It was written against the outline as it stood between commits `3c0a817` and `0039a7b` on the working branch, before reconciliation. Item titles and counts quoted here may since have changed. What was done about each finding is recorded in the [review reconciliation](review-reconciliation.md). The text below is the reviewer's own and has not been edited for agreement with the lead editor. All reviewers and the lead editor are instances of the same model family; see GAP-004 in the [research gap register](../planning/research-gaps.md).

## Reviewer conventions
Reviewer scope: the whole outline index (815 lines), the five editorial documents, the gap, synthesis, exhibit, contradiction and readiness registers, and the parts files for the chapters checked. 62 arguments and 6 of the 10 syntheses were followed to their evidence.

Conventions used below:

- `M/` means `research/mission-2026-11-14/`. Other paths are relative to the repository root.
- In the verification logs, depth **S** means the cited source lines were opened and read; depth **I** means only the inventory record of the finding (`report/canonical/inventory/*.jsonl`) was read.
- Counts of trace rows come from `report/canonical/trace/*.jsonl` joined to the inventory.


## PART A. Senior research editor review (prefix ED)

### Verdict

The descriptive spine (Parts 2 to 5, 8) is well evidenced and the order "roles before numbers" is right. The outline is not yet a document from which independent agents can write chapters: argument entries carry boilerplate purposes, no governing figure and 20 to 40 unranked evidence rows, and 77 of 489 arguments have no evidence rows at all, including all of Part 1 and the conclusions chapter it is supposed to be written from. Claim classes are assigned generously: 84 of the 197 evidenced "fact" arguments have no established-fact support. Two of the six diagnoses in Part 10 (review effort, and price against cost) do not rest on an observed industry outcome; they rest on the commissioning venture's own design baseline and cost models, which breaks the outline's own rules. Four of the six syntheses I checked do not follow from their listed constituents as worded. The architecture is sound in shape but Part 10 is over-sized and over-confident for its evidence.

### Findings

#### ED-01 (blocker). The "180-day re-verification" practice is the commissioning venture's own design baseline, not an observed industry practice

- **Items:** DAF-10.05 (all), DAF-10.05.01.01, DAF-10.08.01.01, DAF-04.04.02.01, DAF-10.05.03.01, DAF-11.01.01.01, DAF-08.07.03.02, SYN-005, CON-022.
- **What is wrong:** DAF-10.08.01.01 lists "periodic 180-day re-verification" first among industry conventions, and DAF-10.05.01.01 says "periodic full re-verification and per-grant sign-off are standard published policy". No finding mapped to either item shows any sponsor publishing or practising a 180-day cycle. The research traces the number to the owner's product: `research/competitive-displacement/04-charity-intelligence-architecture.md:46` says "The 180-day cycle is a sponsor or platform policy choice (Unbound's 180-day decision record)" and that removing it is "a saving against a self-imposed cost, not an advantage over incumbents that already check at transaction time". The record itself is `docs/automated-charity-assurance-180-day-decision-record-v0.1.md:7`. The research's own adversarial reviewer says the comparison is "against a full human review of 20,000 charities every 180 days that I do not perform" and asks for it to be labelled "a hypothetical conventional review" (`research/competitive-advantage-creation/data/evidence/adversarial/REV1-daf-sponsor-executive.md:23`). The trace carries that finding (R-CAC-033-F03) on DAF-10.05.01.01 as a single "contradicts" row among 14 "supports", 7 of which are venture model outputs.
- **Why it matters:** a straw-man baseline from the venture's cost model has become an industry habit, then a diagnosis, then a recommendation ("change-driven verification ... available without new law", DAF-11.01.01.01), which is also the owner's ratified product configuration (R-CAC-002-F01, R-CAC-027-F01).
- **Change:** (a) delete "periodic 180-day re-verification" from DAF-10.08.01.01; (b) retitle DAF-10.05.01.01 to "What sponsors do at approval and between grants is unmeasured; enforcement is minimal and eligibility-relevant status change is rare"; (c) demote DAF-10.05 from a diagnosis to an "open question" section, class hypothesis, because its outcome is not observed (this is the outline's own test in DAF-10.01.01.01); (d) reword DAF-11.01.01.01 to drop the cost comparison against the 180-day baseline; (e) rewrite CON-022, which currently records this as "research against owner design" when both sides are the owner's material.

#### ED-02 (blocker). The "price follows assets, cost follows activity" diagnosis rests on venture models, not on an observed outcome

- **Items:** DAF-10.07 (all), DAF-10.07.01.01, DAF-07.05.01.01, DAF-07.05.01.03, DAF-01.01.01.03, DAF-02.06.01, SYN-003.
- **What is wrong:** DAF-10.07.01.01 is classed "observation" and titled "Small programmes are unserved by outsourcers; high-balance accounts cross-subsidise; payout reduces the servicer's revenue". Of its 10 supporting rows, 9 come from venture packages and are model outputs (for example R-CAC-100-F02 at `research/competitive-advantage-creation/zero-based-economics/07-commercial-models.md:25-34`, R-COM-048-F05, R-ZBE-018-F03). The one independent row is about sponsor minimum fees. The two independent rows on the item are both "qualifies" and both cut against it: R-MIS-161-F02 rates the payout incentive "Low" for causing any measured delay, and R-MIS-241-F04 finds no cross-sectional sign of it. "Unserved" is contradicted elsewhere in the corpus: R-CAC-006-F06 says "small programmes are already common" (median tail sponsor runs 24 DAFs), and one vendor is recorded serving 359 to 373 community foundations (R-MIS-156-F05, R-MIS-189-F02). DAF-07.05.01.03 has 16 supports, none independent. "Cost follows accounts and grants" is how the venture's activity-based model is built; it is a premise, not a result. DAF-07.05.01.01's own qualifiers say so (R-MIS-083-F02: at community foundations "cost follows neither DAF accounts nor DAF assets but total foundation size").
- **Rules broken:** narrative-architecture rule 6 (venture-modelled figures only in DAF-11.04 and the model sections of Parts 6 and 7); editorial standard 7; DAF-10.01.01.01 (diagnoses only on observed outcomes).
- **Change:** split the claim. Keep as observation, in DAF-07.04.01: "administration is priced mainly on assets; in the few observed contracts the per-account figure varies less than the basis-point figure". Move everything about cost behaviour, break-even and "unserved" to DAF-11.04 and AP.07 as modelled. Reclass DAF-10.07.01.01 to hypothesis, drop DAF-10.07 from the six diagnoses, and remove DAF-01.01.01.03 from the Part 1 headline list or restate it as a hypothesis with "cost side unmeasured".

#### ED-03 (major). 77 arguments have no evidence rows, including Part 1, the conclusions chapter and 18 "facts"

- **Items:** all DAF-01 arguments (13); DAF-12.02.01.01, DAF-12.02.02.01, DAF-12.02.03.01, DAF-12.03.01.01, DAF-12.04.01.01; DAF-10.09.01.01, DAF-10.09.01.02, DAF-10.06.03.01, DAF-10.01.02.01; DAF-03.06.01.03, DAF-07.03.01.04, DAF-08.03.02.03, DAF-08.04.02.03, DAF-08.04.02.04, DAF-08.05.02.03, DAF-05.02.02.03, DAF-05.02.02.04, DAF-05.07.01.04, DAF-06.04.02.03 and 49 others (full list: arguments with zero rows in `report/canonical/trace/`).
- **What is wrong:** the parts files print an evidence strength for these items with the note "(no finding-level rows)", for example "Evidence strength: medium-high (no finding-level rows)" on DAF-03.06.01.03 in `report/outline/parts/DAF-03.md`. A strength label with no evidence is not a strength label. The coverage report confirms the state: "61 unsupported", "Validation errors / warnings 85 / 16" (`report/validation/coverage-report.md`). Evidence exists for some of them and was simply not traced: DAF-03.06.01.03 corresponds to R-MIS-166-F02 (`M/private-equity-daf-ecosystem-map.md:186`), which the source labels "[Inference, M]", so the argument's "fact" class is also wrong; DAF-07.03.01.04 corresponds to R-ROOT-001-F10 (67 to 89 basis points, not "about two-thirds of 1%").
- **Part 1 cannot be written.** DAF-01.01.01 is titled "Ten findings" and lists four arguments. The narrative architecture says "Part 1 is written from Part 12", but DAF-12.02 has three arguments, one per confidence band, with no rows. No list of ten findings exists anywhere in the outline.
- **Change:** trace or delete every zero-row argument before any chapter is assigned. Print "not evidenced" instead of a strength where there are no rows. Enumerate the ten findings in DAF-12.02 now, each pointing to the Parts 2 to 9 arguments it summarises, and derive DAF-01.01.01 mechanically from that list.

#### ED-04 (major). Claim classes are promoted: nearly half the "facts" are observations, estimates or absence findings

- **Items:** 221 arguments classed "fact" (45% of all arguments).
- **What is wrong:** editorial standard 1 defines an established fact as "a statute, filing or audited statement says exactly this" and forbids promotion. Of 197 "fact" arguments that have supporting rows, 84 have no supporting finding classed established-fact; they rest on direct observation, estimate or inference. 48 "facts" are absence findings ("No sponsor publishes ..."), which standard 1 and narrative rule 5 treat as observations stated with the number of documents read. Computed aggregates are classed fact: DAF-03.02.01.01, DAF-03.02.01.02, DAF-03.02.02.01 (concentration on a panel with imputed values), DAF-03.08.02.01, DAF-04.04.04.01, DAF-07.04.01.01 (the supporting finding R-COM-047-F01 is itself an estimate), DAF-05.02.03.01 (one month). Four "facts" have only inference or industry-claim support: DAF-04.05.04.01, DAF-09.01.01.01, DAF-10.01.01.02, DAF-AP.07.01.01.
- **Change:** apply the rule mechanically. An argument may be "fact" only if at least one supporting finding is established-fact and the title says no more than that finding. Absence findings become "observation" and the title carries "in N documents read". Aggregates computed by the research become "observation" (measured from filings) or "estimate" (where imputation, netting tiers or allocation rules enter).

#### ED-05 (major). SYN-002 (grant-side identity) misstates its own constituents

- **Items:** SYN-002, DAF-10.03, DAF-10.03.01.01, DAF-01.01.01.02, DAF-02.06.02.02.
- **What is wrong:** the reasoning says "most sponsors withhold donor details by default". The constituent R-MIS-117-F02 (`M/direction-nonprofit-side-experience.md:94`) gives defaults of "full contact 36%, name only 24%, fund name only 35%, other 5% and anonymous 1%" in a survey of 128 managers, 86% community foundations: 60% send at least the donor's name. The asset-weighted check the outline itself uses says "the defensible statement is that neither rule holds at the top 20" (`M/validation-wave34a-report.md:139-148`): full contact documented for 33.2% of assets, withholding for 17.2%, undocumented for 44.6%. The largest sponsor reports that 80% of its grants carry name and address (R-MIS-278-F08). Second, the constituent on "defective identifiers" (R-MIS-121-F04) concerns EIN errors on sponsors' Form 990 Schedule I, about 1.6% of dollars; that is tax-return data quality, not what a recipient receives with a grant. Third, the constituent R-MIS-224-F06 shows paper cheques costing three to five times an electronic grant, which is a money-movement cost and cuts against "not the movement of money".
- **Change:** restate SYN-002 as "Donor-identity defaults vary and are undocumented for nearly half of top-20 assets; no common remittance standard exists; charities pay a checkout intermediary partly for attribution." Retitle DAF-10.03 from "The recipient does not know who gave" to "Donor information reaching recipients is inconsistent and undocumented". Remove "only" from DAF-10.03.01.01. Change DAF-01.01.01.02 from "identity and data, not money movement" to "identity and data as well as payment method". Move R-MIS-121-F04 out of the constituents.

#### ED-06 (major). SYN-004 (hidden dependency) includes a counter-example as support and relies on the unconfirmed link

- **Items:** SYN-004, DAF-03.02.03.01, DAF-10.06, DAF-01.01.01.04.
- **What is wrong:** the statement is that the largest dependencies "are relationships that filings do not require anyone to disclose". The constituent R-ROOT-064-F01 is a relationship fully disclosed in audited statements and the return (the outline's own qualifier R-ROOT-061-F08 on DAF-10.06.01.01 says it is "disclosed in audit and return, not hidden"). Two constituents (R-MIS-125-F01, R-MIS-126-F04) concern affiliate cost, which belongs to SYN-010. What remains is the one hosting-only relationship (see SK-01). DAF-03.02.03.01's title, "platform-level concentration exceeds sponsor-level concentration", is supported only by comparing a vendor-link floor (32%, any kind of link) with one sponsor's share (20%); three qualifying rows say concentration at that layer is "not computable" (R-MIS-331-F06) and that "shared infrastructure across programmes is not evidenced" (R-ROOT-063-F03).
- **Change:** split SYN-004 into (a) affiliate-borne cost, merged into SYN-010, and (b) "several branded programmes share one vendor's hosting; whether they share operations is not established". Retitle DAF-03.02.03.01 to "Several large programmes share one vendor at some layer; concentration at that layer cannot be computed".

#### ED-07 (major). SYN-005 and SYN-007 do not follow as worded

- **SYN-005** ("review effort is set by audit expectation and habit ... while the losses that occur come from payee-detail fraud"). No constituent observes review effort; GAP-002 says none exists. The loss evidence (R-CAD-010-F01, `research/competitive-advantage/charity-network-and-onboarding/09-charity-network-security.md:72-76`) is two press-reported cases at a private foundation and a non-DAF nonprofit, graded "Medium"; the outline's own DAF-05.07.01.01 says none was found at a DAF sponsor. The status-change constituent is one month and the source says "one month is not a seasonal profile" (`.../06-continuous-vetting.md:49`). **Change:** class the whole synthesis as hypothesis and reword to "Enforcement and eligibility-relevant status change are both rare; whether review effort is proportionate is unknown because review effort is unmeasured."
- **SYN-007** ("AI itself contributes a small share"). The constituent R-COM-050-F01 (`research/commercial-opportunity/servicing-economics/04-activity-cost-and-capacity.md:54`) models "conventional 260 min ... conventional+AI 124", a 52% cut from AI alone, while R-CDP-011-F04 attributes about 6% to AI. The synthesis cites both and does not reconcile them; they differ in the order in which redesign and AI are applied. **Change:** state the order-of-attribution problem in the synthesis and in DAF-07.05.03.01, and say that the two venture models disagree on AI's share by a factor of about eight depending on that order.
- **SYN-003**: see ED-02. Five of six constituents are venture-package estimates; the sixth (R-MIS-112-F10) is about the size of the tail's fee pool and does not bear on the claim.

#### ED-08 (major). Argument entries cannot be written from the outline alone

- **Items:** all 489 arguments.
- **What is wrong:** every argument's purpose is the same sentence ("Establish, qualify or reject this fact within ...") and every question is "What evidence supports, qualifies or contradicts the claim: <title>". Titles avoid the number ("a multiple", "several billion", "tens of millions", "a fraction of 1%", "a few dozen"). The writer is then handed up to 44 rows (DAF-03.05.02.03), 41 (DAF-05.01.03.01, DAF-10.08.01.01) or 36 (DAF-04.04.03.01) with no indication of which figure governs. Example: DAF-03.03.03.01 has rows giving in-state shares of 83.1% (median, all community-foundation grants), 65.3% (pooled, same basis) and 60.0% / 71.2% (DAF grant dollars only, R-MIS-267-F10); the title mixes the first two and compares them with a nationals figure from the third basis. Relation labels are unreliable: on DAF-03.02.01.02 the two rows that carry the "about 40%" figure are labelled "contradicts"; on DAF-07.02.02.02 the row that is the only basis for the claim (R-CAD-023-F03) is labelled "contradicts".
- **Change:** add to each argument a one-line governing statement with the figure, unit, period, basis and the single governing finding id; cap listed rows at the five the writer must use and push the rest to the traceability matrix; re-audit "contradicts" labels (a script can list every argument where a "contradicts" row and the title share a number).

#### ED-09 (major). The same finding is an argument in up to five places; "written once and referenced" is not implemented

- **Items and duplicates:**
  - zero-employee affiliated sponsors: DAF-02.03.03.02, DAF-03.03.01.01, DAF-07.02.01.02, DAF-07.03.02.01, DAF-08.05.01.01
  - loss falls on the donor: DAF-05.04.02.02, DAF-06.02.03.01, DAF-06.07.03.01, DAF-08.04.02.02
  - no sanctions penalty names a charity or donor platform: DAF-05.05.03.02 and DAF-08.02.02.01 (identical wording)
  - processor thresholds and batching are written policy: DAF-05.04.03.01 and DAF-09.05.02.01
  - a sponsor owns a platform serving competitors: DAF-03.06.01.01, DAF-08.05.02.01, DAF-09.04.01.01
  - sponsors pay wealth firms directly: DAF-03.08.01.02 and DAF-09.02.01.02
  - median account payout: DAF-02.05.04.02 and DAF-09.01.02.01
  - public-support exit: DAF-03.07.02.02 and DAF-08.05.03.01
  - in-state share: DAF-03.03.03.01 and DAF-05.01.02.02
  - no published service standards: DAF-03.08.03.02, DAF-04.05.02.01, DAF-04.07.02.01
  - credential and automation bans: DAF-05.04.02.01 and DAF-06.02.02.01
  - only an adopted standard creates a network effect: DAF-05.02.02.02 and DAF-11.01.02.02
  - pooled intake then attribution: DAF-02.04.01.02 and DAF-04.02.01.01
  - cutover freezes: DAF-04.08.01.01, DAF-08.07.02.02, DAF-10.04.01.01
- **Change:** name one home argument per finding and convert the others to cross-reference stubs with no word allowance. This alone should remove 8,000 to 10,000 words and is a precondition for parallel drafting, because two writers will otherwise state the same figure on different bases.

#### ED-10 (major). Diagnosis leaks into the "neutral" parts

- **Items:** DAF-02.06 (whole chapter), DAF-02.06.02.02, DAF-03.07.04, DAF-05.04.03.03, DAF-05.07.02.02, DAF-06.03.03.02, DAF-07.05.01.01, DAF-07.05.03.02, DAF-08.07.02.01, DAF-08.07.03.02.
- **What is wrong:** the architecture decision says "Parts 2 to 9 state findings and Part 10 states causes" and "a sponsor can read the descriptive parts without accepting the diagnosis". Parts 2 to 9 contain 31 inference or hypothesis arguments. DAF-02.06 ("Incentives: who is paid for what") argues the Part 10 incentive case in Part 2, before any of the Part 7 evidence. DAF-08.07.03.02 ("Review effort is not proportional to enforced risk") is DAF-10.05 stated in Part 8. DAF-02.06.02.02 is DAF-10.03.01.02.
- **Change:** move DAF-02.06 into Part 7 as its closing chapter (facts on who is paid) and move its inferences to Part 10. Delete DAF-08.07.03.02 and DAF-08.07.02.01 from Part 8 or convert them to forward references.

#### ED-11 (minor). Lengths are out of proportion to evidence

- Part 10 is allotted 12,300 words at "low-medium" strength, more than Part 7 (9,400), Part 8 (10,600) or Part 6 (11,000), although the rule is that it "cites, and does not repeat, the numbers". With ED-01 and ED-02 applied it should be about 6,000.
- DAF-03.05.02, the most contestable section in the report (112 trace rows, one named vendor's market share), has 900 words. It needs about 1,500 including the tier table.
- DAF-01.01.01 gives 1,200 words to ten findings "each with its claim class and confidence"; publication-readiness gives the executive report 6,000 to 8,000 words while DAF-01 totals 3,500. Reconcile.
- The 15 `needs-research` sections total about 7,500 words; "written short and honest" (publication-readiness) implies about half that.

#### ED-12 (minor). Readiness labels contradict the gap register

- DAF-05.04.02 and DAF-06.02.02 are "ready-with-caveats", yet GAP-005 lists them as resting on "one sponsor's Program Agreement clauses cited in dozens of files [that] remain uncleared", and publication condition 1 says such findings must be cleared or removed. They should be "blocked" like DAF-AP.04.01.
- DAF-10.05.01 and DAF-10.07.01 are "ready-with-caveats" while depending on GAP-002 and GAP-027 (critical and significant).

#### ED-13 (minor). Editorial documents are out of step with the built outline

- `report/editorial/architecture-decision.md` says the decision rests on "the reconciled reviews in review reconciliation"; that file does not exist (`report/validation/link-validation-report.md`, LNK-04). The decision record therefore claims a review that had not happened when it was dated.
- `report/editorial/audience-analysis.md` still refers to a Part 13 ("the opening page of Parts 10 and 13"; "Parts 2, 5, 13"; "every section; Part 12" for evidence strength) and to "7.2–7.3" in the old numbering.
- The decision says "twelve-part"; the outline and coverage report count 13 parts.
- "Recommendation" is used as a class for editorial conventions (DAF-02.01.03.02, DAF-02.05.04.03, DAF-10.01.02.01) and reader guides (DAF-01.02.x), against standard 1 ("only in implication sections"). Give these no claim class.

#### ED-14 (minor). Evidence-strength tallies count restatements

The strength line on each section (for example "11 high, 29 medium-high, 60 medium" on DAF-03.05.02) counts trace rows. Many rows are the same figure restated by a synthesis document or a validation-wave report: DAF-03.02.02.02 has seven "supports" for one computation (HHI 830). The report objectives forbid counting "repeated citations of one source as independent corroboration". Tally distinct underlying analyses, excluding `internal-process` documents and findings whose `restates` field is set.

#### ED-15 (minor). Title and evidence disagree on specific figures

- DAF-07.05.02.02: "break-even assets range from about $0.3bn to $2.7bn across the research's models". The item's own rows include $3.86bn for conventional administration at 20 basis points, P90 $4.25bn and correlated P90 $7.26bn, and "never" at lower fees (`research/competitive-displacement/10-zero-touch-administration-economics.md:29-42`), plus $5.1bn at a $100,000 balance (R-CDP-011-F06) and "about $10bn" in CON-027. Retitle: "from about $0.3bn to over $7bn, and never at some fee levels".
- DAF-07.03.01.01: "like-for-like". The supporting figure divides whole-organisation staff cost by DAF assets (`M/strategic-synthesis.md:90`: "Staff cost (Part IX lines 5-10, whole organisation) is 78.7 bps of DAF assets"). Replace "like-for-like" with "on a whole-organisation basis; 4.4 times on the DAF-allocated basis".
- DAF-07.04.01.01: "about 13 to about 40 basis points". The source's read-across is "about 15-40 bps" (`research/commercial-opportunity/servicing-economics/01-pricing-and-scope.md:89`); 13.3 is a row the source grades "medium" comparability and labels "ops system & service". Use 15 to 40 and class as estimate.

### Verification log (editor)

| # | Item | Finding id | Source path:line | Depth | Result |
|---|---|---|---|---|---|
| E1 | SYN-002 | R-MIS-117-F02 | `M/direction-nonprofit-side-experience.md:89-105` | S | Mismatch: source gives 36/24/35/5/1; "most sponsors withhold" not supported |
| E2 | SYN-002 | R-MIS-121-F04 | `M/direction-recipient-compliance-screen.md:25-43` | I | Mismatch of relevance: Schedule I EIN errors, not remittance data |
| E3 | SYN-002 | R-MIS-224-F06 | `M/queue-infrastructure-nonprofit-costs-emerging.md:163-196` | I | Partial: shows cheque cost 3-5x electronic, which is a payment effect |
| E4 | SYN-002, DAF-10.03.01.01 | R-MIS-278-F07 | `M/validation-wave34a-report.md:139-148` | S | Partial: numbers match; source concludes "neither rule holds" |
| E5 | SYN-003 | R-COM-047-F01 | `research/commercial-opportunity/servicing-economics/01-pricing-and-scope.md:61-91` | S | Partial: per-account range $270-$3,463 across all rows; "stable" only on selected staffed rows, mostly one vendor |
| E6 | SYN-003, DAF-10.07.01.01 | R-CAC-100-F02 | `research/competitive-advantage-creation/zero-based-economics/07-commercial-models.md:25-34` | S | Mismatch of class: model table used as observation |
| E7 | SYN-003 | R-MIS-112-F10 | `M/direction-long-tail-sponsors.md:270-295` | I | Not relevant to the claim |
| E8 | SYN-004 | R-MIS-238-F05 | `M/queue-vendor-scope-ren-denominator.md:186-201` | S | Partial: hosting and build evidence real; source forbids claiming administration |
| E9 | SYN-004 | R-MIS-156-F03 | `M/gap19-graph-consolidation.md:109-123` | S | Match on figures; "confirmed" tier includes hosting-only link |
| E10 | SYN-004 | R-ROOT-064-F01 | `research/ren-five-year-fee-sharing-and-portability-2026-11-12.md:6-20` | I | Counter-example: an audited, disclosed relationship |
| E11 | SYN-005 | R-CAD-007-F01 | `research/competitive-advantage/charity-network-and-onboarding/06-continuous-vetting.md:37-51` | S | Partial: 405 of 236,750 correct for one month; source warns against annualising |
| E12 | SYN-005, DAF-04.04.02.01 | R-CDP-005-F01 | `research/competitive-displacement/04-charity-intelligence-architecture.md:46` | S | Mismatch: source attributes the 180-day cycle to the owner's product record |
| E13 | SYN-005, DAF-10.05.01.02 | R-CAD-010-F01 | `research/competitive-advantage/charity-network-and-onboarding/09-charity-network-security.md:72-76` | S | Partial: two press cases, neither a DAF sponsor |
| E14 | SYN-005 | R-MIS-233-F05 | `M/queue-processor-economics-vendor-profiles.md:139-143` | S | Partial: same passage says disclosed fraud is "rare and small" |
| E15 | DAF-10.05.01.01 | R-CAC-033-F03 | `research/competitive-advantage-creation/data/evidence/adversarial/REV1-daf-sponsor-executive.md:21-23` | S | Mismatch: baseline called hypothetical by the research's own reviewer |
| E16 | DAF-10.08.01.01 | R-DOC-008-F01 | `docs/automated-charity-assurance-180-day-decision-record-v0.1.md:7` | S | Mismatch: 180 days is the owner's design decision |
| E17 | SYN-007 | R-COM-050-F01 | `research/commercial-opportunity/servicing-economics/04-activity-cost-and-capacity.md:49-54` | S | Mismatch: AI alone modelled at 260 to 124 minutes |
| E18 | SYN-007 | R-CDP-011-F04 | `research/competitive-displacement/10-zero-touch-administration-economics.md:46-56` | I | Match to the 6% figure; conflicts with E17 |
| E19 | SYN-008 | R-MIS-205-F01 | `M/queue-batch35-agents-analysts-rails.md:58-83` | S | Partial: the sponsor built or endorses two of the routes, so "routes that sponsor terms forbid" does not describe it |
| E20 | SYN-008 | R-MIS-183-F01 | `M/queue-assurance-everyorg-givinga-monitoring.md:60-80` | I | Mismatch: "no vendor publishes a scoped report" became "no assurance report covers the controls" |
| E21 | DAF-10.07.02.01 | R-MIS-131-F07 | `M/firms-interested-in-daf-organizations.md:91-95` | I | Mismatch: the one row says adviser fees depend on sponsor permission; nothing on inheritance from investment management |
| E22 | DAF-03.06.01.03 | R-MIS-166-F02 | `M/private-equity-daf-ecosystem-map.md:170-186` | S | Partial: untraced in the outline; source labels it "[Inference, M]"; classed fact |
| E23 | DAF-07.05.02.02 | R-CDP-011-F05 | `research/competitive-displacement/10-zero-touch-administration-economics.md:29-42` | S | Mismatch: range in title understates the item's own rows |
| E24 | DAF-07.03.01.01 | R-MIS-245-F08 | `M/strategic-synthesis.md:90` | S | Partial: not like-for-like |
| E25 | DAF-07.04.01.01 | R-COM-047-F01 | as E5, line 89 | S | Partial: 15-40 in source; 13 in title |
| E26 | DAF-03.03.03.01 | R-MIS-050-F01, R-MIS-267-F10 | `M/b42n21-02-cf-local-share-top100.md:16`; `M/validation-wave27-report.md:57` | I | Partial: two bases mixed in one title |
| E27 | DAF-10.04.01.01 | R-MIS-242-F08, R-MIS-236-F01 | `M/regulation-market-structure-portability.md:21`; `M/queue-state-filings-transfer-terms.md:79-96` | I | Match (12 and 8 sponsors reviewed; title should give the counts) |
| E28 | DAF-10.06.01.01 | R-MIS-230-F03 and 17 others | `M/queue-npt-givingpoint-fidelity-stack.md:143-163` | I | Match for affiliate cost and in-fund fees; the vendor element depends on SK-01 |

### What should not change (editor)

1. **Roles and flows before the numbers** (Part 2 ordering). It is the report's real contribution and every later comparison depends on it.
2. **Competing explanations as separate hypothesis arguments in Part 10** (for example DAF-10.04.02.02, DAF-10.05.02.02). Keep them at argument level; do not fold them into limitations text.
3. **The gap register's pre-worded "stated limitation if unresolved"** for each gap. It gives writers the sentence to use.
4. **The contradiction register with a governing reading per conflict.** It needs corrections (CON-003, CON-022) but the mechanism is right.
5. **DAF-04.04.03.02 as its own argument** ("a screen of recipients, not an observation of review"). Placing the limit beside the number, at the same level, is the model the rest of the outline should follow.

### Disagreements with the architecture (editor)

1. **Part 10 should carry four diagnoses, not six, at about half the length.** Measurement (10.02), donor information (10.03, reframed), portability (10.04) and hidden cost and dependency (10.06) start from observed outcomes. Review effort (10.05) and price against cost (10.07) do not; they belong in a short "open hypotheses" chapter. The decision record says Part 10 is "rebuilt around mechanisms the evidence supports"; for two of six that is not so.
2. **DAF-02.06 does not belong in Part 2.** The decision's rule that descriptive parts are neutral is broken by its own Part 2.
3. **DAF-11.04 should move to an appendix with a half-page pointer.** 84% of Part 11's supporting rows are from venture packages (45% "mixed", 39% "echelon-commercial"); the case study is not one labelled chapter inside an otherwise independent part, it is the part's evidence base.
4. **"Owner approval was not required"** is wrong in effect. Three of five publication conditions need owner decisions, and ED-01 and ED-02 show the owner's material shaping the diagnosis. The owner should see and sign the independence statement.
5. **Part 9 is correctly kept thin**, and the international comparators are correctly kept inside Parts 2 and 8. No disagreement there.
