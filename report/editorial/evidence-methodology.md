# Evidence method and its limits

This document says what kinds of evidence the research holds, how each kind may be worded in the report, what evidence does not exist, and what the controls on wording do and do not establish. It binds chapter writers and reviewers together with the [editorial standards](editorial-standards.md). Where the two differ, the more cautious rule applies.

The research is desk research. It reads public documents, filings, published terms and public web pages, and it computes on public datasets. It contains no interviews, no measured operating data, no product tests and no review by anyone outside the research programme. Nothing in this document, and no control described in it, turns a desk reading into a measured or reviewed result.

Counts in section 1 were computed on 2026-12-10 from `report/canonical/inventory/*.jsonl` by a throwaway script that is not committed (it tallies `doc_type` per document, `original_sources[].kind` per source record and `claim_class` per finding). They describe the inventory at the research baseline in [`canonical/baseline.json`](../canonical/baseline.json); the generated [coverage report](../validation/coverage-report.md) holds current totals.

## 1. Kinds of evidence the research holds

### 1.1 Research documents by type

The inventory holds 892 research documents.

| `doc_type` | Documents | What it is |
|---|---|---|
| original-analysis | 300 | The research's own analysis of sources it read |
| validation-qa | 157 | Re-checks within the research programme |
| model | 98 | Models and scenario calculations |
| requirements-spec | 94 | Requirements and design documents written for the commissioning party |
| primary-evidence | 64 | Documents whose main content is evidence collected first-hand from public sources |
| synthesis | 52 | Summaries of other research documents |
| plan-protocol | 49 | Plans and protocols |
| process-log | 31 | Logs of the research process |
| index | 30 | Indexes and navigation |
| data-report | 17 | Reports on a dataset built by the research |
| **Total** | **892** | |

Only 64 documents (7%) are classed as primary evidence. Validation, synthesis, planning, logging and index documents together number 319 (36%); they describe or re-check the research and add no new evidence about the industry. By commercial scope, 306 documents are independent industry research, 244 were produced for the commissioning party's venture, 214 are mixed and 128 are internal process.

### 1.2 Original sources by kind

The 892 documents record 2,419 original-source entries. An entry is one source as one document cites it: a source used by several documents is counted once for each, so these are counts of citations, not of distinct sources. Eighty-one documents record no original source. The `kind` field was filled in by the inventory reviewers without a fixed vocabulary and carries 59 distinct labels; the table groups them and gives each group's labels so that the grouping can be re-done.

| Group | Entries | Labels included (entries) |
|---|---|---|
| Vendor or sponsor first-party material: terms, pages, product documentation, marketing, self-published reports, template contracts | 705 | vendor-first-party (657), sponsor-first-party (13), sponsor-report (7), vendor-publication (7), vendor (6), sponsor-publication (4), legal-contract (4), company-disclosure (3), company-policy (1), company-first-party (1), press-release (1), vendor-pricing (1) |
| Internal to the research programme: models, requirements, registers, other research documents | 312 | internal-model (281), internal-requirements (23), internal-register (4), internal-repository (2), internal-telemetry (1), internal-record (1) |
| IRS Form 990 filings | 301 | irs-990-filing (292), filing (9) |
| Other or unclassified | 276 | other (270), document (6) |
| Statute, regulation and regulator publications | 232 | statute-regulator (192), regulator (19), regulation (5), legislation (4), statute (3), industry-rule (3), regulator-publication (2), regulator-letter (2), regulator-release (1), regulator-guidance (1) |
| Government and other datasets | 193 | government-dataset (148), dataset (27), government-data (15), primary-data (2), patent-database (1) |
| Academic and independent research | 112 | academic (108), academic-research (2), independent-research (1), secondary-analysis (1) |
| Audited financial statements | 94 | audited-financials (94) |
| SEC and other regulatory filings | 78 | sec-filing (61), regulatory-filing (17) |
| Press and trade press | 59 | independent-press (48), press (6), trade-press (5) |
| Forum posts and anecdote | 19 | forum-anecdote (18), practitioner-forum (1) |
| Surveys, trade bodies and industry reports | 13 | survey (8), trade-association (2), industry-benchmark (1), industry-report (1), association-document (1) |
| Web observation by the research | 13 | web (9), web-observation (4) |
| Court records | 12 | court-record (10), court (1), court-document (1) |
| **Total** | **2,419** | |

Points a writer must take from this table:

