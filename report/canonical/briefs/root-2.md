# Batch brief: root-2

Scope: 92 documents (R-ROOT-027 to R-ROOT-082, R-DAT-001 to 004, R-DOC-001 to 029, R-GOV-001/002, R-SRC-001); 348 findings. Roughly a third of the documents (the `docs/` product specifications) are Echelon design, not industry evidence.

## 1. Most important findings

- **Revised industry totals.** DAFRC's revised FY2024 figures: 1,512 sponsors, about 3.59 million accounts, $327.87bn assets, $90.57bn contributions, $64.60bn grants (R-ROOT-030-F01). The account total is not a proxy for the institutional software market (R-ROOT-037-F02).
- **Account behaviour is uneven.** In the DAFRC account-level study 78% of accounts granted and about 22% did not over three years (R-ROOT-030-F03); only 9% of surveyed donors had an outside adviser managing investments (R-ROOT-030-F05).
- **One audited sponsor-to-vendor money flow exists.** RCF paid Ren $7.51m (2020) rising to $19.23m (2024), at 95% then 98% of individual-fundholder administrative fees (R-ROOT-064-F01, F02). RCF reports zero employees (R-ROOT-061-F01).
- **A second, validated flow:** Charityvest paid a $653,137 "platform fee" in TY2024 and its President is a Foundation Source officer paid by Foundation Source (R-ROOT-074-F01).
- **Form 990 expense lines do not reveal technology vendors** (R-ROOT-074-F03, F04); no vendor-wide profitability ranking is defensible (R-ROOT-079-F03).
- **Published contract terms create exit risk.** Ren's MSA auto-renews with 60 days' notice (R-ROOT-062-F01); iPhi gives a 15-day post-termination data window (R-ROOT-067-F01); the return clause covers only customer-provided materials (R-ROOT-068-F01). TIFIN and Chariot terms are similar in kind (R-ROOT-072-F02, F03, F04).
- **No public retention metric** exists for Ren, TIFIN Give or Chariot (R-ROOT-072-F06).
- **No independent SOC 2 report has been seen for any platform or sponsor** (R-ROOT-073-F01; R-DOC-007-F01).
- **No published exception rates or review labour costs** exist for grant vetting; vendor percentages must not be converted into them (R-ROOT-028-F01, F07).
- **Ownership has consolidated under private equity**: Ren (Bain/Valeas, Great Hill) and Foundation Source (GTCR roll-up) (R-ROOT-062-F03, R-ROOT-042-F02, R-ROOT-046-F01).
- **A sponsor has failed**: National Heritage Foundation entered Chapter 11 in 2009 (R-ROOT-046-F02).
- **Large-sponsor primary data**: Goldman's wealth-management DAF (R-ROOT-045-F01), NPT Schedule D (R-ROOT-049-F01), Vanguard Charitable audited FY2025 and full fee schedule (R-ROOT-080-F01, F03).
- **2026 tax rules narrow DAF advantage for some donors**: 0.5%-of-AGI floor, a nonitemiser deduction that excludes DAF contributions, and no larger deduction than an equal direct gift (R-ROOT-038-F01, F02; R-ROOT-082-F03).
- **Tax-opportunity software is unverified**: TIFIN has the stronger public claim, but zero of 18 test cases were run against any vendor (R-ROOT-077-F01; R-ROOT-082-F01).
- **Payment rails are converging** on PayPal, Stripe and ACH at the largest sponsors (R-ROOT-029-F02, F05); Chariot now serves both the TIFIN/GiveClear and Foundation Source/Charityvest stacks (R-ROOT-075-F02).
- **Direct technical observation corroborates platform tenancy**: certificate logs show Give Interactive environments for Vanguard Charitable, ImpactAssets, Thrivent and others (R-DAT-003-F01).

## 2. Corrections and supersessions

- Validation wave 1 (2026-11-14) notes are appended to several documents and govern over body text: Ren provides administration, not technology only, and the $2.9bn Edward Jones figure is unverifiable (R-ROOT-039-F04, F05); the RCF fee share applies to individual-fundholder administrative fees only (R-ROOT-064-F02); Kump's role and the $653,137 fee (R-ROOT-074-F01); Charityvest self-reported figures do not reconcile to its 990 (R-ROOT-075-F03); SOC 2 statements are Ren's own boilerplate, not AEF attestations (R-ROOT-073-F02).
- The SOC 2 assessment first over-corrected by dismissing all Ren Type II claims as belonging to tryren.com, then reversed (R-ROOT-072-F08, R-ROOT-073-F03). Line 43 of that file still carries the old wording.
- 2024 forum complaints about Vanguard Charitable do not describe its 2026 platform (R-ROOT-029-F01).
- Tax test fixture X03 was internally inconsistent and was revised (R-ROOT-082-F05); the protocol table still shows the old $3k floor.
- Records marked partially superseded: R-ROOT-052 (by 053), 069 (by 064), 031 (by 059), 073, 074, 075.

## 3. Contradictions and unresolved disagreements

