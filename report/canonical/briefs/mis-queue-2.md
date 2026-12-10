# Batch brief: mis-queue-2 (R-MIS-209 to R-MIS-239)

31 queue notes from `research/mission-2026-11-14`, 241 findings. All are desk research on public filings, first-party pages and DNS/portal observation. No interviews, no authenticated access, no contracts seen. Almost every note ends with a "Validation corrections (wave N) — governing" section that overrides its body; the inventory records the corrected position.

## 1. Most important findings

- **Payout is partly double-counted.** Pooled FY2021–24, ex-processors, aggregate DAF payout is 23.9% gross and 21.5% net of grants to other national sponsors (R-MIS-227-F01, F02). The FY2024 single-year triad is 25.9% aggregate, 22.8% ex-DAF-to-DAF, 12.7% median sponsor (R-MIS-214-F01, F02). Each figure needs its definition stated.
- **Sponsor-to-sponsor flows are large and lumpy.** SVCF→NPT $1.59bn, DAFgiving360→Fidelity $976.6m, BNY Mellon CGF→RCF $619.8m on termination (R-MIS-236-F02, F03, F05; R-MIS-227-F04). Schedule I gives one line per recipient, so the number of transfers is unobservable.
- **Account counts are dominated by near-empty workplace accounts.** Givinga and PayPal Giving Fund hold about 1.80m accounts with 0.03% of assets (R-MIS-209-F03); Givinga's 1.42m accounts average $1.37 and entered the record via an amended return (R-MIS-224-F01).
- **Ren's evidenced footprint is 27.8% of DAF assets, not "60%+".** $91.0bn of $327.87bn (R-MIS-238-F01, F02). NPT's whole $55.9bn book and 13 programme sites sit on one Ren-built codebase, with no Ren payment visible in any filing (R-MIS-230-F01, F02, F03).
- **Ren is losing community foundations.** 6 of 57 iPhi sponsors left since 2023 (conservative 5/57), 5 of 28 community foundations, mostly to Foundant (R-MIS-234-F01, F03; R-MIS-216-F03, F04).
- **Give Interactive is 99% owned by a competing sponsor and loss-making.** The Signatry Charitable Trust owns it; partnership losses were −$2.72m in CY2024; it will keep Vanguard Charitable's records (R-MIS-223-F01, F04, F08). Its "$40B+" is about 5% live (R-MIS-239-F01).
- **Fidelity's EFT-only rule is not in force.** Fidelity's pages say EFT is "not currently" required; the July 2026 date and its extension are secondary-sourced (R-MIS-222-F01, F02; R-MIS-231-F01). 67% of Fidelity grants go by EFT (R-MIS-231-F02).
- **No sponsor publishes a timing SLA, a void rate or escheat language** (R-MIS-231-F03, F05; R-MIS-228-F05; R-MIS-209-F08). Measured timing data are vendor-published (R-MIS-231-F04).
- **Sponsors charge nonprofits nothing; intermediaries do.** Benevity 2.99% plus check fees, DAFpay default 2.9% (R-MIS-228-F01; R-MIS-224-F05). AOGF paid Benevity $54.45m in FY3/2025 (R-MIS-233-F01; R-MIS-217-F01).
- **DAFpay runs on donor credentials, not sponsor APIs.** No sponsor is named as live on Chariot's provider API (R-MIS-231-F06, F07). Four top-10 sponsors' terms now bar credential sharing or automated access, and the donor bears the loss everywhere checked (R-MIS-235-F01, F02, F03; R-MIS-222-F04).
- **No contract defines an AI agent as a role**, and NPact's terms alone expressly ban third-party-initiated grants (R-MIS-229-F09; R-MIS-231-F08; R-MIS-220-F03).
- **Portability is not a published right.** No outbound transfer procedure, no history-export right, no donor data ownership (R-MIS-236-F01; R-MIS-235-F05; R-MIS-221-F01). NPT's documented Excel export is the exception (R-MIS-215-F05).
- **Core-platform spend is modest.** Observed vendor payments run $118k–$498k per sponsor (R-MIS-213-F01); MS GIFT pays RenPSG $14.93m for full administration (R-MIS-238-F04).
- **Disclosed fraud is payment redirection; the larger loss is platform insolvency.** One explicit fraud line in 5,272 returns; Flipcause left more than $29m owed to nonprofits (R-MIS-233-F04, F05, F08, F09).
- **Community-foundation ledgers are largely unknown.** Foundant is the count leader (361 of 803), but the ledger is named for only 21% of portal-layer assets (R-MIS-218-F02; R-MIS-225-F05; R-MIS-226-F01).
- **Vendor credit stress exists.** Bonterra's 2021 loan was amended with payment-in-kind interest and refinanced in 2025 (R-MIS-232-F02; R-MIS-216-F01).