- The largest single group is what vendors and sponsors publish about themselves. It is evidence of what they say, not of what happens.
- Filed and official material (Form 990, audited statements, SEC and regulatory filings, statute and regulator text, government datasets, court records) accounts for 910 entries, 38% of the total.
- 312 entries point back into the research programme itself. A document whose sources are other research documents adds no evidence.
- No label denotes an interview, a product test, a measurement of operations or an expert review, because none was carried out. The eight "survey" entries are surveys published by others. The four "legal-contract" entries are published templates and published terms, not executed agreements. The single "internal-telemetry" entry is a log of the research's own tooling, not of any sponsor's operations. The two "primary-data" entries are public IRS-derived lists.

### 1.3 Findings by claim class

The inventory records 4,939 findings (4,480 unique after restatements recorded at the baseline are removed; 459 finding records carry a `restates` reference).

| `claim_class` | Findings | Share |
|---|---|---|
| direct-observation | 2,102 | 42.6% |
| inference | 787 | 15.9% |
| estimate | 761 | 15.4% |
| established-fact | 705 | 14.3% |
| recommendation | 248 | 5.0% |
| industry-reported-claim | 224 | 4.5% |
| hypothesis | 76 | 1.5% |
| assumption | 36 | 0.7% |
| **Total** | **4,939** | |

"Direct observation" here means that the research read or computed something itself: a harvest of filed returns, a reading of a public page, a DNS record, or a count of what was not found in the scope read. It never means that the research watched a sponsor, vendor, donor or charity at work. Of the 4,939 findings, 1,130 sit in validation documents and 370 in model documents; a "direct observation" in a validation document is usually an observation about the research, not about the industry.

### 1.4 Datasets

The repository's `data/` directory and the `data` directories under `research/` hold the datasets the findings rest on. By kind:

- **Harvests of filed returns** (IRS e-file XML): sponsor universe, Schedule D Part I DAF totals, Schedule I grant lines, Part VII-B contractor payments, Part IX functional expenses, for example `data/mission-2026-11-14/form990-harvest-sponsor-universe-full.csv`, `data/mission-2026-11-14/form990-contractors-harvest-full.csv`, `data/mission-2026-11-14/sponsor-cost-structure.csv`, `data/mission-2026-11-14/dafrc-sponsor-schedule-d-fy2019-2024.csv`.
- **Extracts from audited statements and SEC filings**: `data/mission-2026-11-14/sponsor-audit-notes.csv`, `data/rcf-ren-audited-admin-payments-2020-2024.csv`, `data/mission-2026-11-14/vendor-lenders-nport-2026.csv`, `data/mission-2026-11-14/bdc-loans-daf-ecosystem-v2.csv`.
- **Regulatory, state and court extracts**: `data/mission-2026-11-14/state-registration-2026-11-20.csv`, `data/mission-2026-11-14/state-daf-law-50-state-check-2026-11-19.csv`, `data/mission-2026-11-14/daf-litigation-2026-11-20.csv`, `data/mission-2026-11-14/breach-notices-daf-parents-2026-11-20.csv`.
- **Published terms and their snapshots**: `data/terms-snapshots/manifest.csv`, `data/mission-2026-11-14/sponsor-terms-census-top20-2026.csv`.
- **Web observations**: `data/watchlist-snapshots`, `data/mission-2026-11-14/nonprofit-donate-page-daf-scan-2026.csv`, `data/mission-2026-11-14/donor-feature-census-2026.csv`.
- **Model inputs and outputs**: `research/zero-based-operational-economics/data/model-inputs`, `research/zero-based-operational-economics/data/model-outputs`, `research/competitive-advantage-creation/data/model-inputs`, `research/competitive-displacement/data/model-inputs`.
- **Records of the research's own re-checks**: the `validation-register-wave*.csv` files in `data/mission-2026-11-14`.

No dataset in the repository was supplied by a sponsor, an administrator, a vendor or a charity. Every one was built by the research from public sources or is the output of a model.

## 2. The ten evidence-basis classes

Each argument in the outline carries one `evidence_basis` value in `report/canonical/governing/`. The class is that of the governing finding: the single finding that fixes the figure or statement. The class limits the wording. A sentence may always be worded more cautiously than its class allows, never less.

There is no class for a product test, an interview or measured operations, because the research contains none (section 3).

