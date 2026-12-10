# Assurance decision: which activities bear on publication, and why

This document applies the Clarity framework and the Echelon Diagnostic Framework (EDF) to the publication decisions themselves. It asks, for each candidate assurance activity, what it would actually change, and ends with the list of publication requirements that replaces the nine conditions formerly in [publication-readiness.md](publication-readiness.md). The per-claim process it relies on is in [publication-assurance.md](publication-assurance.md).

It is editorial risk management based on desk research. It is not legal advice, and AI-assisted analysis does not substitute for professional legal advice. It was written within the research programme by an AI agent of the same model family that produced the research; it is not an independent assessment.

## Frameworks as read

- **Clarity**, from `/home/user/clarity-framework` at commit `200a9eb`: `rules.md` (mechanism first; signals before moves; incentives over intent; bounded truth; trade-offs are mandatory; systems over heroes), `decision-posture-model.md` (posture from impact if wrong and correctability: Fast, Experimental, Guardrail, Strategic; "certainty proportional to the cost of being wrong"), `decision-record.md`, `decison-loop.md` and `docs/reconsideration-criteria.md` (conditions plus a named monitor).
- **EDF**, from `/home/user/kemiller2002/echelon-diagnostic-framework` at commit `2ec513e`: `docs/edf/specification.md` (v0.3 sequence: system context, outcome, manifestations, origin network, propagation, evidence, control points, ranking, diagnostic sufficiency) and `docs/framework-engineering/claim-and-confidence-policy.md` (v1.0), which keeps structural conformity, semantic agreement, factual correctness, reproducibility, incremental value and utility separate and states that "evidence for an earlier item does not establish a later item".

## Rules applied

1. **Compliance with a process is not proof that a conclusion is correct.** In the terms of the EDF policy, completing a check is structural conformity; it does not establish factual correctness. Each activity below is therefore judged by its mechanism: what error or harm it can detect or prevent, and by what means.
2. **Further review rounds by the same model family add little independent assurance.** They share training, framing and blind spots with the original work. They can catch slips (transcription, arithmetic, inconsistency between files). They cannot be counted as a second opinion and they do not raise any evidence rating, strength or confidence label.
3. **Per-claim treatment is preferred to blanket gates.** A gate that holds the whole edition for the sake of a few claims delays everything and is satisfied by a signature. A per-claim rule narrows or removes the claims that carry the risk and lets the rest proceed.
4. **Owner decisions of 2026-12-10 are in force.** Counsel review is not required. Independent human review is desirable, subject to owner confirmation. No organisation is contacted without the owner's explicit authorisation.

## Decision record (Clarity)

- **Decision.** Which assurance activities must be complete before a public edition is released, which apply only to particular claims, which are desirable, and which are not adopted.
- **Owner.** The repository owner. The editorial process proposes; the owner commits and accepts the residual risk recorded in the publication risk register.
- **Posture.** Publication is not one decision with one posture. A correction notice can repair a wrong aggregate figure at low cost, so most of the report is highly correctable. Three kinds of content are not: a false or unfair statement about an identifiable organisation (the harm lands on someone else and a correction does not fully undo it); personal data about a private individual (once released it cannot be recalled); and a legal reading a reader acts on. Those are **Guardrail** matters: the control is a boundary applied in advance. The remaining content is **Fast** or **Experimental**: publish, label, watch for correction signals. This is the Clarity reason for per-claim treatment: one posture for the whole edition would apply either too much rigour to the correctable content or too little to the rest.
- **Constraints.** No outreach without authorisation; no interviews, operating data or product tests exist; every check so far is by one model family; the research was commissioned by a party exploring a venture in the market described.
- **Admissible evidence for this decision.** The review reconciliation (what kinds of error earlier reviews found), the contradiction and gap registers, and the primary legal sources listed in the assurance process. Incentives: the commissioning interest favours findings that show incumbent weakness and entrant opportunity; the editorial process's own incentive favours declaring the work finished. Both point toward under-control, which is why the defaults below are the stricter reading.

## EDF analysis: what could make a published claim wrong or harmful, and which control points bear on it