## 2. Corrections and supersessions

- **NPT export.** R-MIS-221-F01 ("no top-10 sponsor documents machine-readable export") is overturned for NPT by R-MIS-215-F05. R-MIS-215 governs.
- **DAFpay Donor Terms date.** R-MIS-229 cites a search snippet (2025-01-01); R-MIS-222-F04 read the live terms (2025-09-24). R-MIS-222 governs.
- **Give displacement.** R-MIS-238's "about $6.5bn at risk" and its CCT/JCF listing are corrected by R-MIS-223-F02, F06 ($5.86bn; both are ex-Ren).
- **NPT white-label list.** R-MIS-234 names two programmes; R-MIS-230-F01 finds eight US and two UK. R-MIS-230 governs.
- **Bonterra debt.** R-MIS-232's body treats the 2027 loan as outstanding; wave 8 and R-MIS-216 show a 2025 refinancing.
- **Benevity cap.** R-MIS-233's body misreads the fee schedule; R-MIS-217-F02, F03 govern (only the $500 cap is waived for matches and securities).
- **Ledger rows.** R-MIS-226 is updated by R-MIS-225; donor-portal.org is GKCCF's own platform, not a vendor (R-MIS-226-F02).
- **SVCF "only contractual limit".** Replaced by four sponsors (R-MIS-235-F01).
- **Fidelity 67% EFT** is first-party, not secondary as R-MIS-224 says (R-MIS-231-F02).
- **DAFCP faculty finding** in R-MIS-213 is superseded by `research/dafcp-investigation-2026-11-20/04-industry-relationships-and-influence-map.md`.
- **crt.sh.** All certificate-only dates are unverified leads under `compliance-note-crtsh-robots.md`.

## 3. Contradictions and unresolved disagreements

- **Fidelity→Johns Hopkins FY2024.** R-MIS-227's table shows $273.1m; wave 6 in R-MIS-237 says the filed figure is $95.5m. Unresolved; check the XML.
- **Fidelity data export.** Program Guidelines give view-only rights (R-MIS-222-F03); the License Agreement permits third-party export (R-MIS-235-F05). No live feature found.
- **DAFpay credentials.** The privacy policy says credentials are "not stored" and also describes "segmented storage of all Credentials" (R-MIS-222-F05).
- **CCT.** Give production host versus a GiftingNetwork portal; coexistence is a hypothesis (R-MIS-237-F04; R-MIS-219-F05).
- **NPact owner.** Unconfirmed; NPact's own documents disagree on entity form (R-MIS-225-F06; R-MIS-226-F03).
- **Ren's scale figures** do not reconcile with each other (R-MIS-234-F08).
- **$86m ImpactAssets→GiveClear.** Read as the AssetMark book in R-MIS-239-F03; kept "inferred" with complicating facts in R-MIS-229-F06.

## 4. Convention mistaken for necessity

- **Paper checks.** Treated as habit, but Fidelity's retreat from a hard cutoff suggests nonprofit enrolment is a real constraint (R-MIS-231-F10). Conversely, check-only programmes at DAFgiving360 and BofA CGF are sponsor choices (R-MIS-236-F08).
- **Form 990 vendor invisibility is a filer's choice.** Cleveland Foundation lists Stellar; NPT lists nothing (R-MIS-230-F04; R-MIS-234-F05).
- **"A portal implies its ledger" is false.** (R-MIS-226-F04; R-MIS-225-F04; R-MIS-234-F07).
- **Cash-only DAF-to-DAF transfer is convention.** Fidelity sent $271.4m in kind (R-MIS-236-F06).
- **Software and administration are bought separately** by large sponsors (R-MIS-238-F06, F03).
- **Contract bans on third-party access are overridable** by an Order Form or SOW (R-MIS-231-F08; R-MIS-220-F01).

## 5. Cross-disciplinary insights (all *inference*)