| Class | Definition | May be worded as | May not be worded as |
|---|---|---|---|
| `statute-or-regulator` | Primary legal or regulatory text, or data published by a regulator, read first-hand | "Section 4966 provides…"; "IRS data for tax year 2022 show…", with the citation and date | A statement of how the rule applies to a party's facts, or of how a regulator would act (that is `desk-legal-reading`) |
| `filed-document` | A Form 990 or schedule, audited financial statements, an SEC filing or a court filing, read first-hand | "The sponsor's FY2024 return reports…"; "The audited statements disclose…", with entity, period and line | "The sponsor spent X on DAF operations" where the return gives a whole-organisation figure; a filed figure is what the filer reported, on the filer's own classification |
| `first-party-documentation` | A sponsor's or vendor's own published terms, policies, pages or product documentation | "The published terms state…"; "The vendor's documentation describes…", with the date read | "The product does…", "sponsors do…": documentation shows what is said to be offered or required, not what happens in use |
| `vendor-claim` | A party's marketing statement or self-reported figure with no other evidence | "X states that…", "X reports…"; never adopted in the report's own voice | A fact, a market size, a customer count or a performance figure stated without attribution |
| `computed-from-public-data` | The research's own calculation on filed or public datasets | "The research computes… from <dataset>, covering <n> returns for <period>", with numerator, denominator and coverage | "Measured", "the actual rate", or an industry total where the dataset is a sample or a floor |
| `web-observation` | The research's first-hand observation of a public page, certificate record or similar, on a stated date | "On <date> the public page showed…"; "A scan of <n> pages on <date> found…" | A statement about what a logged-in user sees, about a relationship behind the page, or about any date other than the date read |
| `secondary-report` | Press, academic or trade reporting of something the research did not read first-hand | "<Publication> reported in <year> that…" | The underlying fact in the report's own voice; a second citation of the same original report is not a second source |
| `model-estimate` | The output of a model whose inputs were not measured | "The <named> model gives… at <stated inputs>" marked [S], with the range and the inputs that drive it | "Costs", "saves", "would save", "break-even is": model outputs are conditional on assumptions and are never forecasts or measurements |
| `desk-legal-reading` | The research's own interpretation of how law applies | "On the research's reading of <provision>…"; "No rule read requires…" | "The law requires…", "is lawful", "is not money transmission": the reading is not legal advice and has not been reviewed by a lawyer |
| `editorial` | Navigation, convention, or a summary of other items | A summary that carries the weakest class and strength among the items it summarises | A new claim |

Four distinctions run through the table and are the ones most often blurred.

**Documented fact and vendor claim.** A fact is documented when a filing, an audited statement, a statute or a regulator's publication states it. A sponsor's or vendor's statement about itself is a claim, even when it is precise and plausible, and even when the party is the only one that could know. The same organisation can be the source of both: its Form 990 is a filed document; its website is first-party documentation or a vendor claim. A claim repeated by the press is still that party's claim.

**Measured and modelled.** No operating cost in the research is measured. Filed costs are accounting figures for a whole organisation over a fiscal year, on the filer's own allocation between programme, management and fundraising. Every unit cost in the research (cost per grant, per account, per review, per dollar of DAF assets) is either an allocation of a whole-organisation figure by a rule the research chose, or the output of a model. Handling times, exception rates, re-verification frequency and error rates are assumptions or screens of public filings. The words "measured", "observed cost" and "actual cost" are not used for any of them. The term for the Schedule I screen is "review-need proxy": it counts recipients of a kind that might need review, not reviews that took place.

**Product documentation and product testing.** No product, prototype or live system was tested. The research had no authenticated access to any sponsor or vendor system. What the report says about a product comes from its documentation, its marketing, public pages and, in a few cases, public code or interface responses; this shows what a product is said to do. The research ran two experiments on public filed data that test matching methods on Schedule I lines (`research/ai-native-daf-enterprise/charity-vetting-ai/README.md`); these are `computed-from-public-data` results about a method on public data, not tests of any product, and are worded so.

**Firsthand observation and secondary reporting.** An observation is first-hand only if the research read the original: the return, the page, the statute, the court filing. A press article, a trade summary or an academic paper describing something is secondary reporting of that thing, however reliable the publication. Where the research cites a summary of a legal text it did not read, the item is `secondary-report` and says so (GAP-034). First-hand observation by the research is observation of documents and public pages; it is never observation of people or operations.

## 3. What does not exist and is not to be implied

Four kinds of evidence are absent from the whole research. A writer does not imply any of them by word choice ("sponsors told us", "in practice", "tests show", "experts agree", "validated"), by passive constructions that hide the source ("it was found that sponsors typically…"), or by presenting a persona, a scenario or a model run as if it were an account of real behaviour.