The outcome analysed has not happened. EDF is used here prospectively, on the manifestations already observed inside the repository; that is stated so that the analysis is not read as a diagnosis of a real event. EDF level: EDF-1 (evidence and alternatives matter).

### 1. System context

- **Primary system.** The production path of the report: research documents, the canonical registers (inventory, findings, trace, outline, gaps, contradictions), drafted chapters, the public edition and its evidence export.
- **Context.** Desk research by AI agents of one model family, commissioned by a party exploring a donor-advised-fund venture; sources are public filings, published terms, web observation and models; no contact with any organisation; U.S. legal setting; readers include executives, practitioners, journalists and the organisations described.
- **Focus.** The route by which a wrong, misleading or harmful statement, figure or data row reaches a reader.

### 2. Outcome (stated factually, prospectively)

A sentence, figure, exhibit or evidence-export row in the public edition is false, or is true but misleading, or injures an identifiable organisation or person, or leads a reader to act on a legal reading or model output that does not hold.

### 3. Manifestations (observed in the repository's own record)

- Nine review perspectives produced 146 findings, reconciled in `report/reviews/review-reconciliation.md`. Among them: adverse, inferential or wrong statements about named organisations, with ten items reworded to the filed record (SK-07); collection from hosts whose robots rules or terms disallowed it (RG-03, SK-10); names of private individuals in datasets and notes (RG-04); legal readings stated without a review condition (RG-13).
- Forty-seven curated contradictions at the end of the first round, twelve then open (all since re-read at source; see the contradictory-evidence register).
- Break-even models built for the commissioning party that disagree by a factor of five or more (GAP-020); simulations that restate their own parameters (GAP-030).
- Confidence raised in the summary part above the parts it summarises (clarity review).
- Research produced for the commissioning party supplies about four-fifths of the supporting rows in Part 11, half in Part 7 and a third in Parts 6 and 10.

These are direct observations of the repository. They show the kinds of error the pipeline produces. They do not show the rate of error that remains, which is unmeasured.

### 4. Origin network

| Origin | Type | How it makes a claim wrong or harmful |
|---|---|---|
| Source misread, or the wrong entity, period or unit extracted | Technical / informational | False statement of fact |
| Source stale or superseded; correction lists not applied across the corpus (GAP-009) | Informational | Statement true when read, false when published |
| Vendor-authored and self-reported sources | Informational / financial | Promotional claim adopted as fact |
| Calculation error; model circularity; assumed inputs | Technical | False or falsely precise figure |
| One model family did the research, the validation and the reviews | Organisational | Shared misreadings survive every re-check; agreement between rounds looks like corroboration |
| Promotion of claim class in drafting and summarising | Human (agent) | Inference stated as fact; qualification dropped in titles, Part 1 and exhibits |
| Motive or characterisation supplied to explain a recorded outcome | Human (agent) | Implied false fact about a named party |
| Commissioning interest | Financial / organisational | Selection and framing favour incumbent weakness and entrant opportunity |
| No-outreach rule | Organisational | Facts known only to the organisation are missing; no correction before publication |
| No interviews, operating data or product tests | Environmental | Practice inferred from documents; behaviour inferred from documentation |
| Law unsettled or in motion (proposed regulations; open questions) | Regulatory | Desk reading stated as settled law |
| Third-party access rules; personal data in sources | Regulatory | Harm arises from how material was obtained or whom it names, even where the claim is true |

### 5. Propagation

Finding → trace row → outline title → chapter paragraph → summary box → Part 1 → derivative brief or excerpt → quotation by others. Qualifications are lost at each step unless carried mechanically, and the reach of an error grows at each step. Two side channels: the evidence export (which carries data rows, names and stored third-party text straight to the public) and the working repository's history (which retains withdrawn material). A third: promotional reuse by the commissioning party, which changes the legal character of a claim after the editorial process has finished with it.

### 6. Evidence

- **Direct observation.** The manifestations in step 3; the primary legal texts read on 2026-12-10.
- **Inference.** That the same origins are still producing errors not yet found; that same-family review misses a class of error. The second is supported by the mechanism (shared model) and by the EDF policy's distinction between repeatability and cross-executor reproducibility, not by a measurement in this repository.
- **Gaps.** There is no estimate of the residual error rate. No person outside the programme has sampled claims against sources. The effect of the commissioning interest on topic selection cannot be observed from inside.
- **Confidence** that the origin network is complete enough to choose controls: Medium. Confidence in any statement about how many errors remain: Low.

