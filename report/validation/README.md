# Validation

The report architecture is held as data in `report/canonical/` and turned into the registers, outline and reports by one F# program, `ReportArchitecture`. The same program checks the data. Nothing under `report/evidence/`, `report/outline/`, `report/exhibits/exhibit-register.csv`, `report/planning/research-gaps.md`, `report/planning/chapter-production-queue.md`, `report/planning/publication-risk-register.md` and `.csv`, `report/reviews/cross-disciplinary-synthesis.md` or the three `*-report.md` files here is edited by hand. Chapter drafts under `report/draft/` are written by hand and are checked, not generated.

## Running it

Requires the .NET SDK version in `ReportArchitecture/global.json`.

```bash
# unit tests of the rules
dotnet run --project report/validation/ReportArchitecture/tests/ReportArchitecture.Tests -c Release

# regenerate every derived file and print issues
dotnet run --project report/validation/ReportArchitecture/src/ReportArchitecture -c Release -- build .

# verify without writing: fails on any error or any stale generated file
dotnet run --project report/validation/ReportArchitecture/src/ReportArchitecture -c Release -- check .

# print (never write) the strength reductions that would clear STR-01, as JSON
dotnet run --project report/validation/ReportArchitecture/src/ReportArchitecture -c Release -- strength-fix .
```

`strength-fix` prints a list of `{outline_id, declared, ceiling}`, one entry per argument whose declared strength is above its ceiling. It changes nothing; reductions are applied to `canonical/outline/` by an editor.

`.github/workflows/report-architecture.yml` runs the tests and `check` on every pull request and push that touches `report/`.

## What is canonical

| File | Content |
|---|---|
| `canonical/baseline.json` | Repository, commit and date the architecture is pinned to; framework commits |
| `canonical/inventory/*.jsonl` | One record per research document, with its findings (statement, claim class, quality, heading, line range) |
| `canonical/briefs/*.md` | Each reviewer's summary of a batch |
| `canonical/outline/*.json` | Outline items, one file per part |
| `canonical/trace/*.jsonl` | Finding-to-outline relationships |
| `canonical/exhibits.json`, `gaps.json`, `contradictions.json`, `syntheses.json` | Registers |
| `canonical/dispositions.json` (optional) | Editorial overrides of a document's disposition, each with a reason |
| `canonical/governing/DAF-NN.json` (optional, one per part) | For each argument: the governing finding, a note stating the governing figure or statement, the evidence basis and what would change the claim |
| `canonical/placements.json` (optional) | Chapters printed in a part other than their own. Identifiers never change; only reading order and the part file change, and the original position keeps a pointer |
| `canonical/publication-risks.json` (optional) | Publication risk entries: subject, category, claim, supporting and contrary evidence, harm, mitigation, residual risk, disposition |
| `canonical/calculations.json` (optional) | Quantities recomputed from repository data, with inputs, method, reported and reproduced values and a status |
| `canonical/contradictions.json` `reread` (optional field) | Date, sources and result of reading the primary source again |
| `canonical/gaps.json` `compensating_evidence`, `would_change` (optional fields) | What partly compensates for a gap and what evidence would change conclusions |
| `draft/part-NN/DAF-NN.CC.md` (hand-written, not canonical data) | Chapter drafts. Claims carry markers of the form `[[DAF-02.05.03.02 | R-MIS-090-F01, R-MIS-202-F02]]`: an outline argument id, then one or more finding ids |

Every optional input may be absent: a missing file or entry is not a load error. A file that exists but cannot be parsed is reported as LOAD-01 and treated as empty.

## What is generated

