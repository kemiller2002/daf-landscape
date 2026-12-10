# Publication readiness and strategy

## Recommendation

Publish as **a comprehensive master report with a separately bound executive report**, backed by an online evidence base, and follow it with a small number of derivative briefs once the critical gaps are closed. Do not publish a public edition until the requirements under "Requirements for a public edition" are met; an internal or limited-circulation review edition can be produced from the present evidence.

| Component | Content | Length (words) | Audience |
|---|---|---|---|
| Executive report | Part 1, written last, with the four diagnoses and two candidate diagnoses in brief and the disclosure of what is not known | About 4,600 (DAF-01 as outlined: ten findings at 200 words each, evidence boundary, independence statement and six reader guides) | Executives, boards, journalists |
| Master report | Parts 2 to 12 | About 115,000 as outlined; see "Length" | Practitioners, analysts, researchers |
| Appendices | AP.01 to AP.09 | 20,000 to 25,000 plus tables | Specialists, reviewers |
| Evidence base | A redacted evidence export built from the registers in `report/evidence/` (requirement A5 below) | Data | Anyone checking a claim |
| Derivative briefs (later) | Grant side for nonprofits; economics for sponsors and community foundations; regulation and governance for policy readers; technology and AI for vendors | 4,000 to 6,000 each | Named audiences |

## Why this form and not the alternatives

| Option | Assessment |
|---|---|
| Single flagship report | The material exceeds what one bound document can carry without losing the reference value of Parts 3 to 9. |
| Executive report plus technical volumes | Close to the recommendation; rejected in its pure form because separate volumes would break the argument that runs from Part 2 to Part 10. |
| Modular research library | Fits how the research was produced, but gives no reader the cross-cutting diagnosis, which is the report's main contribution. |
| Audience-specific editions | Useful as derivatives; as the primary form they would multiply the sources of truth. |
| Recommended: master report, executive report, evidence base, later briefs | One argument, one evidence base, several entry points. The parts are written so that each can later be excerpted as a brief without rewriting. |

## Length

The outline's working estimates sum to the figure shown in the [master outline](../outline/master-outline.md). They are ceilings for planning, not targets. The lead editor expects the drafted main text to settle 15% to 25% below the sum once overlapping material in Parts 4, 5 and 10 is consolidated. Chapters marked `needs-research` should be written short and honest rather than padded.

## Readiness by part

Readiness of each chapter is in the [chapter production queue](chapter-production-queue.md); evidence coverage is in the [coverage report](../validation/coverage-report.md). In summary:

| Part | Evidence base | Main limitation |
|---|---|---|
| 2 The DAF system | Strong: filings, corrected datasets | History thin |
| 3 Market structure | Strong on sponsors; tiered on vendors | Vendor share is a floor with an unconfirmed largest component |
| 4 Operating a DAF | Mixed: strong on policy and payment rules; weak on onboarding, intake, accounting | No observed operations |
| 5 Grant side | Strong on charity data and recipient analysis; vendor-sourced on recipient experience | No neutral nonprofit evidence |
| 6 Technology, data, AI | Strong on terms and absence findings; AI economics modelled | Half of top-twenty terms unread; compliance clearance pending |
| 7 Economics | Strong on fees and filed finances; modelled on cost to serve | No time study, contract or price list |
| 8 Regulation, governance, risk | Strong on law and enforcement data | Desk readings of law; no review by a lawyer (not required for publication; stated in the text) |
| 9 Donors, advisers, institutions | Weakest part | No interviews or probability surveys |
| 10 Diagnosis | Four diagnoses on filed or published outcomes; two candidates reported as hypotheses | Origins unconfirmed by participants |
| 11 Opportunities and entry | Options follow from diagnosis; entry economics modelled | No demand evidence |
| 12 Outlook | Scenario reasoning | Thin by nature |

## Requirements for a public edition

On 2026-12-10 the repository owner decided that review by external legal counsel is not required for publication, that review by independent human experts is desirable and subject to owner confirmation, and that no organisation is contacted without the owner's explicit authorisation. The nine conditions formerly listed here are replaced by the requirements below. Their reasoning is in the [assurance decision](assurance-decision.md); the tests applied to each claim are in the [publication assurance process](publication-assurance.md).

The process is research-based editorial risk management. It is not legal advice, and AI-assisted analysis does not substitute for professional legal advice. Meeting these requirements shows that the process was applied; it does not show that the report is correct and it is not legal clearance.

### A. Requirements the editorial process can meet alone