### 7. Control points

| # | Control point | Origins it bears on | What it cannot reach |
|---|---|---|---|
| C1 | Wording and classification of each risk-bearing claim at its governing finding (risk register and per-claim procedure) | Class promotion; motive; stale source; vendor claim adopted; unsettled law stated as settled | A source misread the same way twice |
| C2 | Re-reading the primary source for risk-register claims and open contradictions | Misreading; wrong entity, period or unit; stale source | Shared misreadings; facts not in any record |
| C3 | Re-computation of published calculations from stated inputs | Arithmetic and data-handling error; circular simulations | Wrong method or wrong inputs |
| C4 | Removal of private individuals; export built from cleared fields | Personal data | Re-identification from combinations |
| C5 | Substitution or exclusion of findings from flagged hosts | Access rules | Past access |
| C6 | Provenance flags and conflict disclosure carried with each claim | Commissioning interest (lets the reader weigh it; lets the editor test the claim without flagged evidence) | Selection of what was researched |
| C7 | Inheritance rule for summaries, titles and exhibits | Propagation loss of qualifications | Reuse by others |
| C8 | Review by qualified people outside the programme | Shared misreadings; method errors; practice inferred from documents | Facts only the named organisation holds |
| C9 | Right of reply | Facts only the organisation holds; fairness | Organisations that do not answer; non-factual disagreement |
| C10 | Review by counsel | Legal exposure of particular sentences; accuracy of legal chapters | Factual accuracy of the underlying research |
| C11 | Further review rounds by the same model family | Slips and inconsistencies | Everything shared with the first round |
| C12 | Published corrections route and log | All origins, after the fact | Harm done before correction; personal data |

### 8. Ranking

Ranked on EDF's four criteria. Influence is on the outcome in step 2; controllability is whether the editorial process can do it alone.

| Rank | Control | Influence | Controllability | Cost | Confidence it works as described |
|---|---|---|---|---|---|
| 1 | C1 per-claim wording and disposition | High | High | Medium | Medium-High |
| 2 | C4 personal-data removal and cleared export | High for the harm it addresses | High | Medium | Medium-High |
| 3 | C3 re-computation | High for figures | High | Low | High for arithmetic; Low for method |
| 4 | C2 re-reading at source | Medium-High | High | Medium | Medium (same-family limit) |
| 5 | C7 inheritance rule | Medium | High | Low | Medium-High |
| 6 | C5 substitution or exclusion | High for the harm it addresses | High for exclusion; Medium for substitution | Low to Medium | High |
| 7 | C6 provenance and disclosure | Medium | High | Low | Medium |
| 8 | C8 outside expert review | High | Low (owner decision; needs people) | High | Medium-High |
| 9 | C9 right of reply | High for named-party facts | None without authorisation | Medium, plus delay | Medium |
| 10 | C12 corrections route | Medium (after the fact) | Medium (needs an owner contact point) | Low | Medium |
| 11 | C10 counsel | High for legal exposure; Medium for accuracy | None (declined) | High | Medium-High |
| 12 | C11 same-family re-review | Low | High | Low to Medium | High that the gain is small |

The ordering shows two things. The controls the editorial process can run alone (C1 to C7) act mostly by making claims narrower, not by making them more likely to be true; only C2 and C3 test truth, and both are limited. The two controls that would add evidence from outside the model family (C8, C9) are the ones the editorial process cannot run alone.

### 9. Diagnostic sufficiency

The diagnosis is sufficient for the next responsible action, which is to adopt the per-claim process and the classification below: further analysis within the programme is unlikely to change which controls bear on which origins. It is not sufficient to say how reliable the report is. **Unknowns:** the residual error rate; the extent of selection effects from the commissioning interest; how any court or regulator would treat the publisher or the report. **What would reduce the main unknown:** a sample of risk-register claims checked against their sources by a person outside the programme.

---

## The candidate activities

