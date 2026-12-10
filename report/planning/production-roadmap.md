# Production roadmap

How the report gets from this architecture to a reviewed draft. Chapter-level instructions are in the [chapter production queue](chapter-production-queue.md); dependencies and the wave order are in [chapter dependencies](../outline/chapter-dependencies.md).

## Stage 0: decisions and preparation

Status at 2026-12-10, after the second round of work.

| Task | Status | Where |
|---|---|---|
| Owner decisions on publication assurance | Decided 2026-12-10: external counsel review not required; independent human review desirable, subject to owner confirmation; no contact with any organisation without explicit authorisation | [Assurance decision](assurance-decision.md), [publication readiness](publication-readiness.md) |
| Per-claim publication risk register | Done: one entry per claim at risk, with a disposition | [Publication risk register](publication-risk-register.md) |
| Re-read filed sources for each open contradiction | Done: thirteen re-read; two remain disclosed as unresolvable from documents (the break-even models) | [Contradictory evidence](../evidence/contradictory-evidence.md) |
| Reconcile the cost models; rebuild the break-even exhibit | Done as far as documents allow: every model reproduces from its own code, the difference is traced to assumed staffing cost and is not removed | [Cost-model reconciliation](cost-model-reconciliation.md), EXH-035 |
| Re-compute material financial calculations | Done within the research programme (not independent verification) | [Calculation reproduction](../evidence/calculation-reproduction.md) |
| Governing finding per argument; strength tally that excludes restatements and internal-process documents | Done; declared strengths above the ceiling were lowered, none raised | [Governing findings](../evidence/governing-findings.csv), [evidence strength](../evidence/evidence-strength.csv) |
| Chapter relocations with stable identifiers | Done: five chapters printed in a different part, identifiers unchanged | `canonical/placements.json`, [master outline](../outline/master-outline.md) |
| Personal-data removal from published surfaces and the evidence export (GAP-006) | Not done; required before a public edition | Publication readiness, requirement A4 |
| Host register and substitution or exclusion of flagged findings (GAP-005) | Not done; required for affected claims | Publication readiness, requirement A6 |
| Extract the tables that exhibits need but that have no dataset | Not done except EXH-035 | Exhibit register "additional work" |
| Vocabulary sheet and frozen figure sheet from Part 2 | Follows review of the Part 2 draft | `draft/part-02/` |

Stage 0 does not block drafting of chapters whose evidence is unaffected; the production queue marks which chapters wait.

## Stage 1: foundation (Part 2)

A first draft of chapters 2.1 to 2.5 is in `draft/part-02/`, with every claim tagged to its argument and findings and checked by the validator ([draft validation report](../validation/draft-validation-report.md)). It is a draft: not yet reviewed against the seven review perspectives and not frozen. Chapter DAF-02.06 is printed in Part 7 and is drafted with that part.

Part 2 is written first and frozen, because every other part uses its definitions and governing figures. One writer; reviewed by the research editor, the financial analyst and the skeptical reader. Output: the frozen figure sheet (accounts, assets, grants, payout, each with basis) that later writers quote.

## Stage 2: reference parts in parallel (Parts 3 to 9)

Seven parts, drafted by separate writing agents working from the production queue. Each chapter brief lists required reading, approved findings, contradictory evidence that must be addressed, exhibits and acceptance criteria. Rules for parallel work:

1. A writer cites only findings mapped to the chapter in the [traceability matrix](../evidence/traceability-matrix.csv). A needed finding that is not mapped is requested from the lead editor, who adds the trace row; the writer does not cite around the register.
2. A writer who finds the evidence does not support an outline argument rewrites the argument to what the evidence supports and reports the change. The outline yields to the evidence.
3. Shared quantities come from the frozen figure sheet.
4. Each chapter ends with a "not known" box drawn from its registered gaps.

Suggested grouping for seven writers: Part 3; Part 4; Part 5; Part 6; Part 7; Part 8; Part 9. Parts 4 and 5 share the grant workflow and exchange drafts at the midpoint; Parts 6 and 7 share the model sections.

## Stage 3: diagnosis and options (Parts 10 and 11)

Written after Stage 2 drafts pass first review. Part 10 follows the canonical EDF order for each of the four diagnosed outcomes (DAF-10.02, DAF-10.03, DAF-10.04, DAF-10.06) and writes the two candidate diagnoses (DAF-10.05, DAF-10.07) as hypotheses; Part 11 applies the Clarity framework to each option (mechanism, signal, incentive, bound, trade-off, posture). Chapter DAF-11.04 is written by a writer who has not drafted Part 7, to keep the commercial case at arm's length.

## Stage 4: outlook and executive report (Parts 12 and 1)

Part 12, then Part 1. Part 1 is assembled from Part 12's graded conclusions and may contain no statement that is not evidenced in the body.

## Stage 5: review

Each part passes the seven review perspectives defined in the [independent review](../reviews/independent-review.md), with chapter-specific reviewers named in the production queue. Disagreements are recorded in the manner of the [review reconciliation](../reviews/review-reconciliation.md), not smoothed over. Independent human review (GAP-004) is desirable, subject to owner confirmation, and would happen here; it is not a condition of publication.

## Stage 6: assembly

Exhibits produced to the [visualization requirements](../exhibits/visualization-requirements.md); cross-references converted from outline identifiers; appendices generated from the registers where possible; publication risk register completed and the per-claim assurance procedure applied (see [publication assurance](publication-assurance.md)); any owner-authorised right of reply for claims carrying that disposition; final validation run.

## Research that runs alongside

The significant and critical gaps that need new evidence (interviews, operating data, contracts, FY2025 filings) are independent of drafting and should start at once. Their results enter through the canonical inventory and trace files, so that a new finding reaches the chapter that needs it by the same route as existing ones.

## Keeping the architecture current

- New research: add an inventory record and trace rows, run `build`, commit canonical and generated files together.
- Outline changes: edit `report/canonical/outline/`, keep identifiers stable, never reuse a retired identifier.
- Baseline moves: update `report/canonical/baseline.json` and resolve anchor errors.
- Every change passes `check` in CI before merge.
