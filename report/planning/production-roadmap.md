# Production roadmap

How the report gets from this architecture to a reviewed draft. Chapter-level instructions are in the [chapter production queue](chapter-production-queue.md); dependencies and the wave order are in [chapter dependencies](../outline/chapter-dependencies.md).

## Stage 0: decisions and preparation (before affected drafting)

The [owner decision and remediation queue](../editorial/owner-publication-decision-2026-12-10.md) governs this stage. Counsel review is not a prerequisite.

| Task | Owner | Closes |
|---|---|---|
| Decide each open compliance item; record outcomes. An owner decision does not clear a third party's access rules; clearance follows condition 1 in [publication readiness](publication-readiness.md) | Repository owner | GAP-005 (in part) |
| Redaction pass over datasets attached to exhibits | Editor with owner sign-off | GAP-006 |
| Re-read filed sources for each open contradiction | Research agent | GAP-008 |
| Reconcile the two tail-cost estimates and the two venture cost models, or fix which is cited | Research agent | GAP-019, GAP-020 |
| Extract the tables that exhibits need but that have no dataset | Research agent | Exhibit register "additional work" |
| Add a "governing finding" field to each argument and cap the evidence rows a writer must read; change the strength tally to count distinct analyses and exclude restatements and internal-process documents | Tool maintainer | Review findings ED-08, ED-14 |
| Rebuild the break-even exhibit from the three named models, or withdraw it | Research agent | EXH-035, CON-014, CON-027 |
| Implement evidence-supported chapter moves with stable IDs; reconcile dependencies and generated outputs | Lead editor / tool maintainer | ED-10 |
| Establish claim-level publication risk register and perform source-based legal risk assessment | Research editor | GAP-016, GAP-031 (risk mitigation, not counsel review) |
| Fix the vocabulary sheet and segment definitions from chapter DAF-02.01 and DAF-02.03 and circulate to all writers | Lead editor | Consistency |

Stage 0 does not block drafting of chapters whose evidence is unaffected; the production queue marks which chapters wait.

## Stage 1: foundation (Part 2)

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

Each part passes the seven review perspectives defined in the [independent review](../reviews/independent-review.md), with chapter-specific reviewers named in the production queue. Disagreements are recorded in the manner of the [review reconciliation](../reviews/review-reconciliation.md), not smoothed over. Independent human review (GAP-004) happens here for the public edition.

## Stage 6: assembly

Exhibits produced to the [visualization requirements](../exhibits/visualization-requirements.md); cross-references converted from outline identifiers; appendices generated from the registers where possible; research-based legal and publication risk assessment and authorized right-of-reply round for the public edition; final validation run.

## Research that runs alongside

The significant and critical gaps that need new evidence (interviews, operating data, contracts, authoritative legal sources, FY2025 filings) are independent of drafting and should start at once. Their results enter through the canonical inventory and trace files, so that a new finding reaches the chapter that needs it by the same route as existing ones.

## Keeping the architecture current

- New research: add an inventory record and trace rows, run `build`, commit canonical and generated files together.
- Outline changes: edit `report/canonical/outline/`, keep identifiers stable, never reuse a retired identifier.
- Baseline moves: update `report/canonical/baseline.json` and resolve anchor errors.
- Every change passes `check` in CI before merge.
