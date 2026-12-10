# Architecture decision record

**Decision:** adopt a hybrid structure of twelve parts plus appendices: a systems opening, conventionally separable reference parts, and one diagnostic part that carries the cross-cutting argument. **Date:** 2026-12-10. **Decided by:** lead editor, on the evaluation in [alternative structures](alternative-structures.md) and the reconciled reviews in [review reconciliation](../reviews/review-reconciliation.md). Owner approval was not required for the architecture: the choice was resolvable by evidence coverage and review. Owner approval does not clear third-party access rules or personal data; see the conditions for a public edition in [publication readiness](../planning/publication-readiness.md).

As built, the outline has 13 top-level items (twelve parts plus the appendices), 84 chapters, 229 sections and 545 analytical arguments; see the [master outline](../outline/master-outline.md).

## Selected structure

| Part | Title | Role in the argument | Main borrowing |
|---|---|---|---|
| 1 | Executive intelligence | What the evidence supports, contradicts and cannot establish | B |
| 2 | The DAF system: roles, flows and what the numbers count | The role map and the corrected headline statistics | C |
| 3 | Market structure and competition | Who holds assets, who runs the infrastructure, who owns it, who enters and exits | A |
| 4 | Operating a donor-advised fund | The lifecycle, with law, contract and habit separated | A, C |
| 5 | The grant side: charity information, payment and the recipient | Eligibility data, rails, donor information and what recipients bear | C |
| 6 | Technology, data and artificial intelligence | What is built, what is closed, what AI changes | A |
| 7 | Economics of sponsorship and administration | Fee layers, cost structure, scale and break-even | A |
| 8 | Regulation, governance and risk | The rules, the vacuum, the controls and the failures | A |
| 9 | Donors, advisers and institutions | The demand side and the distribution channel | A |
| 10 | Structural weaknesses: a diagnosis | Four diagnoses built on observed outcomes (DAF-10.02, DAF-10.03, DAF-10.04, DAF-10.06), each with origins and control points, and two candidate diagnoses that do not meet the observed-outcome test (DAF-10.05, DAF-10.07) | B |
| 11 | Opportunities and market entry | What each participant could do, and what entry requires | B |
| 12 | Outlook, conclusions and what would change them | Scenarios, indicators, implications, reconsideration criteria | A, B |
| AP | Appendices | Method, glossary, profiles, data, models, registers | — |

## Changes from the preliminary thirteen-part architecture

| Preliminary item | Decision | Reason from the evidence |
|---|---|---|
| Part II "History and evolution" as a section among eight | Reduced to one short chapter plus a timeline exhibit and appendix | Three inventoried documents are tagged to history; the usable material is a technology and competitive timeline, not a narrative history |
| Part II "Industry size and growth" before roles | Reordered: roles and flows first, then the numbers | The research's central correction is that each headline counts something other than what readers assume; the role map must come first |
| Part V "Charity information and intelligence" | Broadened to the whole grant side, including payment rails and the recipient's experience | Recipient-side, payment-rail and donor-information research is among the strongest and most original in the repository and had no part of its own |
| Part V "Fraud and risk identification" | Split: grant-side fraud and loss stays in Part 5 (DAF-05.07); the risk register and sponsor-side failures sit in Part 8 (DAF-08.07) | The evidence divides into payment and payee fraud on the grant path, and sponsor or operator failures. Mapping showed the first belongs with the grant process it describes |
| Part VI "Software development economics", "Technology modernization" | Software economics moved to Part 7; modernization folded into the announced-versus-delivered record | The software-cost evidence is modelled for one venture; it belongs with the economics and must be labelled |
| Part VI "Identity and access management" | Removed as a section; covered inside integration and data rights | No industry evidence beyond contractual access terms; the rest is product design |
| Part VII "Cost per contribution", "Cost per grant" as sections | Combined into one section on unit economics with the evidence boundary stated | Only modelled figures exist; no sponsor publishes unit costs |
| Part VIII "Cybersecurity", "Data privacy", "Business continuity" as separate sections | DAF-06.04 covers published assurance statements; privacy, breach history and continuity are a registered gap and are pointed to from DAF-08.07 | Public evidence is limited to SOC-report availability, incidents and terms; no testing was done |
| Part IX "Donor behavior", "Accessibility", "Customer complaints" | Kept, with complaints explicitly bounded | The complaints corpus is not a prevalence sample and cannot rank sponsors |
| Part X "Structural weaknesses" | Kept as a diagnostic part, rebuilt around four diagnoses and two candidate diagnoses that do not meet the observed-outcome test (DAF-10.05, DAF-10.07) | Follows the EDF requirement that diagnosis starts from observed outcomes |
| Parts XII and XIII | Merged | Scenario evidence is thin and model-based; conclusions and reconsideration criteria read better beside the scenarios than after them |
| (absent) | Added: international comparators (Canada, Australia) inside Part 8 (DAF-08.06.01) | The repository holds original comparative work. It bears on regulatory design more than on the description of the U.S. system |
| (absent) | Added: community foundations, faith and affinity sponsors, corporate and workplace programmes, and the long tail as named segments in Part 3 | Each has a distinct evidence base and distinct economics |
| (absent) | Added: a labelled entrant case study in Part 11 and an appendix for the venture's models | Keeps the owner's venture analysis in labelled places; research built for the commissioning party also supplies evidence elsewhere, and the affected chapters say so (see "Changes after independent review") |