| File | Content |
|---|---|
| `evidence/research-inventory.csv`, `finding-register.csv`, `source-register.csv`, `traceability-matrix.csv`, `research-disposition.csv`, `data-artifact-inventory.csv` | Registers of research, findings, sources and trace rows |
| `evidence/governing-findings.csv` | One row per governing entry: argument, governing finding, source path and lines, evidence basis, note, what would change it |
| `evidence/evidence-strength.csv` | Per substantive chapter, section and argument: declared strength, ceiling, trace rows, independent supporting documents, how many of those are Echelon-commercial, governing finding |
| `evidence/calculation-reproduction.md` and `.csv` | The calculation register |
| `evidence/contradictory-evidence.md` | Curated and document-level contradictions, with primary-source re-reads where recorded |
| `outline/master-outline.md`, `outline/outline.json`, `outline/parts/*.md`, `outline/chapter-dependencies.md` | The outline in reading order. `outline.json` items carry `placed_in`, `governing_finding`, `evidence_basis`, `strength_ceiling` and `independent_supporting_documents` |
| `planning/research-gaps.md`, `planning/chapter-production-queue.md` | Gap register and one work package per chapter, in reading order |
| `planning/publication-risk-register.md` and `.csv` | Counts by category and disposition, one table per category; the CSV holds every field |
| `reviews/cross-disciplinary-synthesis.md`, `exhibits/exhibit-register.csv` | Synthesis and exhibit registers |
| `validation/coverage-report.md`, `link-validation-report.md`, `draft-validation-report.md` | Counts and issues; link results; per drafted chapter the words, markers, arguments covered, findings cited and issues |

## What is checked

| Group | Codes | Rule |
|---|---|---|
| Outline | OUT-01 to OUT-11 | Unique, well-formed identifiers; parents exist; required fields present; valid strength and readiness; no dependency cycle between chapters |
| Research | RES-01 to RES-12 | Every Markdown document outside `report/` is inventoried once; paths exist; finding line ranges lie inside the file; cited headings exist verbatim; referenced documents exist |
| Trace | TRC-01 to TRC-06 | Rows point at real findings and outline items; every substantive section and argument has evidence or a registered gap; no document recommended for use is left uncited without explanation |
| Registers | EXH, GAP, CON, SYN | Exhibits attach to the outline and cite existing data; critical gaps carry a disclosure statement; open contradictions are tied to a gap; each synthesis combines at least two documents and states limitations and competing explanations. CON-06 (warning): an open contradiction has no primary-source re-read |
| Governing findings | GOV-00 to GOV-07 | GOV-00 (warning) a part has no governing file yet; GOV-01 a substantive argument in a part that has a file has no entry; GOV-02 the governing finding is not in the inventory; GOV-03 it is not traced to that argument as `supports` or `qualifies`; GOV-04 invalid evidence basis; GOV-05 (warning) no governing finding on an item that is not editorial and has no gap attached; GOV-06 (warning) the governing finding restates another or comes from a validation, synthesis, index or process-log document although a non-derivative supporting finding is traced; GOV-07 an entry is duplicated or names something that is not an argument |
| Evidence strength | STR-01, STR-02 | STR-01 an argument declares a strength above its ceiling; STR-02 (warning) a section or chapter declares a strength above the best ceiling among its arguments |
| Placements | PLC-01 to PLC-05 | Unknown chapter, part or `after`; the id is not a chapter; a chapter placed twice; `after` is not printed in the target part (a chapter relocated into that part is accepted); `after` references form a cycle |
| Publication risks | PRR-01 to PRR-05 | Unique ids; outline items exist; supporting and contrary references are finding, research or contradiction ids; valid category, disposition and strength; PRR-05, enforced once the register has entries: every outline item whose limitations contain "Named-party statement" is covered by an entry on the item, an ancestor or a descendant |
| Calculations | CAL-01 to CAL-04 | Outline items and references exist; input paths exist; valid status; unique ids |
| Drafts | DRF-01 to DRF-06 | A marker names a real outline item (01) and real findings (02); each cited finding is traced to that argument, with any relation (03); warnings when a draft never cites the governing finding of an argument it tags (04) or leaves a substantive argument of its chapter without a marker (05); the file name is a chapter id (06). Links in drafts go through the link rules |
| Loading | LOAD-01 | An optional canonical file exists but is not a valid JSON list |
| Links | LNK-01 to LNK-05 | Relative links, commit-pinned permalinks, line ranges and anchors in every Markdown file under `report/` |

