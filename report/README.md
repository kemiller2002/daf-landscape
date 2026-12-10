# DAF Landscape Report: editorial architecture

This directory holds the evidence-linked outline for the Donor-Advised Fund Landscape Report, everything a writing team needs to draft from it, and the first drafted chapters (Part 2, chapters 2.1 to 2.5, in [draft](draft/README.md)). The rest of the report is not written.

The outline was built from the research at commit `d09da332d9d6ae49f395832d0a635d30a07e2758` of `main` (2026-12-10): 892 Markdown research documents, each read, inventoried and given a disposition.

## Where to start

| If you want to | Read |
|---|---|
| See the shape of the report | [Master outline](outline/master-outline.md), then the part files in [outline/parts](outline/parts/DAF-01.md) |
| Understand why it has this shape | [Architecture decision](editorial/architecture-decision.md) and [alternative structures](editorial/alternative-structures.md) |
| Know who it is for and what it must do | [Report objectives](editorial/report-objectives.md), [audience analysis](editorial/audience-analysis.md) |
| Write a chapter | [Chapter production queue](planning/chapter-production-queue.md), [editorial standards](editorial/editorial-standards.md), [narrative architecture](editorial/narrative-architecture.md) |
| Check a claim | [Traceability matrix](evidence/traceability-matrix.csv), [finding register](evidence/finding-register.csv), [contradictory evidence](evidence/contradictory-evidence.md) |
| Know what is not known | [Research gaps](planning/research-gaps.md) |
| See what reviewers found | [Review reconciliation](reviews/review-reconciliation.md) |
| Decide whether and how to publish | [Publication readiness](planning/publication-readiness.md), [assurance decision](planning/assurance-decision.md), [publication assurance process](planning/publication-assurance.md), [publication risk register](planning/publication-risk-register.md), [production roadmap](planning/production-roadmap.md) |
| See how evidence is classed and what is missing | [Evidence methodology](editorial/evidence-methodology.md), [governing findings](evidence/governing-findings.csv), [evidence strength](evidence/evidence-strength.csv) |
| Check a calculation | [Calculation reproduction](evidence/calculation-reproduction.md), [cost-model reconciliation](planning/cost-model-reconciliation.md) |
| Read the drafted chapters | [Drafts](draft/README.md), [review of the Part 2 draft](reviews/part-02-draft-review.md) |
| Resume this work | [Continuation record](CONTINUATION.md) |

## Size

| Measure | Value |
|---|---|
| Parts / chapters / sections / arguments | 13 (12 parts and appendices) / 84 / 229 / 545 |
| Research documents inventoried | 892 of 892 |
| Findings recorded / unique | 4,939 / 4,480 |
| Findings traced to the outline | 4,302 (87.1%) |
| Substantive outline items with evidence or a registered gap | 729 of 729 |
| Curated contradictions | 53 (21 resolved, 32 disclosed, none open) |
| Exhibits specified | 42 |
| Research gaps | 35 (7 critical, 20 significant, 6 desirable, 2 optional) |
| Governing finding named | 507 of 513 substantive arguments |
| Arguments with 0 / 1 / 2 or more independent supporting documents | 31 / 109 / 373 |
| Publication risk entries | 164 |
| Calculations re-computed | 38 (27 reproduced, 9 with a difference, 2 not reproducible) |
| Chapters drafted | 5 of 84 (about 10,500 words) |
| Estimated length | about 140,000 words including appendices |

Current figures are always in the generated [coverage report](validation/coverage-report.md).

## What a reader should know before relying on it

1. **No one outside the research programme has checked it.** The research, its validation, the outline and its reviews were all produced by AI agents of one model family. The reviews found real errors and they were corrected, but that is not independent verification (GAP-004).
2. **The research was commissioned by a party exploring a DAF venture.** Research produced for that venture supplies about four-fifths of the supporting evidence in Part 11, half in Part 7 and a third in Parts 6 and 10. Those chapters say so, and figures from venture models are worded as model output. Chapter DAF-11.04 is a labelled case study; nothing outside it depends on it.
3. **There are no interviews and no measured operating data.** How sponsors work day to day is inferred from published documents and filings (GAP-001, GAP-002). No product was tested (GAP-030).
4. **Legal statements are desk readings.** No lawyer has reviewed them and, by owner decision, none is required to before publication; they are not a substitute for legal advice. No named organisation has been given a right of reply, and none is contacted without owner authorisation (GAP-016, GAP-031).
5. **A public edition is conditional.** Access clearance and personal-data redaction are unresolved (GAP-005, GAP-006). The publication requirements, as revised after the owner decisions of 2026-12-10, are in [publication readiness](planning/publication-readiness.md).

## How the files fit together

There is one source of truth: `canonical/`. Everything else that is generated carries a "GENERATED" comment on its first line and must not be edited by hand.

| Directory | Content | Edited by hand? |
|---|---|---|
| `canonical/` | Baseline, inventory (one record per research document, with findings), outline items, trace rows, governing findings, placements, exhibits, gaps, contradictions, syntheses, publication risks, calculations, disposition overrides | Yes: this is the source |
| `editorial/` | Objectives, audiences, standards, narrative rules, alternatives, decision record | Yes |
| `outline/` | Master outline, part files, `outline.json`, chapter dependencies | No: generated |
| `evidence/` | Research inventory, finding register, source register, traceability matrix, dispositions, contradictory evidence | No: generated |
| `exhibits/` | Exhibit register (generated) and visualization requirements (hand-written) | Mixed |
| `planning/` | Research gaps and production queue (generated); publication readiness and roadmap (hand-written) | Mixed |
| `reviews/` | Reviews as written, reconciliation (hand-written); cross-disciplinary synthesis (generated) | Mixed |
| `draft/` | Chapter drafts with claim markers | Yes |
| `validation/` | The F# generator and validator, its tests, coverage and link reports | Tool: yes. Reports: generated |

Identifiers: research documents are `R-<CLUSTER>-<NNN>`, findings `R-<CLUSTER>-<NNN>-F<NN>`, outline items `DAF-PP[.CC[.SS[.AA]]]` (part, chapter, section, argument), with `GAP-`, `CON-`, `EXH-` and `SYN-` for the registers. Outline identifiers are never reused or renumbered.

## Regenerating and validating

```
dotnet run --project report/validation/ReportArchitecture/tests/ReportArchitecture.Tests -c Release
dotnet run --project report/validation/ReportArchitecture/src/ReportArchitecture -c Release -- build .
dotnet run --project report/validation/ReportArchitecture/src/ReportArchitecture -c Release -- check .
```

`build` rewrites the generated files and prints validation issues. `check` fails if any error remains or any generated file is stale; CI runs it on every pull request that touches `report/`. The rules are listed in [validation/README.md](validation/README.md).