## Why this structure is superior

1. **Evidence coverage.** Every inventoried topic has a home in the main text or an appendix; Alternative B would have pushed descriptive research that serves no named problem into appendices.
2. **Argument without advocacy.** The diagnosis is concentrated in Part 10, where each of the four diagnoses is built from findings already presented neutrally in Parts 2–9; the two candidates that rest mainly on models are reported as hypotheses. A sponsor can read the descriptive parts without accepting the diagnosis.
3. **Parallel production.** Parts 3–9 draw on mostly distinct research clusters and depend only on Part 2's definitions and figures. Parts 10–12 and Part 1 are written last; Part 1 and DAF-12.02 are dependent summaries of the items they cite.
4. **Non-linear reading.** Conventional part titles make the contents page navigable; each part opens with its own findings box.
5. **Differentiation.** The opening (roles before numbers), the grant-side part and the diagnostic part have no counterpart in the annual statistical reports.
6. **Maintainability.** New filings update Parts 2, 3 and 7; new rules update Part 8; neither forces a restructure.

## Trade-offs that remain

- **Redundancy.** Cross-cutting mechanisms appear twice: once as evidence in a reference part, once as diagnosis in Part 10. The rule is that Parts 2–9 state findings and Part 10 states causes; Part 10 cites, and does not repeat, the numbers.
- **Length.** The full report is long (see the [master outline](../outline/master-outline.md) for the estimate). The publication strategy in [publication readiness](../planning/publication-readiness.md) addresses this by splitting an executive report from the reference volume.
- **Economics is model-heavy.** Part 7 combines filed financial evidence with modelled operating economics. The two are kept in separate chapters and the models are labelled.
- **The demand side is the thinnest part.** Part 9 rests on brochures, filings, tax rules and a non-representative complaints corpus; no donor or adviser was interviewed. It is kept because institutions and advisers need it, with its limits stated at the top.
- **The diagnosis is the lead editor's synthesis.** Part 10's origin networks are inferences across documents, recorded individually in the [cross-disciplinary synthesis](../reviews/cross-disciplinary-synthesis.md) with competing explanations.

## Changes after independent review

The independent review round changed the built outline in five ways. The findings and their dispositions are in the [review reconciliation](../reviews/review-reconciliation.md).

- **Part 10 cut to four diagnoses.** DAF-10.02, DAF-10.03, DAF-10.04 and DAF-10.06 are each opened on an outcome observed in filings or published documents. Two candidates, DAF-10.05 (review effort against enforced risk) and DAF-10.07 (asset-based pricing against activity-based cost), do not meet the observed-outcome test and are demoted to hypotheses.
- **Venture-model provenance lines.** Chapters in which research built for the commissioning party supplies more than about half the supporting rows say so in their limitations, and figures from that research are worded as model output.
- **144 "fact" arguments reclassified.** Arguments classed as fact without an established-fact finding behind them were reclassed as observation, inference or estimate under the rules in the [editorial standards](editorial-standards.md).
- **Part 1 and DAF-12.02 made dependent summaries.** They restate items in the body, list them as dependencies and add no finding of their own.
- **Named-party statements flagged.** Items that make a specific statement about a named organisation carry a line pointing to their entry in the publication risk register, which records a per-claim disposition. (Round 1 required review by counsel; the owner decided on 2026-12-10 that external counsel review is not required for publication.)

## Identifier scheme

`DAF-PP[.CC[.SS[.AA]]]`: part, chapter, section, analytical argument. An identifier records where an item was first filed, not where it is printed: five chapters are printed in a different part from the one their identifier names (DAF-02.06 in Part 7; DAF-10.08 in Part 8; DAF-06.06, DAF-07.05 and DAF-11.04 in the appendices, each leaving a short pointer). The moves are recorded in `report/canonical/placements.json` with the review findings that asked for them; the generated outline shows reading order. Appendices use `DAF-AP`. Identifiers are stable: a removed item's identifier is retired, not reused. The canonical outline is `report/canonical/outline/*.json`; the Markdown and JSON outlines are generated from it.