1. **Disclosure of critical gaps.** Each critical gap in the [research gap register](research-gaps.md) is closed or disclosed in the text in its registered wording.
2. **Risk register and per-claim procedure.** Every claim that names or identifies an organisation or person, states or applies law, compares organisations or products, describes a product, rests on a model, rests on a flagged host or on evidence built for the commissioning party, reproduces third-party material, or has contrary evidence, is entered in the publication risk register (`report/canonical/publication-risks.json`) and given one of six dispositions: publish as written, publish with qualification, rewrite, seek additional evidence, offer right of reply, exclude from the public edition. A claim is published only in the form its disposition allows.
3. **Named organisations.** An organisation is named only for what a cited primary record, read first-hand and dated, shows. No motive is imputed and no unresolved legal conclusion is applied to a named organisation. Each such statement says that the organisation has not been asked to comment.
4. **Personal data (GAP-006).** "Private individual" means any natural person not acting in a published organisational role: donors, donor-advisers, advisers' clients, family members, complainants and litigants in a personal capacity. No private individual is named or identifiable in any published passage, dataset, exhibit, file name, URL or export row, even where a public record names them. Officers, directors, trustees, employees and credentialled experts are named only where the public role is the point of the sentence; public officials only in their official capacity. The decision for each class is recorded. The inventory covers what is published; it extends to the whole working repository only if that repository is itself to be made public.
5. **Evidence base.** The public edition does not cite or link the working repository or any commit of it, because withdrawn material and personal names remain in its history. Citations resolve to original sources or to an export built from cleared fields, which carries contrary as well as supporting findings and no stored copies of third-party pages.
6. **Access (GAP-005).** A host register lists every website read, its robots rule and terms on the date read, the route used and every finding that depends on it; each such finding carries a provenance flag. No published claim rests on a flagged finding: it is supported by a substitute source obtained by a permitted route, or it is excluded. Nothing obtained from behind a login or technical barrier is published. The owner decision of 2026-11-20 was a decision to proceed with research; it does not alter any site's rules.
7. **Provenance and conflict disclosure.** Every finding from a package built for the commissioning party carries that provenance; every figure from such a package is worded as model output with its key inputs; the commissioning interest is disclosed in Part 1 and in each affected chapter in a form that travels with excerpts.
8. **Contradictions.** Each contradiction with status `open` in the [contradictory-evidence register](../evidence/contradictory-evidence.md) that bears on a published claim is re-read at source with the result recorded, or both sides are shown as unresolved.
9. **Calculations.** Each published figure computed by the research has a re-computation entry in `report/canonical/calculations.json`. A figure that is not reproducible from its stated inputs is not published as a figure.
10. **Legal readings (GAP-016).** A statement of law says no more than the cited text, or is labelled as the research's desk reading. The legal chapters state that no lawyer has reviewed them, that they are not legal advice, and the date on which the status of proposed rules was last checked.
11. **Models (GAP-030).** Model outputs are labelled, list measured and assumed inputs, give ranges and are not stated about named organisations.
12. **Wording of assurance (GAP-004).** All checking is described as re-checking within the research programme by AI agents of one model family. No re-check raises an evidence rating. Summaries, titles and exhibits inherit the strictest disposition and the weakest strength of what they summarise.
13. **Security-relevant descriptions.** A description of how an identifiable organisation handles credentials or access is limited to what its own published documents state.

### B. Items that need owner authorisation or an owner decision

1. **Any contact with an organisation.** This covers a right of reply for claims that carry that disposition (GAP-031), a request to a site operator for permission, and a security notice. A right of reply is a disposition available for particular claims, not a gate on the edition. Until contact is authorised, the fallback applies: the claim is rewritten to the recorded fact or excluded.
2. **Re-reading by a person** of a fact on a host whose rules disallow automated reading, and any decision to treat robots-only cases differently from the default in requirement A6.
3. **A corrections route.** A named contact point and a public correction log are in place at release.
4. **Facts about the publication that change which rules bear:** which entity publishes; whether the report or excerpts will be used in marketing, fundraising or any offering; whether it will be distributed outside the United States.
5. **Release.** The owner reads the residual-risk entries in the risk register, including what is not established without counsel review, and records the decision to release.

### C. Desirable

**Independent human review (GAP-004)** — desirable, subject to owner confirmation. The minimum useful form is a sample of risk-register claims checked against their sources by a person outside the research programme, with the result recorded; the fuller form is subject-expert review of the Schedule I analyses, the economics part, the diagnoses and the legal readings. Re-checking within the research programme is not a substitute and is not described as one.

### Not required

**External legal counsel review** is not required for publication (owner decision, 2026-12-10). The assurance decision records what is not established without it and the signals on which the owner may wish to look at the question again.

Requirements in group A can be met by the editorial process. Sections that depend on findings flagged under GAP-005 may be drafted from substitute sources; a section with no substitute is drafted without the flagged material.

## What can proceed now

Drafting of Parts 2, 3, 5, 7 (fee and filings chapters) and 8 can begin from the present evidence. Parts 4, 6 and 9 can be drafted with their gaps stated, except sections that depend on findings flagged under GAP-005, which are drafted from substitute sources or without the flagged material (requirement A6). Parts 10 to 12 and Part 1 wait for the parts they depend on. The order is in the [production roadmap](production-roadmap.md).

## Commercial neutrality at publication

The commissioning interest is disclosed in Part 1. Venture analysis is concentrated in chapter DAF-11.04, the labelled model sections of Parts 6 and 7 and appendix AP.07, but analysis built for the commissioning party also supplies more than half the supporting evidence in chapters DAF-07.05, DAF-09.06, DAF-09.07, DAF-10.04, DAF-11.01 to DAF-11.03 and AP.06; each of those chapters says so in its limitations. By part, research produced for the commissioning party supplies about four-fifths of the supporting rows in Part 11, half in Part 7, a third in Parts 6 and 10 and a quarter in Parts 4, 5 and 9; DAF-01.01.03.01 states this and the affected chapters carry a provenance line. Two candidate diagnoses (DAF-10.05, DAF-10.07) rest mainly on such models and are reported as hypotheses. Several options in DAF-11.01 and control points in DAF-10.09 coincide with the commissioning party's strategy and are marked. The research's own packages disagree on what the commissioning party should do; the report records the disagreement and makes no recommendation on it.
