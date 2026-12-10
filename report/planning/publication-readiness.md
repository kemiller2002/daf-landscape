# Publication readiness and strategy

## Recommendation

Publish as **a comprehensive master report with a separately bound executive report**, backed by an online evidence base, and follow it with a small number of derivative briefs once the critical gaps are closed. Do not publish a public edition until the conditions under "Conditions for a public edition" are met; an internal or limited-circulation review edition can be produced from the present evidence.

| Component | Content | Length (words) | Audience |
|---|---|---|---|
| Executive report | Part 1, written last, with the four diagnoses and two candidate diagnoses in brief and the disclosure of what is not known | About 4,600 (DAF-01 as outlined: ten findings at 200 words each, evidence boundary, independence statement and six reader guides) | Executives, boards, journalists |
| Master report | Parts 2 to 12 | About 115,000 as outlined; see "Length" | Practitioners, analysts, researchers |
| Appendices | AP.01 to AP.09 | 20,000 to 25,000 plus tables | Specialists, reviewers |
| Evidence base | A redacted evidence export built from the registers in `report/evidence/` (condition 3 below) | Data | Anyone checking a claim |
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
| 8 Regulation, governance, risk | Strong on law and enforcement data | No counsel review |
| 9 Donors, advisers, institutions | Weakest part | No interviews or probability surveys |
| 10 Diagnosis | Four diagnoses on filed or published outcomes; two candidates reported as hypotheses | Origins unconfirmed by participants |
| 11 Opportunities and entry | Options follow from diagnosis; entry economics modelled | No demand evidence |
| 12 Outlook | Scenario reasoning | Thin by nature |

## Conditions for a public edition

A public edition must not be released until each **critical** gap in the [research gap register](research-gaps.md) is either closed or disclosed in the text in the registered wording, and in addition:

1. **Access clearance (GAP-005).** A host register lists every website read, its robots rule and terms on the date read, the route used and every finding that depends on it. Each such finding carries a provenance flag in the inventory. A flagged finding may be published only if (a) the site operator has given written permission, (b) the fact has been obtained again by a person through a route the site permits, or (c) it is removed. The owner's approval is a decision to proceed with research; it is not clearance, because the owner cannot waive a third party's access rules. The owner decision of 2026-11-20 is recorded as such and clears nothing.
2. **Personal data (GAP-006).** A personal-data inventory covers the whole repository. "Private individual" means any natural person who is not acting in a published organisational role: donors, advisers' clients, family members, complainants and litigants in a personal capacity. Their names are removed from every published dataset, passage and export. Officers, directors, trustees, employees and credential experts named in public filings or on an organisation's own site are named only where the public role is the point of the sentence, and the decision is recorded for each class. Public officials are named only in their official capacity.
3. **Redacted evidence export.** The public edition does not cite a pinned commit of the working repository, because withdrawn material and personal names remain in its history. Citations resolve to a separate redacted evidence export built for publication, containing only cleared sources and findings.
4. **Independent human review (GAP-004).** The Schedule I analyses, the economics part and the diagnoses are reviewed by qualified people independent of the research programme, and their comments are reconciled on the record. Re-checking within the research programme does not meet this condition.
5. **Research-based legal and publication risk assessment (GAP-016 and the named-party gap).** External counsel review is not required by owner decision of 2026-12-10. Check legal chapters, the applicability map and named-party statements against authoritative sources and the public record; assess confidentiality, defamation, copyright, privacy and regulatory interpretation. Qualify, narrow or exclude materially uncertain claims, record residual risk in the claim-level register, and disclose that counsel did not review the report. Desk interpretations remain labelled as inference. See [owner decision and remediation](../editorial/owner-publication-decision-2026-12-10.md).
6. **Right of reply.** Every organisation about which the report makes a specific adverse or inferential statement is given the statement in writing and a stated period to correct the factual record. The categories are: vendor share and client relationships, ownership and financing, contract terms, assurance status, regulatory or enforcement history, payment practices, collection of donor credentials, tax status and any legal characterisation. This requires the owner to lift, for these parties, the research rule that barred outreach; until that is done the items are cut to filed facts only or removed. Replies and resulting changes are recorded. This also partly closes GAP-003.
7. **Per-finding provenance.** Every finding from a package built for the commissioning party carries that provenance in the inventory, and every figure from such a package is worded as model output with its key inputs.
8. **Open contradictions settled or shown.** Each contradiction with status `open` in the [contradictory-evidence register](../evidence/contradictory-evidence.md) is resolved from the filed source or presented as unresolved.
9. **Security notice.** Where the research describes a weakness in an identifiable organisation's handling of credentials or access, the organisation is told before publication and the description is limited to what its own published documents show.

Conditions 1, 2, 3, 4, 6 and 9 need decisions or actions by the repository owner and/or third parties and cannot be completed by the editorial process alone. Sections that depend on flagged findings (GAP-005) are not drafted until condition 1 is met for them.

## What can proceed now

Drafting of Parts 2, 3, 5, 7 (fee and filings chapters) and 8 can begin from the present evidence. Parts 4, 6 and 9 can be drafted with their gaps stated, except sections that depend on findings flagged under GAP-005, which wait for condition 1. Parts 10 to 12 and Part 1 wait for the parts they depend on. The order is in the [production roadmap](production-roadmap.md).

## Commercial neutrality at publication

The commissioning interest is disclosed in Part 1. Venture analysis is concentrated in chapter DAF-11.04, the labelled model sections of Parts 6 and 7 and appendix AP.07, but analysis built for the commissioning party also supplies more than half the supporting evidence in chapters DAF-07.05, DAF-09.06, DAF-09.07, DAF-10.04, DAF-11.01 to DAF-11.03 and AP.06; each of those chapters says so in its limitations. By part, research produced for the commissioning party supplies about four-fifths of the supporting rows in Part 11, half in Part 7, a third in Parts 6 and 10 and a quarter in Parts 4, 5 and 9; DAF-01.01.03.01 states this and the affected chapters carry a provenance line. Two candidate diagnoses (DAF-10.05, DAF-10.07) rest mainly on such models and are reported as hypotheses. Several options in DAF-11.01 and control points in DAF-10.09 coincide with the commissioning party's strategy and are marked. The research's own packages disagree on what the commissioning party should do; the report records the disagreement and makes no recommendation on it.