Each entry gives: mechanism; whether it improves reliability or mainly creates the appearance of assurance; marginal benefit, cost and residual risk if skipped; the observable signal that it is needed; posture; reconsideration criteria; classification. Classifications are: **required**, **required for affected claims only**, **desirable**, **not adopted**.

### 1. External counsel review

- **Mechanism.** A lawyer applies knowledge the research does not hold (state law, privileges and defences, how courts characterise publishers and commercial speech, contract enforceability) to particular sentences and to the legal chapters, and can advise on the access history and on promotional reuse. As a reader outside the model family, a lawyer would also catch some misreadings of law.
- **Reliability or appearance.** Real for legal exposure, and for the accuracy of legal readings if the scope includes checking them against the texts. Mainly appearance if reduced to a sign-off on the edition as a whole: a clearance letter does not make any factual claim in Parts 2 to 12 more likely to be true.
- **Marginal benefit, cost, residual risk if skipped.** Benefit is concentrated in a small set of claims: adverse statements about named organisations, legal conclusions applied to named organisations, competitive comparisons, anything from flagged hosts. Cost is high in money and time. **What is lost by not doing it, stated plainly:** no qualified judgement on whether any sentence is defamatory or protected; no answer to whether the report is commercial promotion under the Lanham Act; no view on contract or state-law exposure for past access; no state-by-state check; no professional review of the legal chapters; no privileged advice if a complaint arrives. The per-claim process compensates by removing or narrowing the claims where that judgement matters most. That reduces exposure by publishing less. It does not replace the judgement, and nothing in this process may be described as doing so.
- **Signal that it is needed.** Any of: a demand letter, complaint or regulator inquiry; an owner wish to publish an adverse or inferential statement about a named organisation that the process would exclude; planned use of the report or excerpts in marketing, fundraising or an offering; discovery that any material came from behind a login; distribution aimed at readers or naming persons outside the United States; a reader likely to change a control or tax position on the strength of a legal chapter.
- **Posture.** Guardrail for the affected claims; not applicable to the rest.
- **Reconsideration criteria.** The owner reconsiders if any signal above occurs. Monitor: the owner, on receipt of any correspondence about the report; the lead editor, when a claim's fallback disposition is exclusion solely for want of legal judgement and the owner wants it published.
- **Classification. Not adopted** (owner decision, 2026-12-10). It is not a blocker and is not presented as an open decision. The legal chapters carry the statement that no lawyer has reviewed them.

### 2. Independent human expert review

- **Mechanism.** People with subject knowledge and no stake in the research read claims against sources and practice. This is the only listed activity that addresses the largest origin in the network: one model family did everything. It supplies cross-executor checking, which the EDF policy treats as a different thing from repeating a check under the same conditions.
- **Reliability or appearance.** Reliability, provided the reviewers check claims against sources and their comments are reconciled on the record. Appearance if it is a read-through with a name attached, or if reviewers are chosen by, or dependent on, the commissioning party.
- **Marginal benefit, cost, residual risk if skipped.** Highest marginal benefit of any activity for the truth of claims, especially the Schedule I analyses, the economics part, the diagnoses and the legal readings. Cost is high and needs people the editorial process does not have. If skipped, shared misreadings and method errors remain undetected and the report must say, as it does, that no one outside the programme has checked it. A cheaper form captures much of the benefit: a person checks a sample of risk-register claims against their sources, which would also give the first estimate of the residual error rate.
- **Signal that it is needed.** A re-read at source that overturns a governing figure; re-computations returning "reproduced-with-difference" or "not-reproducible" on headline figures; a correction received after a limited-circulation edition; an owner intention to present the report as authoritative.
- **Posture.** Strategic for the diagnoses and headline figures (high impact, and a published diagnosis is hard to withdraw); Experimental for a sample audit.
- **Reconsideration criteria.** Becomes required for a part if two or more governing figures in that part change on re-read or re-computation, or if the owner decides the edition will be described as reviewed. Monitor: lead editor, from `calculations.json` and the `reread` entries.
- **Classification. Desirable, subject to owner confirmation.**

### 3. Right of reply to named organisations

