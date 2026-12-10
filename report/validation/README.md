# Validation

The report architecture is held as data in `report/canonical/` and turned into the registers, outline and reports by one F# program, `ReportArchitecture`. The same program checks the data. Nothing under `report/evidence/`, `report/outline/`, `report/exhibits/exhibit-register.csv`, `report/planning/research-gaps.md`, `report/planning/chapter-production-queue.md`, `report/reviews/cross-disciplinary-synthesis.md` or the two `*-report.md` files here is edited by hand.

## Running it

Requires the .NET SDK version in `ReportArchitecture/global.json`.

```bash
# unit tests of the rules
dotnet run --project report/validation/ReportArchitecture/tests/ReportArchitecture.Tests -c Release

# regenerate every derived file and print issues
dotnet run --project report/validation/ReportArchitecture/src/ReportArchitecture -c Release -- build .

# verify without writing: fails on any error or any stale generated file
dotnet run --project report/validation/ReportArchitecture/src/ReportArchitecture -c Release -- check .
```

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

## What is checked

| Group | Codes | Rule |
|---|---|---|
| Outline | OUT-01 to OUT-11 | Unique, well-formed identifiers; parents exist; required fields present; valid strength and readiness; no dependency cycle between chapters |
| Research | RES-01 to RES-12 | Every Markdown document outside `report/` is inventoried once; paths exist; finding line ranges lie inside the file; cited headings exist verbatim; referenced documents exist |
| Trace | TRC-01 to TRC-06 | Rows point at real findings and outline items; every substantive section and argument has evidence or a registered gap; no document recommended for use is left uncited without explanation |
| Registers | EXH, GAP, CON, SYN | Exhibits attach to the outline and cite existing data; critical gaps carry a disclosure statement; open contradictions are tied to a gap; each synthesis combines at least two documents and states limitations and competing explanations |
| Links | LNK-01 to LNK-05 | Relative links, commit-pinned permalinks, line ranges and anchors in every Markdown file under `report/` |

`coverage-report.md` gives the counts; `link-validation-report.md` gives link results.

## How dispositions are derived

A document's final disposition is computed, not asserted: an explicit override wins; otherwise a reviewer's "superseded" or "duplicated" stands; otherwise a document traced to a main-text item with a supporting, qualifying or contradicting relation is "used in the main report"; traced only to an appendix item, "used in an appendix"; traced only as context or method, "supporting evidence only"; untraced, the reviewer's label stands. A document that a reviewer recommended for the main report or an appendix and that nothing cites is reported as an orphan (TRC-06) until it is traced or given an override with a reason. The rule exists so that coverage cannot be raised by relabelling.

## What validation does not establish

1. **It checks structure, not truth.** The program proves that a cited line range exists and that the heading is verbatim. It does not prove the finding is a fair reading of those lines. That rests on the reviewers, on spot checks recorded in the [independent review](../reviews/independent-review.md), and ultimately on human review that has not yet happened.
2. **One model family.** The underlying research, its validation waves, the inventory, the mapping and the reviews in `report/reviews/` were all produced by AI systems of one model family. Agreement among them is weaker evidence than agreement among independent reviewers. This is registered as a critical gap.
3. **Reading depth varied.** Reviewers read analytical documents in full and recorded where they sampled: long generated tables and model outputs, templated design documents, data dictionaries and method appendices. Each affected inventory record says so in its `limitations` field. Two batches were re-read after an initial partial pass.
4. **External links are not fetched.** URLs quoted from the research are counted but not retrieved; the research's own link-health records are inventoried.
5. **Data files are listed, not audited.** `evidence/data-artifact-inventory.csv` lists data files and where they are referenced; their contents were examined only where a finding or exhibit depends on them.
6. **Line anchors are pinned to the baseline commit.** If the research files change, the permalinks remain valid but relative links may drift; re-run `build` after rebasing the baseline.

## Changing the architecture

Edit the canonical files, run `build`, commit canonical and generated files together. To move the baseline, update `canonical/baseline.json`, re-run `build`, and resolve any RES-09 or RES-10 errors that the moved text produces.