`coverage-report.md` gives the counts; `link-validation-report.md` gives link results; `draft-validation-report.md` gives the state of each drafted chapter.

## How evidence strength is counted

Trace rows are not a measure of strength: the same evidence is often restated, summarised and re-checked in several documents. For each item the program reports three numbers.

1. **Rows**: every trace row.
2. **Independent supporting documents**: distinct research documents with a `supports` row at finding level, where the finding's `restates` is empty, the document type is not synthesis, validation-qa, process-log, index or plan-protocol, and the commercial scope is not internal-process. Document-level references without a finding are not counted.
3. **Of those, Echelon-commercial documents.**

The **strength ceiling** of an argument follows from the second number: none gives `low` (or `gap` when the item has no rows at all and a research gap is attached); one gives `medium`; two or more give the best `evidence_quality` among those documents. A section's or chapter's ceiling is the best ceiling among its substantive arguments. Any number of validation re-checks of the same evidence leaves the ceiling where it was. The ceiling is an upper bound from counting, not a judgement that the evidence is sound: an editor may declare less.

## How placement works

Outline identifiers are permanent. `canonical/placements.json` only says that a chapter is printed in another part, after a named chapter there or last. The chapter, with all its sections and arguments, appears in the target part's file under a line saying where it was relocated from; its original position keeps a short pointer. Links are generated from identifiers and resolve to the part file where the item is printed. The master outline, production queue and dependency table follow the same reading order. Part word totals follow placement, and the pointer's words stay with the original part. Trace rows, registers and `outline.json` are keyed by identifier and are unaffected.

## How dispositions are derived

A document's final disposition is computed, not asserted: an explicit override wins; otherwise a reviewer's "superseded" or "duplicated" stands; otherwise a document traced to a main-text item with a supporting, qualifying or contradicting relation is "used in the main report"; traced only to an appendix item, "used in an appendix"; traced only as context or method, "supporting evidence only"; untraced, the reviewer's label stands. A document that a reviewer recommended for the main report or an appendix and that nothing cites is reported as an orphan (TRC-06) until it is traced or given an override with a reason. The rule exists so that coverage cannot be raised by relabelling.

## What validation does not establish

1. **It checks structure, not truth.** The same holds for governing findings, strength ceilings and draft markers: they show that a named finding exists and is traced, not that it is read fairly. The program proves that a cited line range exists and that the heading is verbatim. It does not prove the finding is a fair reading of those lines. That rests on the reviewers, on spot checks recorded in the [independent review](../reviews/independent-review.md), and ultimately on human review that has not yet happened.
2. **One model family.** The underlying research, its validation waves, the inventory, the mapping and the reviews in `report/reviews/` were all produced by AI systems of one model family. Agreement among them is weaker evidence than agreement among independent reviewers. This is registered as a critical gap.
3. **Reading depth varied.** Reviewers read analytical documents in full and recorded where they sampled: long generated tables and model outputs, templated design documents, data dictionaries and method appendices. Each affected inventory record says so in its `limitations` field. Two batches were re-read after an initial partial pass.
4. **External links are not fetched.** URLs quoted from the research are counted but not retrieved; the research's own link-health records are inventoried.
5. **Data files are listed, not audited.** `evidence/data-artifact-inventory.csv` lists data files and where they are referenced; their contents were examined only where a finding or exhibit depends on them.
6. **Line anchors are pinned to the baseline commit.** If the research files change, the permalinks remain valid but relative links may drift; re-run `build` after rebasing the baseline.

## Changing the architecture

Edit the canonical files, run `build`, commit canonical and generated files together. To move the baseline, update `canonical/baseline.json`, re-run `build`, and resolve any RES-09 or RES-10 errors that the moved text produces.
