# Visualization requirements

The [exhibit register](exhibit-register.csv) lists each exhibit with its purpose, data, method and readiness. This document sets the rules every exhibit follows. The register is generated from `report/canonical/exhibits.json`; change exhibits there.

## Purpose test

An exhibit is kept only if it does one of four things better than a sentence: shows a structure (roles, flows, ownership), shows a comparison across many units (sponsors, rails, states), shows a change over time, or shows how a headline figure decomposes. Decorative charts are not produced.

## Rules for every exhibit

1. **Title states the finding**, not the topic: "Three processors hold most accounts and almost no assets", not "Accounts by sponsor".
2. **Caption carries the basis**: source, fiscal year, population, definition, and the count of units ("48 of the top 50 sponsors").
3. **Claim class is marked.** Exhibits built on modelled data carry the words "Modelled; no input measured" in the title area, not only in a footnote. Exhibits built on vendor statements carry "Vendor claim".
4. **Evidence tiers are drawn, not footnoted.** Where a total combines confirmed and inferred components (vendor share is the main case), the components are separate visual elements.
5. **Small counts are shown as counts.** No percentage is plotted on a base under 30.
6. **Ranges are shown as ranges.** Estimates with intervals are drawn with them.
7. **No names of private individuals** in any exhibit or its published data. Datasets flagged in GAP-006 are aggregated before use.
8. **No ranking of named sponsors on complaint or service data.**
9. **Colour is not the only carrier of meaning**; exhibits remain legible in greyscale and meet WCAG 2.1 AA contrast.
10. **Each exhibit is reproducible**: the data file path at the pinned commit, the transformation and the chart specification are recorded beside it.

## Forms

| Purpose | Preferred form | Avoid |
|---|---|---|
| Decomposition of a headline (accounts, vendor share) | Waterfall | Pie |
| Flows between roles | Sankey with netted and gross shown | Unlabelled arrows |
| Comparison of terms or rules across sponsors | Matrix with text cells | Traffic-light scoring without stated criteria |
| Trend | Line with direct labels | Dual axes |
| Distribution (sponsor size) | Histogram on a log scale, stated | Mean-only bars |
| Ownership and control | Network diagram with relationship type on the edge | Logo collage |

## Production states

`ready` means the data file exists at the baseline and the governing figures are settled. `ready-with-caveats` means the exhibit can be drawn but the caption must carry a stated limitation or a small extraction step is needed. `needs-research` means a registered gap must close first; the gap is named in the register's additional-work column.

## Data handling

Exhibit data are read from the research repository at the commit recorded in `report/canonical/baseline.json`. Where the research note contains a table that has no dataset, the first production step is to extract it into a CSV with a provenance header; the register marks these cases.
