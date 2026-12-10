# Batch brief: ain (research/ai-native-daf-enterprise)

104 documents, 357 findings. The package is a design for a hypothetical AI-native DAF enterprise. About four-fifths is venture design, plans and indexes; a small set of documents contains original industry evidence or independent quality review. Industry facts elsewhere in the package are restated from the industry report and mission research and must not be counted as separate corroboration.

## 1. Most important findings

- Recipient recurrence, measured on public filings: 71.3% of FY2023 Schedule I lines and 77.2% of dollars from 48 top-50 sponsors went to a charity another top-50 sponsor also funded; a shared record would avoid 51.3% of sponsor-recipient verifications (R-AIN-096-F01, F03).
- That reuse depends on join order: the second joiner reuses 69.4% of lines if large sponsors join first, 4.3% if small ones do (R-AIN-096-F03). Fidelity alone holds 54% of distinct recipients (R-AIN-096-F04).
- Costly verification recurs unevenly: fiscal-sponsor hosts 82.1% avoidable, recipients absent from the IRS master file 29.8%; foreign recipients cannot be tested (R-AIN-095-F02).
- Small sponsors reuse less, not more: the median sponsor ranked 501+ finds 38% of recipients on a top-50 record against 76% for the median top-50 sponsor (R-AIN-095-F03).
- Recipient-name resolution: a deterministic cascade resolves 77.0% of 18,222 labelled lines at 99.3% precision; about a quarter are hard, and the true organisation is among candidates for only 60% of referred cases (R-AIN-060-F01, F02).
- Sponsors' own filed recipient identities are imperfect: 8.9% of filed EINs are not current master-file records (R-AIN-060-F03).
- Fuzzy OFAC screening of 149,950 recipient names gives 218 alerts at the 0.92 threshold; one deterministic rule cuts this to 41; all exact matches are vessel names (R-AIN-060-F04, F05).
- External evidence for AI in vetting is confined to sanctions name matching, none on charity populations; vendor false-positive claims are unaudited; no vendor publishes accuracy for charity-vetting AI (R-AIN-061-F01, F02, F04).
- Law versus convention: sixteen commonly assumed requirements do not legally apply to a DAF sponsor, including a BSA/AML programme, any payout or inactivity rule and callback verification (R-AIN-043-F04).
- Money transmission: a sponsor paying from its own funds is probably not a transmitter; shared infrastructure that holds funds for several sponsors probably is (R-AIN-043-F05).
- Twelve decision classes need an accountable human (R-AIN-043-F03); the redesign catalogues agree these are never eliminated (R-AIN-086-F02).
- Seventy-five vendors scored on public documentation: the three large custodians publish no readable API reference; no API-capable vendor exists for non-cash processing, NGOsource determinations or PayPal Grant Payments (R-AIN-037-F02, F03).
- The package's own model: at 1,000 accounts an AI-native sponsor costs more than a conventional one and cannot cover its fixed accountability floor; 23 of 30 parameters are assumptions (R-AIN-045-F01, F03).
- The independent audit found the simulations mostly restate their parameters; the apparent control advantage of AI-native approval disappears when AI recall equals human catch rates (R-AIN-094-F02, F03).
- The executive report states that no measured claim of faster, safer or cheaper operation is supported (R-AIN-055-F02).
- The owner's own software components are not production-ready for a regulated runtime (R-AIN-035-F01).

## 2. Corrections and supersessions

- Financial-model body tables (18 agent families; 21/30/104/765 FTE) are superseded by the governing update (31 families; 24/33/107/768) (R-AIN-045-F03, F04; R-AIN-057-F01).
- "A new sponsor is dominated" was softened to "dominated on risk-adjusted time to evidence" after the model showed it has the best steady-state margins (R-AIN-050-F02).
- Experiments were revised after audit: the network arm of E1 removed, E10's hard-coded zero escapes replaced, E5 reclassified as not an experiment (R-AIN-095-F01, F06).
- "Sampling can replace per-item review" was falsified by the authors' own model (R-AIN-094-F04; R-AIN-102-F03).
- The Benevity "30% to under 3%" figure used in mission research measures employee match-request declines, not charity vetting (R-AIN-061, contradiction field).
- US bank model-risk guidance was replaced on 2026-04-17 and excludes generative AI (R-AIN-061-F05).
- "No public golden datasets exist" is out of date for sanctions matching and recipient resolution (R-AIN-030-F05; R-AIN-060-F08).
- Security architecture's "federated where possible" is superseded by federation by default (R-AIN-044-F03).

## 3. Contradictions and unresolved disagreements

- Smallest responsible organisation: a structural floor of 8-10 people (R-AIN-019-F01; R-AIN-040-F01) against 24 modelled FTE at 1,000 accounts (R-AIN-045-F03); the Clarity review cites 21 and 24 in the same document (R-AIN-054 contradictions).
- Control count: 45 (R-AIN-040), "50" (R-AIN-063), CTL-046 to 054 cited elsewhere (R-AIN-044, R-AIN-055).
- Noncommercial licence count: 10 of 14 repositories (R-AIN-035-F02) against 9 of 14 (R-AIN-055).
- Hypothesis H-08 still stands in the hypothesis register after being falsified (R-AIN-094 contradictions).
- Design catalogue maturity levels were never reconciled with audit downgrades (R-AIN-066; R-AIN-094-F01).
- "Never build payment rails" against a proposed multi-sponsor payee registry and pooled non-employee deciders (R-AIN-094-F06); recorded as resolved by argument only (R-AIN-098).
- Whether a per-recipient record reduces human work or shifts it to the long tail is unresolved (R-AIN-067-F03).
- Whether one sponsor may rely on another's diligence or equivalency determination is unanswered (R-AIN-102-F05; R-AIN-071-F03).