- *Inference:* The channel carrying DAFpay volume rests on a donor warranty that sponsors' own terms negate, with the donor bearing losses and Chariot's liability capped at $1,000. This is a legal exposure more than a technical one. Constituents: R-MIS-231-F06, R-MIS-235-F02, F03, R-MIS-222-F04, R-MIS-229-F07.
- *Inference:* Headline payout, sponsor "grants to charities" releases and account counts all overstate activity in the same direction, because transfers and near-empty accounts are counted. Constituents: R-MIS-227-F01, R-MIS-237-F08, R-MIS-209-F03, R-MIS-224-F01.
- *Inference:* Concentration risk is under-measured because the largest dependency (NPT and Goldman on Ren) is invisible in filings, while Ren's revenue is itself concentrated in two customers. Constituents: R-MIS-230-F03, F07, R-MIS-238-F05, R-MIS-212-F02.
- *Inference:* The main vendor alternatives carry their own continuity risk: Give depends on a charity funding losses, Bonterra carried stressed debt, NPact's owner is unknown. Constituents: R-MIS-223-F01, R-MIS-232-F02, R-MIS-225-F06.
- *Inference:* Nonprofits pay for data, not payment. DAFpay's fee buys attribution while money still moves on the sponsor's free rail; staff reconciliation time is the unmeasured cost. Constituents: R-MIS-224-F06, F07, R-MIS-228-F04.
- *Inference:* Labour-saving cases for automation are understated at large nationals (rates $60–85/hour) but the controls that matter are payee-change controls. Constituents: R-MIS-232-F06, F07, R-MIS-233-F05, R-MIS-210-F01.

## 6. Evidence gaps

- No executed vendor contract, price list or Ren fee at NPT, Goldman or BofA.
- No grant-timing, void, reissue or fraud rates from any sponsor; no time-and-motion data on nonprofit reconciliation (the R-MIS-224-F06 cost model is assumption-driven).
- No probability-sample survey of DAF donors or advisers (R-MIS-210-F06).
- DAFgiving360's site was unreadable throughout; its rail and export status rest on a 2024 PDF.
- Ten of the top 20 sponsors' terms unread; state-filed audits not retrieved (R-MIS-236-F07).
- FY2026 returns (Fidelity outlier, post-hold flows, Vanguard–Give payments) not yet filed (R-MIS-227-F06, F08).
- General ledgers at SVCF, NCF, Oregon CF, Boston and others (R-MIS-225-F02).
- Composition of every large DAF-to-DAF line.

## 7. Commercial-bias flags

- The batch is classed independent-industry; no document argues for a product. The bias is in question selection: agent controls, third-party access clauses, export rights and AI labour economics recur because they bear on a new entrant's design (R-MIS-220-F08; R-MIS-232-F07; R-MIS-235-F04).
- "Reading" paragraphs often frame incumbent weakness (Ren attrition, single point of failure) on small numbers; R-MIS-234's counts are 5–6 exits.
- Vendor-sourced figures need labelling: Chariot's check-delay study and "80%" claims come from the seller of the competing rail (R-MIS-231-F04; R-MIS-213-F06); Ren's and Give's scale claims are marketing (R-MIS-238-F01; R-MIS-239-F01).
- Legal conclusions (DAFpay warranty "cannot be true") are researcher readings, not counsel's.

## 8. Exhibit candidates

- Gross versus net payout by segment and year: `data/mission-2026-11-14/net-payout-summary.csv`, `net-payout-by-sponsor.csv`.
- Largest sponsor-to-sponsor flows matrix: `daf-to-daf-flows-990.csv`.
- Ren numerator waterfall against the 60% claim: `form990-top-contractors.csv`, `dafrc-sponsor-schedule-d-fy2019-2024.csv`.
- iPhi tenant census and exits: `ren-iphi-tenant-census.csv`, `ren-iphi-attrition-summary.json`.
- NPT GivingPoint programme map: `npt-givingpoint-programs-2026.csv`.
- Community-foundation vendor and ledger shares: `cf-vendor-map-by-ein.csv`, `cf-ledger-families-2026.csv`.
- Nonprofit receiving-terms panel and cost per $1,000 by rail: `nonprofit-side-panel-2026.csv`, `nonprofit-receipt-cost-by-rail.csv`.
- Sponsor terms on credentials, automation and export: `sponsor-terms-clauses-2026.csv`, `sponsor-transfer-portability-terms-v2.csv`.
- Processor platform take as a share of grants: `processor-vendor-economics-990.csv`.
- Vendor debt terms and marks: `bdc-loans-daf-ecosystem.csv`.
- Loaded labour rate by sponsor size: `sponsor-salary-per-employee.csv`.
- Give Interactive tenant timeline: `give-interactive-client-timeline.csv`.
