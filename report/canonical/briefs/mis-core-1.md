# Batch brief: mis-core-1

Twenty-two documents from `research/mission-2026-11-14/` (mission plan, FINAL-STATUS, AI economics v1 and v2, AI governance, entrant simulation, analyst landscape, breadth scan, timelines, complaints, failed ventures, buyers, full Form 990 harvest, and process or compliance notes). 164 findings recorded. Several documents carry end-of-file "governing" correction sections that override their own body text; the inventory records the governed version.

## 1. Most important findings

- **Market totals need two corrections, and they pull in different directions.** Replacing DAFRC's imputed rows with filed Form 990 values lowers FY2024 assets to $323.27bn (-1.4%), raises grants to $66.44bn and cuts accounts by 7.8% (R-MIS-132-F01, F02, F03). Netting DAF-to-DAF transfers then lowers grants to $58.41bn and payout to 22.8% from 25.9% gross (R-MIS-002-F02).
- **Most "accounts" are not donor accounts.** Pass-through processors hold roughly four fifths of accounts and under 1% of assets (R-MIS-002-F03, R-MIS-085-F10); PayPal's account count alone was over-imputed by about 314,000 (R-MIS-132-F02).
- **DAFRC misses sponsors, not money.** About 410-540 small filers a year sit outside it, adding under 0.5% of assets but 27-37% to the sponsor count; SDG Impact Fund's self-reported $10.1bn is the one large omission (R-MIS-132-F05, F06).
- **Ren's "more than half of DAF assets" is not reachable on public evidence.** Technology footprint is about 28% of assets; Form 990 payments evidence 14.8% in any year and 9.2% in the latest return (R-MIS-002-F04, R-MIS-132-F07). Most small sponsors list no contractor at all (R-MIS-132-F08).
- **The sponsor cannot be bought; the vendor can.** Commercial control runs through owning the administrator, an affiliated sponsor under service agreements, or a sponsor-of-record contract (R-MIS-131-F01). RCF passes 98% of fundholder admin fees to Ren (R-MIS-002-F05, R-MIS-001-F05).
- **Private equity owns the two administration platforms, and common ownership has not produced captive distribution** (R-MIS-131-F02, F03; R-MIS-088-F03). Wealth platforms add DAFs by contract, not acquisition (R-MIS-131-F04).
- **Documented exits of DAF-technology startups are acquisitions by Ren, Foundation Source or TIFIN**; no acquirer disclosed the fate of code or customers (R-MIS-130-F02, R-MIS-088-F04).
- **Charitable money was lost only where one operator held unsegregated donor funds** (Ammado, Flipcause, SDG Impact Fund); no closure was traced to technology, AI or regulation (R-MIS-130-F03, F09).
- **Complaints: the fixable layer is larger, the structural layer is more severe.** 117 fixable against 47 structural records; all five critical records are structural (R-MIS-095-F03). Rankings are venue artefacts and no sponsor's rate is comparable with another's (R-MIS-095-F02, F10).
- **No donor suit against a major sponsor has succeeded** (R-MIS-095-F04, R-MIS-002-F09); the largest dispute concerned liquidation of donated stock, not grants (R-MIS-095-F05).
- **The 2026 SPLC grant holds are the first discretion dispute to produce organised calls to switch sponsors and a 16-attorney-general letter**; outflows are unmeasured (R-MIS-095-F06).
- **AI economics: model inference is nearly free relative to labour, yet AI on the existing workflow rarely pays.** About $0.45 of inference against $83 of labour per heavy review (R-MIS-003-F01), but the labour pool per grant is only about $8 at large nationals (R-MIS-004-F01) and one AI project costs about 5.4 times a small community foundation's IT line (R-MIS-004-F04). After calibration AI assistance wins no process outright (R-MIS-002-F08).
- **AI governance: eligibility should be a deterministic lookup, and AI may add a flag but never clear one** (R-MIS-005-F02, F07). Agentic risk is arriving from the donor side, upstream of the sponsor (R-MIS-005-F05).
- **Community foundations are not one segment** and cost about 4.4 times the nationals per DAF dollar (R-MIS-085-F05, R-MIS-002-F07).
- **About one in seven to one in five grant dollars at the big nationals goes to other DAF sponsors or community foundations** (R-MIS-085-F08).
- **No analyst firm covers DAF platforms as a category, and adviser education is largely sponsor-funded** (R-MIS-007-F01, F08).

## 2. Corrections and supersessions

- **FINAL-STATUS.md** stacks superseded count tables above its governing block; only the PR #74 block is current (R-MIS-002-F01). Cite underlying documents, not FINAL-STATUS.
- **AI economics v1** ("AI ranks last in all 16 processes") was shown by red team to be forced by assumptions (R-MIS-003-F03, F04); v2 and `gap19-ai-calibration.md` replace it.
- **Entrant simulation**: "Recommended entry: Strategy 3" was downgraded to "preferred research probe" (R-MIS-006-F07).
- **Analyst landscape**: the "61% versus 6%" adviser statistic is 2018 data, not 2026 (R-MIS-007-F03).
- **Breadth scan**: non-standard grant shares of 2.5-20% (R-MIS-085-F07) are superseded by the exception proxy of 7.76% of lines and 11.61% of dollars (R-MIS-002-F06).
- **Timelines**: announced-versus-delivered 15/10/12/2 (R-MIS-088-F01) was refreshed to 17/11/9/2; the Charityvest rail switch is "transitioning".
- **Complaints**: Peterson v. WaterStone is pending, not dismissed (R-MIS-095-F04); "no denominators" was later revisited in `gap19-complaints-with-denominators.md`.
- **Failed ventures and buyers**: Flipcause reserve and title wording softened; Giving Block upfront is $53.3m; Bain is a "significant shareholder" of Ren after 2025 (R-MIS-130-F05, R-MIS-131-F03).
- **990 harvest**: Ren's 14.8% is cumulative, not a current floor (R-MIS-132-F07).
- **crt.sh**: Give Interactive client assets, lapsed tenants and DonorSphere tenants were restated (R-MIS-094-F02, F03, F05); adviser-fee caps corrected (R-MIS-092-F01).