## 4. Convention mistaken for necessity

- BSA/AML programme, minimum payout, paper receipts, federal audit mandate, callback before bank-detail change: not legal requirements (R-AIN-043-F04).
- Paper checks: no rule requires them; persistence is classed "mixed, leaning habit" (R-AIN-054-F05; R-AIN-072-F02).
- Liquidation to cash on sponsor-to-sponsor transfer is "a convention plus operational simplicity, not law" (R-AIN-075-F02).
- Per-grant, per-sponsor lookup of eligibility: only status as of the grant date with a retained snapshot is necessary (R-AIN-067-F01).
- Human re-review of every routine grant to a listed public charity (R-AIN-040-F03; R-AIN-056-F01).
- Review thresholds, minimum grants, anonymity defaults and holds are internal policy (R-AIN-008-F02).
- Counterweight: the package's own review rates "conventions carry no hidden risk value" unsupported; two-person review, checks and month-end close may have undocumented detective functions (R-AIN-054-F02).

## 5. Cross-disciplinary insights

- *Inference.* Shared verification is a utility problem, not a product: overlap is real (R-AIN-096-F01) but concentrated where checks are nearly free (R-AIN-094-F05), value per small member is a few hundred dollars (R-AIN-097-F05), and legal reliance is unsettled (R-AIN-102-F05).
- *Inference.* The operational gap in vetting is entity resolution, not eligibility: eligibility is a lookup (R-AIN-060-F06) while a quarter of names resist deterministic matching (R-AIN-060-F02) and filed EINs are themselves noisy (R-AIN-060-F03).
- *Inference.* Automation relocates authority rather than removing it: fewer operators means rule authors and parameter setters hold concentrated power (R-AIN-041-F01, F04), while tax law keeps approval with the sponsor (R-AIN-043-F02).
- *Inference.* Recipient-side friction persists because the party bearing the cost has no leverage: modelled remittance savings fall on nonprofits (R-AIN-097-F03) and nothing compels sponsors, unlike mandated brokerage transfers (R-AIN-065-F02).
- *Inference.* Small-sponsor economics are set by an accountability floor, not technology (R-AIN-045-F03; R-AIN-054-F07; R-AIN-040-F01).

## 6. Evidence gaps

- No measured exception rate, handling minutes, human catch rate or error cost at any sponsor (R-AIN-045-F01; R-AIN-055-F02; R-AIN-098-F02).
- No reconciliation break data, contact volumes or onboarding abandonment data (R-AIN-069-F01; R-AIN-074-F01; R-AIN-070-F01).
- No LLM adjudicator was run on the resolution benchmark; sanctions recall on seeded true matches is unmeasured (R-AIN-060-F02, F04).
- Foreign-recipient overlap untestable from public filings (R-AIN-095-F02).
- None of 14 commercial hypotheses tested; no interviews held (R-AIN-049-F01).
- Cited experiments never built (R-AIN-094-F07; R-AIN-101-F01).
- Twelve legal questions await counsel (R-AIN-043-F07).

## 7. Commercial-bias flags

- The package exists to design and justify the owner's venture; the recommended business model is rated Low-Medium confidence by its own review (R-AIN-055-F05; R-AIN-050-F01).
- Model scores, product attractiveness scores and pilot thresholds are single-team judgments (R-AIN-047-F03; R-AIN-050-F01).
- Cost comparisons favour the design only on assumed handling times; the review told authors to drop precise ratios (R-AIN-054-F01).
- Vendor "reject" verdicts encode the venture's instruction-only preference, and the assessor model scored its own maker among LLM providers (R-AIN-037 limitations).
- Quality reviews are by AI agents within the same programme, not external experts (R-AIN-094 limitations; R-AIN-054 limitations).
- Counter-signal: the package repeatedly records results against its sponsor's interest (R-AIN-035-F01; R-AIN-048-F03; R-AIN-102-F03).

## 8. Exhibit candidates

- Recipients by number of top-50 funders and the join-order reuse curve: `data/workflow-innovation/recipient-overlap-summary.csv`, `data/workflow-innovation/sponsor-recipient-edges-fy2023.csv` (R-AIN-096).
- Costly-class and small-sponsor overlap: `data/workflow-innovation/costly-recipient-overlap.csv`, `data/workflow-innovation/small-sponsor-overlap-summary.csv` (R-AIN-095).
- Resolution coverage and precision by method and difficulty: `research/ai-native-daf-enterprise/charity-vetting-ai/results/v1-resolution.csv`; benchmark sample `data/charity-vetting-ai/resolution-eval-sample.csv` (R-AIN-060).
- Sanctions alert volume by threshold: `research/ai-native-daf-enterprise/charity-vetting-ai/results/v2-sanctions-screening.csv` (R-AIN-060).
- Law-versus-convention table: `research/ai-native-daf-enterprise/08-governance-and-compliance/regulatory-applicability-matrix.csv` (R-AIN-043).
- Vendor API availability by category: `research/ai-native-daf-enterprise/07-technology-architecture/vendor-api-assessment.csv` (R-AIN-037).
- AI-vetting claims versus evidence: `research/ai-native-daf-enterprise/charity-vetting-ai/landscape-sources.csv` (R-AIN-061).
- Audit verdicts by innovation: `research/ai-native-daf-enterprise/workflow-innovation/07-adversarial-reviews/verdicts.csv` (R-AIN-094).
- Scenario only, clearly labelled: `research/ai-native-daf-enterprise/09-financial-models/outputs/scale-results.csv` (R-AIN-045).