- **Mechanism.** The organisation sees the statement and can correct facts only it holds (contracts, client relationships, current product state, the outcome of a matter). It also bears on fairness: S02 in the assurance process records the Court's reasoning that those with less opportunity to rebut are more exposed to injury.
- **Reliability or appearance.** Reliability for factual statements, if replies are checked and recorded. Appearance if used as a formality with a short deadline, or as a reason to publish an inferential statement because no objection arrived; silence is not confirmation.
- **Marginal benefit, cost, residual risk if skipped.** High for vendor share and client relationships, contract terms, assurance status, payment practices and product capability, where the public record is thin (GAP-003). Cost: contact, delay, and disclosure of the report's direction to interested parties before publication. If skipped, the affected claims are confined to what a primary record shows and the organisations' first chance to correct is after publication.
- **Signal that it is needed.** A claim reaches step 3 of the per-claim procedure with a missing fact that the organisation holds, and the owner wants the claim published in fuller form than the recorded fact allows.
- **Posture.** Guardrail for the affected claims.
- **Reconsideration criteria.** If more than a small number of claims carry this disposition and their exclusion would remove a chapter's main finding (DAF-03.05.02 is the visible case), the owner is asked for a decision on contact for those organisations. Monitor: lead editor, from the count of `offer-right-of-reply` dispositions per chapter.
- **Classification. Required for affected claims only**, and only as a disposition: it is not a default gate and is never initiated by the editorial process. It needs owner authorisation. Until given, the fallback (rewrite to the recorded fact, or exclusion) is what is applied, and the organisation is described as not having been asked to comment.

### 4. Access clearance, or re-obtaining facts by a permitted route