## 3. Contradictions and unresolved disagreements

- Payout: 25.9% gross (R-MIS-132-F04) against 22.8% netted (R-MIS-002-F02) and 19.0-21.5% in an earlier wave (R-MIS-092-F03). The methods differ; the report must pick one and show the bridge.
- Fidelity Charitable "electronic-only from July 2026": Chariot and a forum-quoted notice against Fidelity's own nonprofit page (R-MIS-002-F10, R-MIS-088 and R-MIS-095 contradictions).
- Ren's public metrics conflict with each other, including SOC 2 type (R-MIS-088-F05, R-MIS-002-F11).
- Foundant: "700+ community foundations" claimed, 361 measured (R-MIS-085-F04, R-MIS-092-F02).
- Seven conflicts were deliberately left open at consolidation (R-MIS-092-F04).
- Whether asset-based fees slow grants: asserted as an incentive elsewhere; the complaint corpus finds no supporting record (R-MIS-095 contradiction entry).

## 4. Convention mistaken for necessity

- The 0.60% first-tier admin fee is a shared convention, not a cost-derived price (R-MIS-088-F07).
- Paper checks persist by habit on both sides and cause voids, address failures and lost attribution (R-MIS-095-F09).
- Per-grant re-verification of charity status, when IRS bulk data is monthly (R-MIS-003-F06, R-MIS-005-F07).
- Counting accounts as donors, and quoting aggregate payout without its denominator (R-MIS-007-F06, F07).
- Treating "community foundation" as a single segment (R-MIS-085-F05).
- The statutory minimum for a DAF business is six elements; most of the rest is practice (R-MIS-006-F01, F02).

## 5. Cross-disciplinary insights

- *Inference.* Money is lost at the custody and title layer, while complaints and AI pilots cluster at the interface layer; the industry's visible problems and its catastrophic ones are in different places (R-MIS-130-F03, R-MIS-095-F03, R-MIS-005-F08).
- *Inference.* Since courts give donors no remedy, the working accountability mechanisms are attorneys general, press and exit, which makes portability the practical consumer protection (R-MIS-095-F04, F06; R-MIS-002-F09).
- *Inference.* The vendor fee-share (98% at RCF) is what private equity underwrites, so vendor concentration and sponsor independence are one question (R-MIS-131-F02, R-MIS-002-F05, R-MIS-130-F02).
- *Inference.* AI's business case is strongest where governance cost is highest, and weakest where redesign without AI works (R-MIS-005-F10, R-MIS-004-F06).
- *Inference.* The data that would settle vendor share (who runs which sponsor) is absent from filings by design of the $100k top-five rule (R-MIS-132-F08, R-MIS-094-F06).

## 6. Evidence gaps

- No sponsor publishes handling effort, exception rates or cost by process (R-MIS-003-F02, R-MIS-001-F03).
- No complaint denominators in this batch; no outflow data after the SPLC holds (R-MIS-095-F06, F10).
- No sponsor failure base rate; fate of acquired codebases unknown (R-MIS-130-F02, F11).
- No DAF-specific deal multiples; Ren's revenue is not public (R-MIS-131-F05).
- BSA/AML applicability to standalone sponsors, and an AI agent's legal status as adviser, are open (R-MIS-005-F04, F06).
- Thin coverage of Candid, OneAscent, Pave, SEI and TIAA; no vendor publishes a scoped SOC report (R-MIS-093-F02, F04).
- All validation is cross-agent within one model family; no human expert or primary interview evidence (R-MIS-002 limitations).

## 7. Commercial-bias flags

- `ai-native-entrant-simulation.md` is written for the owner's entry decision (echelon-commercial); only its statutory-minimum table is independent (R-MIS-006-F01).
- The mission's task-ranking formula includes a "commercial impact" term, which shaped what was researched (R-MIS-001-F04).
- Section 7 of the failed-ventures document and the buyer shortlist are entrant or seller framing (R-MIS-130-F10, R-MIS-131-F08).
- AI economics v1 and v2 carry an "entrant reading" (R-MIS-004-F07).
- The quadrant's forward-capability axis rewards agreement with the repo's redesign thesis (R-MIS-129 limitations).

## 8. Exhibit candidates

- Published versus corrected DAFRC totals, FY2020-24: `data/mission-2026-11-14/dafrc-corrected-market-totals.csv`.
- Sponsors outside DAFRC by year: `data/mission-2026-11-14/non-dafrc-daf-filers-summary.csv`.
- Vendor footprint from Form 990: `data/mission-2026-11-14/vendor-footprint-from-990.csv`.
- Ownership and rail timeline: `data/mission-2026-11-14/company-timeline-events.csv`; announced versus delivered: `data/mission-2026-11-14/announced-vs-delivered-refresh-2026-11-19.csv`.
- Complaints by category with and without App Store, and structural versus fixable: `data/mission-2026-11-14/daf-user-complaints-corpus.csv`.
- Failure and exit outcomes: `data/mission-2026-11-14/failed-daf-startups.csv`.
- Who owns what (deal table): `data/mission-2026-11-14/daf-interested-firms.csv`.
- AI break-even by sponsor size: `data/mission-2026-11-14/ai-economics-v2-results.csv`.
- Admissible versus DNS-only vendor-client evidence: `data/mission-2026-11-14/crtsh-claims-resourcing.csv`.