- **Charityvest vendor payment**: "no payment verified" in the ecosystem and pilot documents versus the $653,137 fee (R-ROOT-074). The fee governs; the payee is still unnamed.
- **FY2024 contributions**: DAFRC $90.57bn versus Urban Institute $89.6bn (R-ROOT-030-F02). Unresolved.
- **NPT**: 20,691 accounts (Schedule D) versus 20,561 (annual report); $6.415bn versus $6.44bn grants (R-ROOT-049). Schedule D is the filing.
- **Ren scale claims** vary by page: $200bn+ versus $175bn+, 1.7m to 2.2m grants, "60% of DAF assets", iPhi "30% of the market" (R-ROOT-070-F04, R-ROOT-040-F04, R-ROOT-067-F04). None has a denominator.
- **RCF grant approval cadence**: weekly, daily or "over half instant" depending on document (R-ROOT-066-F01).
- **Ren legal entity**: Renaissance Acquisition Company LLC (audit) versus Renaissance Administration LLC (990) (R-ROOT-061-F03, R-ROOT-068-F02).
- **Provider failures**: the technology audit found no failed core DAF administrator (R-ROOT-033-F08) while the lifecycle ledger documents a failed sponsor (R-ROOT-046-F02). These concern different entity types.
- **UBS** appears in an RCF circular but not in the Ren distribution table (R-ROOT-066-F04).

## 4. Convention mistaken for necessity

- Treating the DAF as the tax-efficient default: capital-gain avoidance is available on direct in-kind gifts too (R-ROOT-038-F02, R-ROOT-076-F02).
- Treating vendor SOC 2 statements as sponsor assurance: a named dependency does not extend attestation, and SOC 1 is the relevant report for fund accounting (R-DOC-007-F02, F03).
- Assuming the portal owner is the accountable party (R-ROOT-078-F01).
- Assuming best practice is law: the owner's own specification requires each requirement to carry an authority class (R-DOC-006-F02), and warns against blanket prohibitions on memberships or pledges (R-DOC-018-F02).
- Assuming a 98%-of-fees outsourcing arrangement or zero-employee sponsor is structurally required; it is one sponsor's related-party choice (R-ROOT-061-F01, R-ROOT-064-F01).

## 5. Cross-disciplinary insights

- *Inference:* Sponsor independence is economically thin where the vendor receives almost all administrative fees, staffs the sponsor and controls the data-return clause. Constituents: R-ROOT-064-F01, R-ROOT-061-F01, R-ROOT-068-F01, R-ROOT-074-F07.
- *Inference:* The same pattern (vendor officer on sponsor board, vendor-paid fee) now appears at two stacks, so it may be a structural feature of platform-sponsored DAFs rather than an RCF peculiarity. Constituents: R-ROOT-074-F01, R-ROOT-074-F06, R-ROOT-061-F01.
- *Inference:* Chariot is becoming a shared payment dependency across competing platforms, so payment-layer concentration may exceed platform-layer concentration. Constituents: R-ROOT-075-F02, R-ROOT-070-F01, R-ROOT-072-F03.
- *Inference:* Because 2026 rules reduce the deduction case for smaller and nonitemising donors, growth in account counts from donation processors may not translate into fee-bearing balances. Constituents: R-ROOT-038-F01, R-ROOT-037-F02, R-ROOT-082-F03.
- *Inference:* Switching cost sits mainly in history and reconciliation, not the portal; AEF's two migrations and the 15-day export window point the same way. Constituents: R-ROOT-046-F03, R-ROOT-067-F01, R-ROOT-072-F05.

## 6. Evidence gaps

- No signed contracts, invoices or vendor financial statements (R-ROOT-072, R-ROOT-079).
- No operational data: exception rates, rail mix, reconciliation match rates, cycle times (R-ROOT-028-F01; R-DOC-017-F02).
- Charityvest and GiveClear FY2024 audits were not retrieved (R-ROOT-074).
- No interviews with sponsors, advisers or nonprofits anywhere in this batch.
- Pre-2021 history is deliberately deprioritised by owner direction (R-DAT-001-F01).
- Regulatory status of the proposed section 4966 rules should be rechecked (R-DOC-015-F03).

## 7. Commercial-bias flags

- R-ROOT-036/037 and R-ROOT-079 apply the owner's Clarity/EDF frameworks; R-SRC-001 states the validator checks consistency, not truth.
- "Defensible entrant" passages (R-ROOT-065-F06, R-ROOT-066) and the hypothesis that deterministic exception handling beats AI vetting (R-ROOT-078-F04) align with the owner's product design (R-DOC-008).
- R-ROOT-042 ranks competitors by comparability with Ren and TIFIN.
- The K2D nonprofit study was produced with Chariot (R-ROOT-030-F07); DAFRC is funded in part by NPT and Ren (R-ROOT-052-F02).
- All R-DOC product specifications are untested proposals; their commercial hypotheses (R-DOC-026-F01) are not evidence of demand.

## 8. Exhibit candidates

- RCF to Ren payment series: `data/rcf-ren-audited-admin-payments-2020-2024.csv`.
- Contract clause comparison: `data/ren-public-contract-clauses-2026.csv`, `data/switching-cost-control-matrix-2026.csv`.
- Sponsor expense categories: `data/sponsor-expense-category-comparison-2024.csv`; governance scorecard: `data/sponsor-governance-controls-2026.csv`.
- Sponsor benchmarks: `data/expanded-sponsor-activity-benchmarks-2026.csv`; Vanguard fee tiers (R-ROOT-080-F03).
- Market map and relationships: `data/expanded-daf-market-map-2026.csv`, `data/expanded-ecosystem-relationships-2026.csv`.
- Lifecycle and failures: `data/historical-daf-lifecycle-events-2011-2026.csv`, `data/technology-provider-exits-and-incidents-2026.csv`, `data/national-heritage-foundation-filing-trajectory-2014-2022.csv`.
- Tax illustrations: `data/donor-tax-personas-2026.csv`, `data/tax-opportunity-test-cases-2026.csv`.
- Diagrams: nine-stage workflow (`docs/workflow.md`), control-boundary table (`research/technology-control-map.md`), nine-role taxonomy (`docs/classification-framework.md`).
- Platform tenancy from certificate logs: `data/watchlist-snapshots/reports/2026-11-14.md`.