- **Mechanism.** Prevents the public edition from resting on, and reusing, material read by a route the host's robots rule or terms disallowed. It does not make any claim more accurate; where the substitute is a filed or official source it may incidentally strengthen the evidence.
- **Reliability or appearance.** It prevents a specific harm (compounding a breach of an operator's stated rules; exposure the research cannot assess) and does not improve reliability. "Clearance" by the editorial process's or the owner's own declaration would be appearance only, since neither can alter a third party's rules.
- **Marginal benefit, cost, residual risk if skipped.** Benefit is confined to the flagged findings. Cost is low for exclusion and moderate for substitution. If skipped, the edition publishes facts whose only recorded source is a disallowed reading, and discloses that. The legal position is uncertain in the ways set out in area 4 of the process.
- **Signal that it is needed.** A supporting finding carries a host flag, or a host's status on the read date cannot be reconstructed.
- **Posture.** Guardrail (the past access is not correctable; reuse is preventable).
- **Reconsideration criteria.** If a host's operator publishes terms that permit the route, or the fact appears in a filing, the flag is lifted for that finding. If the owner wishes to treat robots-only cases differently from terms-of-use cases, that is recorded as an owner decision per claim. Monitor: whoever maintains the host register.
- **Classification. Required for affected claims only.** The editorial process can meet it alone by substitution from a permitted source or by exclusion. Operator permission (contact) and re-reading by a person both need the owner.

### 5. Personal-data inventory and redaction

- **Mechanism.** Keeps the names and details of private individuals out of everything published. The harm prevented falls on third parties and cannot be undone after release.
- **Reliability or appearance.** Prevents harm; no effect on reliability. A repository-wide inventory completed as a document, while the export is still built by deleting names from a full copy, would be appearance. What matters is what is published.
- **Marginal benefit, cost, residual risk if skipped.** High benefit for the published surfaces. The former condition required an inventory of the whole working repository; that is needed only if the working repository itself is made public. Scoped to the edition and the export, the cost is moderate. If skipped, donors' and other private persons' names may be published.
- **Signal that it is needed.** Always, for any edition with data tables or an evidence export. The repository's reviews have already found such names.
- **Posture.** Guardrail.
- **Reconsideration criteria.** Widened to the whole repository if the owner decides to open the working repository or its history. Monitor: lead editor at export build.
- **Classification. Required**, scoped to every published passage, dataset, exhibit, file name, URL and export row.

### 6. Redacted evidence export instead of a pinned commit

- **Mechanism.** A citation to a commit of the working repository publishes that commit's whole history, including withdrawn material, flagged-host copies and personal names. An export assembled from cleared fields publishes only what was chosen.
- **Reliability or appearance.** Prevents harm and supports checking by readers, which is a real (if indirect) reliability gain: a reader can test a claim against its cited finding. An export that omits the contrary findings would create appearance; the export must carry the `contrary` evidence for each claim it supports.
- **Marginal benefit, cost, residual risk if skipped.** If the edition cites sources directly and offers no evidence base, the export is unnecessary and the reader loses traceability. If the edition cites the working repository, areas 2, 3 and 4 of the process are defeated at once.
- **Signal that it is needed.** The edition is to offer an evidence base.
- **Posture.** Guardrail.
- **Reconsideration criteria.** None foreseen for the prohibition. The form of the export may change. Monitor: lead editor.
- **Classification. Required** in this form: the public edition does not cite or link the working repository or any commit of it. Citations resolve to original sources or to an export built from cleared fields.

### 7. Per-finding provenance flags

- **Mechanism.** Marks each finding that comes from a package built for the commissioning party, and each that rests on a flagged host. This makes two per-claim tests possible (area 6 check 2: does the claim stand without flagged evidence; area 4 check 1) and lets the reader weigh the interest.
- **Reliability or appearance.** Modest reliability gain through the "remove and re-test" check; otherwise transparency. A chapter-level disclosure with no per-finding data would be appearance, because it cannot be used to test any claim.
- **Marginal benefit, cost, residual risk if skipped.** Low cost; the flags mostly exist. If skipped, model outputs built for an interested party are indistinguishable from filed facts in the trace.
- **Signal that it is needed.** Always; the share of commissioning-party evidence is material in Parts 6, 7, 10 and 11.
- **Posture.** Fast (cheap, correctable).
- **Reconsideration criteria.** None. Monitor: the validator.
- **Classification. Required.**

### 8. Re-reading open contradictions at source

- **Mechanism.** Where two findings conflict, the primary source is read again and the result recorded (`reread` in `contradictions.json`). This tests truth directly for a known disagreement.
- **Reliability or appearance.** Reliability, within the same-family limit: it settles conflicts caused by transcription, period or entity mix-ups, and it does not settle conflicts caused by a shared misreading or by sources that themselves disagree. Marking a contradiction "resolved" by choosing the more convenient figure without a recorded re-read would be appearance.
- **Marginal benefit, cost, residual risk if skipped.** High per claim, low cost, twelve items. If skipped, the claim is published with both figures shown as unresolved, which is an acceptable outcome.
- **Signal that it is needed.** A risk-register claim lists an open contradiction in `contrary`, or a governing figure is one side of one.
- **Posture.** Fast.
- **Reconsideration criteria.** If a re-read cannot settle a contradiction that governs a headline figure, it becomes a candidate for the sample audit in activity 2. Monitor: lead editor.
- **Classification. Required for affected claims only.** A re-read is recorded as "re-read within the research programme" and does not raise strength; it changes which figure governs, or leaves the contradiction shown.

### 9. Reproduction of calculations

- **Mechanism.** Each published figure that the research computed is recomputed from the stated inputs and method, with the result recorded in `calculations.json`. Executing a calculation is mechanical, so this check is less exposed to the same-family limit than re-reading is: an arithmetic or data-handling error shows up as a difference whoever runs it.
- **Reliability or appearance.** Reliability for arithmetic and data handling. It says nothing about whether the method or inputs are right; describing a reproduced figure as correct would be appearance. Within the programme this is "re-computed within the research programme", not independent reproduction.
- **Marginal benefit, cost, residual risk if skipped.** High benefit at low cost for headline figures; it has also exposed circular simulations. If skipped, figures rest on a single execution.
- **Signal that it is needed.** A claim's evidence basis is `computed-from-public-data` or `model-estimate` and the figure is to be published.
- **Posture.** Fast.
- **Reconsideration criteria.** A "reproduced-with-difference" on a governing figure triggers a re-read of the inputs and an update to the claim; a pattern of them in one part triggers activity 2 for that part. Monitor: lead editor.
- **Classification. Required for affected claims only.** A figure with status not-reproducible is not published as a figure.

### 10. Same-model re-review rounds

- **Mechanism.** Another pass by agents of the same model family. It catches slips, broken references and inconsistency between files, and applies newly written rules to old text.
- **Reliability or appearance.** Useful as editing. As assurance it is mainly appearance: agreement between rounds reflects shared priors and is easily mistaken for corroboration. The repository's earlier rounds did find real errors, which shows the first rounds had value; it does not show that the nth round has.
- **Marginal benefit, cost, residual risk if skipped.** Diminishing benefit after the rounds already run; low to moderate cost; the real risk is not in skipping it but in counting it.
- **Signal that it is needed.** A new rule or schema has been introduced and existing text has not been tested against it (for example, applying the per-claim procedure for the first time). That is a targeted pass with a defined scope, not a further general review.
- **Posture.** Fast.
- **Reconsideration criteria.** Not adopted as assurance under any signal. Monitor: lead editor, who rejects any change of strength, class or confidence justified by a re-review.
- **Classification. Not adopted** as an assurance activity. Targeted passes may be run as editorial work; they are described as "re-checked within the research programme", never as independent, verified or confirmed, and they do not raise any evidence rating.

### 11. Security notice to affected organisations

- **Mechanism.** Where a publication would reveal a weakness in an identifiable organisation's handling of credentials or access, telling the organisation first lets it reduce the chance of misuse.
- **Reliability or appearance.** Prevents harm to third parties (the organisation's donors and clients). It adds nothing where the report says only what the organisation's own published documents already say. A notice sent as a formality on the eve of publication would be appearance.
- **Marginal benefit, cost, residual risk if skipped.** The process already confines such descriptions to the organisation's own published documents and to the level of documented practice (area 8, check 7), and excludes anything beyond that. Under that rule nothing non-public is published and a notice is not needed. A notice is contact and so needs owner authorisation.
- **Signal that it is needed.** A claim describes a weakness that is not stated in the organisation's own published documents, or adds analysis that would make misuse easier, and the owner wants it published.
- **Posture.** Guardrail.
- **Reconsideration criteria.** If the owner authorises publication of such a claim, notice with a stated period becomes required for it first. Monitor: lead editor at step 1 of the per-claim procedure.
- **Classification. Required for affected claims only**, with owner authorisation. The default is exclusion of anything beyond the organisation's own published documents, in which case no claim is affected.

### 12. The publication risk register

- **Mechanism.** Makes the per-claim treatment recordable: for each risk-bearing claim, the supporting and contrary findings, the potential harm, the mitigation, the residual risk and one of six dispositions. It is the means by which controls C1 and C7 are applied and inspected.
- **Reliability or appearance.** Reliability to the extent that entries change the published wording, since each rewrite or exclusion removes a specific overstated claim. Appearance to the extent that a complete register is read as a finding that the report is sound. A register can be complete and every entry wrong. The largest risk in the register itself is what is not entered: claims that meet a trigger and were missed.
- **Marginal benefit, cost, residual risk if skipped.** Without it the per-claim process has no record and the owner has nothing to accept residual risk against. Cost is moderate and scales with the number of named-party and legal claims.
- **Signal that it is needed.** Always.
- **Posture.** Guardrail for entries on named parties, personal data and legal readings; Fast for the rest.
- **Reconsideration criteria.** If a correction received after publication concerns a claim that was not in the register, the triggers are reviewed. Monitor: lead editor; the owner on release.
- **Classification. Required.** Its completion is recorded as "the process was applied", not as "the report is cleared".

## Summary of classifications

| Activity | Classification | Needs owner |
|---|---|---|
| External counsel review | Not adopted (owner decision 2026-12-10) | — |
| Independent human expert review | Desirable, subject to owner confirmation | Yes |
| Right of reply | Required for affected claims only, as a disposition; not a default gate | Yes, for any contact |
| Access clearance or re-obtaining by a permitted route | Required for affected claims only | Only for operator permission or reading by a person |
| Personal-data inventory and redaction (published surfaces) | Required | No |
| No citation of the working repository; cleared-field export | Required | No |
| Per-finding provenance flags | Required | No |
| Re-reading open contradictions at source | Required for affected claims only | No |
| Re-computation of calculations | Required for affected claims only | No |
| Same-model re-review rounds | Not adopted as assurance | — |
| Security notice | Required for affected claims only; default is exclusion, leaving none affected | Yes, for any notice |
| Publication risk register | Required | Owner accepts residual risk on release |

## Publication requirements

These replace the nine conditions formerly listed in `publication-readiness.md`. Meeting them shows that the process was applied. It does not show that the report is correct, and it is not legal clearance.

### A. Requirements the editorial process can meet alone

1. **Disclosure of critical gaps.** Each critical gap in the research gap register is closed or disclosed in the text in its registered wording.
2. **Risk register and per-claim procedure.** Every claim that meets a trigger in the assurance process is entered in `report/canonical/publication-risks.json` and taken through the per-claim decision procedure. A claim is published only in the form its disposition allows. No claim whose disposition is seek-additional-evidence or offer-right-of-reply is published as written; its recorded fallback applies.
3. **Named organisations.** An organisation is named only for what a cited primary record, read first-hand and dated, shows. No motive is imputed and no unresolved legal conclusion is applied to a named organisation. Each such statement says the organisation has not been asked to comment.
4. **Personal data.** No private individual is named or identifiable in any published passage, dataset, exhibit, file name, URL or export row. The treatment of each other class of person is recorded.
5. **Evidence base.** The edition does not cite or link the working repository or any commit of it. Citations resolve to original sources or to an export built from cleared fields that carries contrary as well as supporting findings and no stored copies of third-party pages.
6. **Access.** A host register exists. No published claim rests on a finding flagged for a disallowed route: each is supported by a substitute source obtained by a permitted route, or excluded. Nothing from behind a login or technical barrier is published.
7. **Provenance and conflict disclosure.** Every finding from a package built for the commissioning party is flagged; figures from such packages are worded as model output with their inputs; the commissioning interest is disclosed in Part 1 and in each affected chapter, and the disclosure is written to travel with excerpts.
8. **Contradictions.** Each open contradiction that bears on a published claim is re-read at source and the result recorded, or both sides are shown as unresolved.
9. **Calculations.** Each published figure computed by the research has a re-computation entry. Figures that are not reproducible are not published as figures.
10. **Legal readings.** Statements of law say no more than the cited text, or are labelled as the research's desk reading. The legal chapters state that no lawyer has reviewed them, that they are not legal advice, and the date on which the status of proposed rules was last checked.
11. **Models.** Model outputs are labelled, list measured and assumed inputs, give ranges, and are not stated about named organisations.
12. **Wording of assurance.** All checking is described as re-checking within the research programme by AI agents of one model family. No re-check raises an evidence rating. Summaries, titles and exhibits inherit the strictest disposition and weakest strength of what they summarise.
13. **Security-relevant descriptions** are limited to what the organisation's own published documents state.

### B. Items that need owner authorisation or an owner decision

1. **Any contact with an organisation**, including: a right of reply for claims carrying that disposition; a request to a site operator for permission; a security notice. Until authorised, the fallback dispositions apply.
2. **Re-reading by a person** of a fact on a host whose rules disallow automated reading, and any decision to treat robots-only cases differently from the default.
3. **A corrections route**: a named contact point and a public correction log, to be in place at release. This is the only means by which an organisation that was not asked to comment can correct the record.
4. **Facts about the publication that the research does not hold** and that change which rules bear: which entity publishes; whether the report or excerpts will be used in marketing, fundraising or any offering; whether it will be distributed outside the United States.
5. **Release.** The owner reads the risk register's residual-risk entries, including what is lost without counsel review (activity 1), and decides to release. The decision and date are recorded.

### C. Desirable

1. **Independent human review** — desirable, subject to owner confirmation. The most useful minimum form is a sample of risk-register claims checked against their sources by a person outside the programme, with the result recorded; the fuller form is subject-expert review of the Schedule I analyses, the economics part, the diagnoses and the legal readings.

### Not adopted

- **External counsel review** (owner decision, 2026-12-10). It is not a requirement, not a blocker and not an open decision. The signals under activity 1 record when the owner may wish to look at the question again.
- **Further same-model review rounds as assurance.** Targeted editorial passes are permitted and do not raise evidence ratings.
