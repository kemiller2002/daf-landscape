# Editorial standards

These rules bind every chapter writer and reviewer. They exist so that chapters written in parallel read as one report.

## 1. Claim classes

Every factual sentence belongs to one class, inherited from the finding it rests on (`claim_class` in the [finding register](../evidence/finding-register.csv)). The prose must not promote a claim to a higher class.

| Class | Meaning | How it is written |
|---|---|---|
| Established fact | A statute, filing or audited statement says exactly this | Plain statement with source |
| Direct observation | The research measured or observed it (a 990 harvest, a portal reading, a DNS record) | "The harvest finds…", with date and coverage |
| Industry-reported claim | A sponsor, vendor or trade body says so | "X states…"; never adopted as fact |
| Estimate | Calculated from stated inputs | Give the inputs and the range |
| Assumption | A model input without evidence | Labelled as an assumption |
| Inference | Reasoning across evidence | "This suggests…", with the constituent evidence |
| Hypothesis | Untested | Labelled; placed in opportunity or research-agenda sections |
| Recommendation | Advice | Only in implication sections, with the signal that triggers it |

Model and scenario outputs are marked **[S]** on first use in a section, following the repository's convention.

**Absence claims.** A finding that something was not found is classed `observation` and worded "none found in <the scope read>" with the count of documents, sponsors or returns read; it is never worded "none exists" and never classed `fact`. A desk reading of law is classed `inference` unless the statute or regulation text is itself the cited source. A model output is classed `estimate` and names the model and its key inputs. An item may be classed `fact` only if at least one supporting finding is an established fact and the title says no more than that finding.

## 2. Confidence and claim states

Use the EDF claim-and-confidence labels as the repository applies them: confidence *Low, Low-Medium, Medium, Medium-High, High* (qualitative, never a probability). A percentage is published only with its numerator, denominator and unit.

The claim states are the seven in the diagnostic framework's canonical policy (`docs/framework-engineering/claim-and-confidence-policy.md`, version 1.0, at commit `2ec513e` of the framework repository):

- `internal-demonstration`: observed inside the repository's own authored or generated artifacts, without independent replication.
- `suggestive`: evidence points in a direction, but major alternative explanations remain.
- `unsupported`: the claim is plausible or planned but has no completed evidence capable of testing it.
- `contradicted`: available evidence materially conflicts with the claim.
- `falsified`: a preregistered test met its falsification rule.
- `superseded`: replaced by a newer claim definition or measurement.
- `planned`: a research design exists but execution has not occurred.

**Validation wording.** Checks performed inside the research programme by the same model family are described as "re-checked within the research programme" (or "re-computed", "re-read"). The words "independent", "independently", "confirmed", "verified" and "validated" are used only where a person or organisation outside the programme did the checking. Rows of type internal-process and restatements are not counted towards an item's evidence strength as independent support. Track common source origins, designate a governing finding per substantive argument (or an explicit gap), and record contrary evidence. Adversarial source re-reads and independent derivation within the programme are useful checks but not external corroboration.

## 3. Numbers

- State period (fiscal year), unit, entity and denominator. "Assets" names whose and on which basis (DAFRC panel, corrected Schedule D totals, league table).
- Use the governing figure where the repository records a correction; the [contradictory-evidence register](../evidence/contradictory-evidence.md) lists them. Earlier figures appear only to explain a correction.
- Do not divide incomparable units (adviser AUM, sponsor assets, platform-serviced assets, account balances).
- A floor is called a floor; a lower bound a lower bound.

## 4. Structural constraint, habit or mixed

When describing why a practice persists, classify it as the repository's Clarity/EDF application guide does: a **structural constraint** is held by a regulatory, legal-liability or financial origin the actor cannot change alone; a **historical habit** is held only by organisational or informational origins; **mixed** is the default. State the classification's confidence and what would change it.

## 5. Terminology

| Use | Not | Note |
|---|---|---|
| Sponsor (sponsoring organization) | Provider, platform | The legal owner of contributed assets under IRC §4966(d)(1) |
| Donor-advisor | Account owner | The donor has advisory privileges, not ownership |
| DAF account / fund | "DAF customer" | An account is not a donor; state the account basis |
| National, community-foundation, single-issue (including faith-based), donation-processor sponsor | "Commercial DAF" unqualified | Use "affiliated national" for sponsors tied to a financial institution |
| Administrator / servicer | Platform | The party operating the programme under contract |
| Hosting link | "Administrator" (where only hosting evidence exists) | "Administrator" is used only where a document shows administration services |
| Technology vendor | Platform, provider | The party supplying software |
| Payment rail / disbursement processor | Platform | The party moving grant money |
| Grant recommendation; sponsor approval | Donation, gift (for the outbound leg) | Contributions come in; grants go out |
| Administration fee; investment fee; adviser fee; all-in cost | "Fees" unqualified | |
| Review-need proxy | Exception rate | It measures recipients, not observed review |
| Payout (aggregate, net-of-transfer, median sponsor) | "Payout rate" unqualified | |
| Taxable distribution (section 4966) | "Prohibited distribution" | Statutory term for a distribution from a donor-advised fund that triggers the 20% tax on the sponsor and the 5% tax on a knowing fund manager, capped at $10,000 per distribution |
| Prohibited benefit (section 4967) | "Prohibited distribution", "improper benefit" | Statutory term for a more-than-incidental benefit to a donor, adviser or related person; 125% tax on the recipient or adviser and 10% on a knowing fund manager, capped at $10,000 |
| The repository; the research | "We found" | The report describes its evidence base in the third person |

Legal entities are named in full on first use in each part with the brand in brackets where they differ (for example "Fidelity Investments Charitable Gift Fund (Fidelity Charitable)").

## 6. Cross-references and citations

- Internal cross-references use outline identifiers: "see DAF-05.02.01".
- Each paragraph of evidence cites finding identifiers in a trailing bracket during drafting, for example `[R-MIS-104-F03]`; these are converted to numbered source notes at layout.
- External sources are cited from the research document's own citation, not re-searched. If a writer needs a source the research does not hold, that is a research gap, not a drafting task.

## 7. Commercial neutrality

- No Echelon, Unbound or Beneficium positioning in Parts 1–10 or 12. Research from those packages may be cited there for industry evidence (activity inventories, control obligations, public-data sizes, buyer counts) and is cited by document, not by product.
- Part 11 may present the venture's modelled economics once, labelled as a worked example by an interested party, alongside the challenger and incumbent evidence.
- No vendor ranking, score or recommendation.
- Chapters in which more than about half the supporting rows come from packages built for the commissioning party carry a provenance line in their limitations.

## 8. Style

Plain declarative sentences. No superlatives taken from vendor copy. Every recommendation states the signal that triggers it and its cost (Clarity: signals before moves; tradeoffs are mandatory). No unbounded "always" or "never". Tables for comparisons; figures only from the [exhibit register](../exhibits/exhibit-register.csv).

## 9. Chapter structure

Each chapter opens with a boxed summary: findings (three to six), evidence strength, what the chapter cannot establish, and dependencies. It closes with reconsideration criteria: what evidence would change the chapter's conclusions.

## 10. Naming policy

An organisation is named only for what a cited public record shows; no motive is imputed. Every such item carries the line "Named-party statement: source-based publication risk assessment and applicable right of reply required before publication." Counsel review is not required under the [owner decision](owner-publication-decision-2026-12-10.md). Record claim-level residual risk and narrow or exclude unsupported claims.