| Absent | What stands in its place | Standard sentence |
|---|---|---|
| **Interviews.** No sponsor, administrator, vendor, adviser, donor, charity, auditor or regulator was interviewed or contacted (GAP-001, GAP-015, GAP-027). | Public statements, published terms, filings, and inference from them | "No one was interviewed for this research. Statements about why organisations act as they do are inferences from public documents." |
| **Operating measurements.** No sponsor's or administrator's operating data was obtained: no handling times, routing data, exception or error rates, re-verification frequency, or cost by activity (GAP-002, GAP-013, GAP-033). | Whole-organisation filed costs; the review-need proxy; published service statements; model assumptions | "This figure is not measured. It is <an allocation of the sponsor's whole-organisation filed cost by <rule> / the output of the <named> model at <inputs> / a screen of Schedule I recipients>." |
| **Product evaluations.** No product, prototype or live system was tested, and none was accessed with a login (GAP-030, GAP-026). | Product documentation, marketing, public pages; models of automation | "No product was tested. This describes what <party>'s published documentation says the product does, as read on <date>." For economics: "Every figure for the cost or saving of automation is model output from assumed inputs." |
| **External expert review.** No person outside the research programme, and no subject expert, has reviewed the research, the outline or the legal readings. All checking was by AI agents of one model family (GAP-004). | Re-checks within the research programme | "This was re-checked within the research programme. It has not been reviewed by anyone outside it." For law: "This is the research's desk reading of <provision>. It is not legal advice and no lawyer has reviewed it." |

Two further standing statements follow from owner decisions of 2026-12-10 and from the research rules:

- Named organisations have not been asked to comment and have not been offered a right of reply. No outreach takes place without the owner's explicit authorisation. The sentence is: "This statement is drawn from <public record> as read on <date>. <Organisation> has not been asked to comment."
- Independent human review is desirable and has not been commissioned; it is not a condition of publication. The report does not say or imply that review is pending, planned or under way unless the owner has confirmed it.

A model-family re-check is never described as "independent", "verified", "confirmed" or "validated". AI analysis is never described as a substitute for legal advice.

## 4. Corroboration

Evidence strength rises only with independent sources. The following are **not** independent corroboration and do not raise the strength of a claim, however many of them there are.

| Not corroboration | Why |
|---|---|
| A restatement: a later research document repeating an earlier finding (the `restates` field; 459 finding records at the baseline) | One piece of evidence cited twice |
| A synthesis, index or summary document | It reorganises findings; it reads no new source |
| A re-check, re-read or re-computation by an agent of the same model family | The same reader can repeat the same misreading. A re-check can lower strength or correct a figure; it cannot raise strength |
| A model that takes the finding as an input and returns a consistent output | Simulations restate their parameters |
| Two documents that cite the same original source | One source |
| Press or trade reports that trace to one press release, one report or one vendor statement | One source, relayed |
| A vendor claim repeated by its customer, partner or investor | The parties are not independent of each other |
| Agreement between research documents produced for the commissioning party | Common provenance and common assumptions |

A re-check within the programme that reaches the same figure may be reported as such ("re-computed within the research programme, same result") in the validation history. It is recorded as context in the traceability data, not as support.

What **does** count as a second source: a different originating party, with its own access to the fact, read first-hand. For example:

- the counterparty's filing for the same transaction (a grant on the grantor's Schedule I and the same amount in the recipient's return or audited statements);
- an audited financial statement and the Form 990 for the same entity and year, where the figure is separately stated (they share an origin in the entity's books, so this corroborates the reported figure, not its correctness);
- a regulator's dataset or a court record and the party's own filing;
- a lender's SEC filing naming a borrower and the borrower's own disclosure;
- two sponsors' or vendors' separately published documents describing the same arrangement from each side;
- an academic or official dataset built from different underlying records than the research's own harvest.

Two rules of thumb. First, ask where each source got the fact: if both got it from the same place, there is one source. Second, an absence is not corroborated by a second failure to find; "none found" is strengthened only by widening the scope read, and the scope is stated.

## 5. The critical gaps: what compensates and what does not

The gap register is [`canonical/gaps.json`](../canonical/gaps.json), rendered in [research gaps](../planning/research-gaps.md). The table covers the nine gaps classed critical at the baseline. Public filings and datasets compensate in part for some of them; the table states where they stop. "Would change" names the outline items most exposed. Proposed revisions to GAP-004, GAP-016 and GAP-031 following the owner decisions of 2026-12-10 are noted in the rows concerned; the gap register governs their current class and text.

| Gap | Missing evidence | Partial compensation from public sources | What remains unknowable from desk research | What would change the conclusion |
|---|---|---|---|---|
| GAP-001 | Interviews with any market participant | Comment-letter indexes for the 2023 and 2026 dockets; dated switch and exit events with any published reason (`research/competitive-displacement/data/evidence/trackC-switches.csv`, `data/mission-2026-11-14/tier-b-daf-exit-reasons.csv`); public complaint corpora. These show what organisations said publicly and what they did | Why sponsors stay or leave; what buyers value; how staff work | Win/loss accounts attributing the recorded switches to price or service would revise DAF-03.07.04 and DAF-10.04; buyer evidence would move DAF-09.06.01 and DAF-11.03.02 out of hypothesis, in either direction |
| GAP-002 | Measured operating data | Form 990 Part IX functional expenses and staff counts (`data/mission-2026-11-14/sponsor-cost-structure.csv`); Schedule I recipient-type screens (`data/mission-2026-11-14/exception-proxy-refined-2026-11-19.csv`); published service statements; obtainable: IRS Business Master File and auto-revocation list for the rate at which recipients' status changes, IRS Data Book examination counts. These bound whole-organisation cost per grant and the number of recipients that might need review | Handling time, routing, re-check frequency, error rates, and how filed cost divides between DAF and other work | Small or change-driven measured review effort removes the candidate diagnosis DAF-10.05 and the basis of DAF-11.01.01; large calendar-driven effort could promote it. Measured times replace the modelled minutes behind DAF-04.04.03, DAF-07.03.03 and DAF-10.07.03 |
| GAP-003 | Executed contracts, price lists, a second source for the largest inferred vendor relationship | Part VII-B contractor payments (`data/mission-2026-11-14/form990-contractors-harvest-full.csv`); audited related-party payments for one sponsor (`data/rcf-ren-audited-admin-payments-2020-2024.csv`); published template agreements (`data/ren-public-contract-clauses-2026.csv`); hosting observations; obtainable: later Part VII-B, Schedule R, state registration filings that attach service contracts | Price basis and scope of service; relationships below the Part VII-B threshold or outside the five listed payees; whether a hosted programme is administered by the host | A filed line or audit note showing administration (not only hosting) of the largest national programme moves the hosting-only tier into the evidenced share in DAF-03.05.02 and strengthens DAF-10.06; evidence of self-administration caps the share at the lower tiers |
| GAP-004 | Review by anyone outside the programme | Reproducibility only: filed-data figures carry return identifiers and can be recomputed by any reader; itemised corrections to a published dataset (`data/mission-2026-11-14/dafrc-corrections-itemized.csv`). This is not review. Proposed: class significant, review desirable and subject to owner confirmation, disclosure unchanged in force | Whether interpretive, legal and model-design judgements would survive expert scrutiny | A failed independent recomputation changes DAF-03.01 and DAF-10.02; a practitioner's contradiction changes DAF-04.04.02; either way DAF-AP.03.01 and DAF-12.02.01 are restated |
| GAP-005 | Clearance of material read from hosts whose access rules disallow automated agents | Substitution: re-base a finding on a filing or other permitted source that states the same fact. Fetch logs are held (`data/mission-2026-11-14/owner-fetch-targets-2026-11-20.csv`, `data/terms-snapshots/manifest.csv`) | Nothing about the industry; the question is provenance. Filings do not reproduce terms or page content, so findings that quote those have no substitute | Affects what may be published, not what is true: items in DAF-03.05.02, DAF-05.04.02 and DAF-06.02.02 that cannot be re-based lose support |
| GAP-006 | An inventory of personal names in the repository | None: only a name inventory answers this | Not applicable | No conclusion changes; DAF-02.04.02 and DAF-08.06.03 would cite aggregates and DAF-AP.04.02 would state the redaction |
| GAP-016 | Authoritative resolution of open legal questions | Primary text only: statute, regulations, IRS notices and rulings, state statutes, court opinions (`data/mission-2026-11-14/state-daf-law-50-state-check-2026-11-19.csv`). Proposed: retitled as the research's own desk readings, class significant, each claim handled through the publication risk register; counsel review is not a requirement | How a rule applies to a party's facts; how a regulator or court would decide an untested question | A ruling that shared payment infrastructure is money transmission changes DAF-05.04.02 and DAF-08.03.04; a ruling that a control treated as policy is required changes DAF-10.08.02 and DAF-11.01.01 |
| GAP-030 | A test of any product or prototype | At the margin: the research's two method experiments on public Schedule I lines (`data/charity-vetting-ai/resolution-eval-sample.csv`); field studies from other sectors (`data/mission-2026-11-14/ai-calibration-evidence-2026-11-19.csv`); product documentation | What any automated DAF operation saves and at what error rate on real grants. No filing reports this | A measured pilot near the modelled savings lets DAF-06.06.01 and DAF-07.05.03 cite a measurement and supports DAF-11.04.01; small savings or a material error rate removes the basis of DAF-11.04.02 |
| GAP-031 | A right of reply for named organisations | The organisations' own public filings, state registrations, court dockets and regulator releases, against which each statement can be checked (`data/mission-2026-11-14/state-registration-2026-11-20.csv`, `data/mission-2026-11-14/daf-litigation-2026-11-20.csv`). Proposed: class kept, closed by a recorded disposition per claim in the publication risk register; outreach only with owner authorisation | Whether the record is current and complete; whether an inference from it is fair; what the organisation would say | A correction or later filing changes the affected items in DAF-03.05.02, DAF-03.06.02, DAF-08.07.01 and the profiles in DAF-AP.05.01 |

The remaining gaps, with the same four fields, are in the gap register. Three patterns recur in them:

1. **Filings compensate for scale and incidence, not for practice.** Schedule I shows how many grants go to supporting organisations or foreign recipients; Schedule M shows how many non-cash gifts arrived; Part IX shows what the organisation spent. None shows the steps taken, the time they took or the errors made (GAP-012, GAP-013, GAP-033, GAP-035).
2. **Some "gaps" are public documents not yet read.** The proposed-regulation text, the comment letters, the unread sponsor terms and later filings are obtainable; nothing substitutes for reading them and the gap closes when they are read by a permitted route (GAP-007, GAP-008, GAP-017, GAP-025, GAP-034).
3. **Nothing public compensates for motive, demand or product behaviour.** Current spend is not willingness to buy; documentation is not behaviour; a published reason for a switch is the party's public account (GAP-001, GAP-015, GAP-026, GAP-027, GAP-030).

## 6. How the method is enforced, and what enforcement does not show

Four controls apply to the outline and to drafts. Each is a control on wording and traceability. None is evidence that a claim is correct: a claim can pass every one of them and be wrong, because the controls check that a sentence is tied to a finding and worded within that finding's class, not that the finding is true.

| Control | What it does | What it does not show |
|---|---|---|
| **Governing finding per argument** (`report/canonical/governing/`) | Each argument names the one finding that fixes its figure or statement, with unit, year and denominator, its `evidence_basis` class, and what evidence would change it. A writer takes the figure from the governing finding, not from whichever research document comes to hand, so superseded figures are not carried into drafts (GAP-009) | That the governing finding is right. Choosing which finding governs is an editorial judgement made within the research programme |
| **Strength ceiling from independent supporting documents** | An item's evidence strength cannot exceed what its independent supporting documents allow. Restatements, syntheses, same-family re-checks and internal-process documents are excluded from the count (section 4), and a summary carries the strength of the weakest item it summarises | That the supporting documents are in fact independent of each other in origin: the count works on what the inventory records, and two documents can rest on one source without the inventory showing it. A ceiling limits overstatement; it does not measure truth |
| **Draft claim markers** `[[DAF-… | R-…]]` | Every factual sentence in a draft carries a marker naming the outline argument it serves and the finding it rests on. A sentence without a marker, or with a marker whose finding is not traced to that argument, is flagged, so each sentence can be checked against its source | That the sentence says what the finding says. The marker shows a link exists; whether the wording stays within the finding and its class is checked by reading |
| **Publication risk register** (`report/canonical/publication-risks.json`) | Each claim that could harm or mislead (statements about named organisations, regulatory interpretations, competitive and product claims, model limits, source-use and privacy questions) is recorded with supporting and contrary findings, potential harm, mitigation, residual risk and a disposition, from publish-as-written to exclude-from-public-edition | That a claim is legally safe. The register is the research programme's own assessment. It is not legal advice and is not a substitute for it. "Offer right of reply" is a disposition that needs the owner's authorisation before any outreach |

The generator's `check` command enforces the mechanical parts (identifiers, traces, classes, stale files). A passing check means the files are consistent with each other. It is reported as "the consistency check passes", never as verification of the research.

All four controls, the outline and its reviews were produced within the research programme by AI agents of one model family (GAP-004). They reduce one class of error, wording that outruns its source. They do not supply the evidence listed in section 3.
