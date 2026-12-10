# Cost-model reconciliation: break-even assets for a staffed DAF administration servicer

Date: 2026-12-10. Status: re-computation within the research programme, by the same model family that built the models. Nothing here is independent verification. No input was adjusted to reach a reported number; every difference found is recorded.

Scripts: `report/validation/reproduction/Reproduce.fsx` (break-even) and `report/validation/reproduction/ReproduceMarket.fsx` (market figures), both run with `dotnet fsi`. Data: `report/exhibits/data/EXH-035-break-even.csv` (652 rows) and `report/canonical/calculations.json` (CALC-034 to CALC-036 cover this document).

## 1. Result

- All five models reproduce their own published break-even figures when their own engines are run on their own definitions: all 139 engine cells that have a published value agree with it.
- The models do not reconcile. At 20 basis points, a $250,000 mean balance and five sponsors, on one common definition, cash break-even is **$0.30bn** in the constraint-led model and **$1.2bn to $2.0bn** in the other four. Fully loaded it is **$0.48bn** against **$1.9bn to $2.3bn**.
- The break-even definition explains little of the gap. Moving the zero-based enterprise model from its own definition to the common one moves it from $1.85bn to $1.95bn. Moving the constraint-led model moves it from $0.33bn to $0.30bn.
- The gap is in annual cost. At one operating point (7,696 accounts, five sponsors, $1.92bn) the constraint-led model costs $0.84m a year in cash and the zero-based enterprise model $3.89m. The $3.05m difference is bridged line by line in section 4. About 84% of it is labour: how many paid hours, at what rate, and how many people must be on the payroll to cover the work.
- That difference is an assumption about staffing, not an arithmetic error in either model. The research does not contain a measurement that settles it, so this document does not name a governing model. Section 6 says what each is fit for.
- The research itself identified errors and double counts in the older displacement closed form (section 5). They roughly cancel: its total is within 1% of the zero-based enterprise model at the operating point.
- No model's summary inputs (one fixed-cost figure and one marginal cost per account) regenerate its break-even figures away from the point they were taken from. Of 34 closed-form rebuilds from stated inputs that have a published figure to compare with, 26 differ from it.

## 2. The models

| Short name | Location | Finding ids | Standing in the research |
|---|---|---|---|
| First study (Model B) | `research/commercial-opportunity/servicing-economics/` | R-COM-046 to R-COM-048 | First estimate; later studies build on it |
| Budget memo | cited in CON-014 as the superseded memos | — | Withdrawn by its own correction notice |
| Capital-minimisation | `research/commercial-opportunity/ai-native-capital-minimization/` | R-COM-012, R-COM-019 | Design study: staffing designs F3 and F5 on a bought platform |
| Displacement closed form (MD-5) | `research/competitive-displacement/` | R-CDP-016 | Superseded on cost inputs by both rebuilds |
| Zero-based enterprise | `research/zero-based-operational-economics/` | R-ZBE-001, R-ZBE-024, R-ZBE-036 | Activity-based rebuild of MD-5 |
| Constraint-led commercial | `research/competitive-advantage-creation/zero-based-economics/` | R-CAC-094 to R-CAC-107 | Second, parallel rebuild of MD-5 |

The two rebuilds were made in parallel from the same starting point. Neither cites the other.

## 3. Line-by-line reconciliation

Figures marked † are read from the model's engine at the common operating point (7,696 accounts, five sponsors, $250,000 mean balance), not stated in its documents.

| Line | First study (Model B) | Capital-minimisation (F5, bought platform, with adjustments) | Displacement closed form (MD-5) | Zero-based enterprise | Constraint-led commercial |
|---|---|---|---|---|---|
| Fixed cost base, stated | lead and one engineer; platform assumed to exist | $2.24m ($2.64m with adjustments; $3.54m to $3.81m full-scope platform) | $2.5m plus $43,679 per sponsor | cost points only: $2.20m at $0.5bn, $2.71m at $1bn | $325,000 for the first full-service customer |
| Variable cost, stated | not stated as one figure | $135 per account-year | $146.77 per account-year | none stated; activity-based | $89,000 per added customer |
| Variable cost, from engine between $2bn and $4bn † | $82 per account | $129 per account | $147 per account | $156 per account | $40 per account |
| Cash cost at the operating point † | about $2.9m | $3.35m (design alone $3.10m; standalone $3.73m) | $3.85m | $3.89m ($4.08m allocated; $4.87m standalone) | $0.84m ($1.20m fully loaded) |
| Per-grant external cost | inside variable cost | inside variable cost | inside the $25 per account placeholder | $130,565 a year †, about $2 per grant, borne by the servicer | payment-rail fees placed with the sponsor ($45,752 a year †) |
| Fee | 20 bps of assets | 20 bps of assets | 20 bps of assets | 20 bps of assets, by sponsor configuration | 10 to 30 bps, by customer |
| Mean balance | input; $250,000 headline | input; $250,000 headline | input; $250,000 headline | input; $250,000 headline (account tiers) | not an input; customer profiles of $120,000 to $200,000 |
| Sponsor or customer count | five equal sponsors | five equal sponsors | five sponsors | one sponsor per $500m of assets (1 to 20) | whole customers added one at a time from a mix |
| Grants per account-year | model parameter | model parameter | 9 | 8.33 † (9 scaled by account tier) | 9 |
| Servicer minutes per account-year | not comparable | 65.7 † account-level | 52.8, plus 24,240 minutes per sponsor | 135 † | 69 † |
| People | lead, engineer, operations staff by step | 9.0 employees and 2.9 contracted † | salaried roles inside fixed cost | 21 dedicated staff † | 3 employees, 2,850 contract hours and the founder † |
| Founder labour | paid | paid (founder and CTO at loaded cost) | paid | 400 hours unpaid | 1,200 hours unpaid in the cash view; $123 an hour when loaded |
| Costs placed with the sponsor | — | — | — | sponsor hours 5,154 † counted, not charged | payment rails, reserved decisions; $248,272 a year † |
| Build cost | $5m; $1.0m a year in the loaded view | bought-platform build about $1.9m (1.5 times minimum product) or $4.6m full scope, amortised in the standalone view | $388,000 a year inside fixed cost, and again in the loaded view | $0.57m cash, $1.94m economic value; outside view 1 | $108,000 cash plus 7,560 founder hours ($1.04m loaded); outside the cash view |
| Break-even definition, own | persistent; $10m grid | "sustained"; $10m grid to $20bn; standalone view | closed form | persistent on a 70-point log grid of accounts (steps of about 15%) | persistent over 1 to 400 customers |
| Cash or loaded, own headline | operating | standalone, which includes build amortisation and the platform charge | operating | view 1, incremental cash | cash |
| Own headline at 20 bps and $250,000 | $1.20bn ($2.09bn loaded) | $1.58bn ($1.85bn with adjustments; $2.46bn to $2.65bn full scope) | $1.92bn ($2.33bn loaded) | $1.85bn ($2.47bn with investment recovery; $2.85bn standalone) | $0.33bn, two customers ($0.67bn loaded, five customers) |
| Recomputed own headline | $1.20bn; $2.09bn | $1.58bn; $1.85bn; $2.46bn; $2.65bn | $1.924bn; $2.321bn | $1.853bn; $2.470bn; $2.851bn | $0.330bn; $0.669bn |
| Common definition, cash | $1.21bn | $1.60bn | $1.66bn | $1.95bn | $0.30bn |
| Common definition, first crossing | $1.21bn | $1.60bn | $1.66bn | $1.84bn | $0.30bn |
| Common definition, fully loaded | $2.09bn | $1.86bn | $2.33bn | $2.33bn | $0.48bn |

The budget memo ($1,177,750 fixed plus $75 per account, no sponsor term) gives $0.69bn at $250,000 by its own closed form. It was withdrawn by its authors and is carried in the data file only so that the superseded $0.46bn to $0.73bn range can be traced.

**Common definition.** Five equal sponsors; revenue is fee times assets; break-even is the smallest assets at and above which revenue covers cost at every point of a 1% geometric grid from $10m to $20bn. "Cash" is each model's own cash view. Two cash views had to be re-cut and are flagged in the data file: the capital-minimisation standalone view with its build-amortisation line removed, and the displacement closed form less the $388,000 of build amortisation found inside its fixed cost. "Fully loaded" is each model's own loaded view.

**Other cells at 20 bps on the common definition (cash), $bn.**

| Mean balance | First study | Capital-minimisation | Displacement | Zero-based enterprise | Constraint-led |
|---|---|---|---|---|---|
| $50,000 | 2.38 | never | never | never | 0.46 |
| $100,000 | 1.66 | 2.33 | 4.41 | 5.07 | 0.33 |
| $250,000 | 1.21 | 1.60 | 1.66 | 1.95 | 0.30 |
| $500,000 | 1.14 | 1.42 | 1.38 | 1.62 | 0.28 |
| $1,000,000 | 1.13 | 1.35 | 1.26 | 1.41 | 0.27 |

At 10 bps and $250,000: 3.44, 5.17, 5.66, 6.84 and 0.64. At 30 bps and $250,000: 0.76, 0.95, 0.97, 1.13 and 0.19. The full grid is in the data file.

The zero-based enterprise model's own figure at $100,000 is $9.8bn; with five sponsors it is $5.1bn. Its sponsor-count rule adds a sponsor for every $500m, so at low balances sponsor-level cost grows with assets. This is the one cell where definition, not cost, moves a headline by a large amount.

## 4. Bridge: constraint-led ($0.30bn) to zero-based enterprise ($1.95bn)

Both at 20 bps, $250,000, five sponsors, cash, common definition. Category cost differences are measured at the operating point and applied cumulatively to the constraint-led cost curve as fixed annual charges. The category sums equal both engines' totals ($842,364 and $3,890,558).

| Step | Constraint-led | Enterprise | Difference | Break-even after step | What differs |
|---|---|---|---|---|---|
| Start: constraint-led | | | | $0.298bn | |
| Platform engineering | $214,503 | $940,000 | $725,497 | $0.680bn | 1,809 hours, one employee, founder 209 hours unpaid and a review retainer, against 4,794 hours on four engineers at $230,000 plus on-call pay. The enterprise model sets a minimum of three named engineers. |
| Operations, finance, control, authorisation, support | $355,244 | $1,262,149 | $906,905 | $1.175bn | 4,607 hours and two employees against 8,848 hours on ten dedicated staff plus backup cover |
| Charity and compliance analysis | $89,581 | $609,210 | $519,629 | $1.462bn | 814 contracted hours against 4,108 hours on five dedicated staff |
| Management, sales, implementation | $69,153 | $348,298 | $279,145 | $1.615bn | founder's 991 unpaid hours against two paid staff |
| Assurance, insurance, counsel | $96,500 | $255,000 | $158,500 | $1.698bn | scope and price of examinations, cover and retained counsel |
| Per-event external cost | $0 | $130,565 | $130,565 | $1.784bn | payment-rail fees placed with the sponsor against the servicer |
| Infrastructure and charity data | $10,092 | $22,836 | $12,744 | $1.784bn | small in both |
| Recruiting and turnover | $0 | $168,000 | $168,000 | $1.875bn | $8,000 a year for each of 21 dedicated staff; the constraint-led model carries $6,000 per employee inside role cost |
| Other fixed lines | $7,290 | $154,500 | $147,210 | $1.951bn | tooling, sales programme, risk retainers, escrow, key-person cover |
| End: enterprise, common definition | $842,364 | $3,890,558 | $3,048,195 | $1.951bn | |
| Enterprise, own definition | | | | $1.853bn | one sponsor per $500m, 15% account grid |

Labour is $2.56m of the $3.05m. It splits into an hours effect of $1.15m (the enterprise model pays for 19,765 hours against 7,650) and a rate and capacity effect of $1.41m ($166 a paid hour against $95). The rate difference is mostly idle capacity, not salary: the enterprise model keeps 21 people on the payroll for 20,165 staffed hours, about 960 productive hours each, because it sets minimum named staff per function (three engineers, two in the control pool, two in compliance), a ceiling of 85% utilisation and a peak factor of 1.5. The constraint-led model covers the same functions with three employees, contractors paid by the hour and retainers.

**Other models against the same operating point.** The displacement closed form costs $3.85m and the capital-minimisation design $3.35m (cash re-cut), of which $0.64m is the bought-platform charge. Both sit near the enterprise model, not the constraint-led model. The first study costs about $2.9m because it assumes the platform already exists and carries one engineer.

## 5. Which differences are assumptions, which are errors, which cannot be reconciled

**Assumptions (legitimate, different, and stated by the models):**

1. Whether cover is bought by the hour or held on the payroll. This is the largest single item.
2. Founder labour: 1,200 unpaid hours in the constraint-led cash view, 400 in the enterprise model, none in the others.
3. Who bears payment-rail fees and reserved decisions: the sponsor (constraint-led) or the servicer.
4. Engineer cost: $196,500 a year or $120 an hour against $230,000.
5. Build treatment: outside the cash view (both rebuilds), inside the standalone view (capital-minimisation), inside fixed cost (displacement).
6. Sponsor count: fixed at five, one per $500m, or whole customers from a mix.
7. Scope at launch: the constraint-led package itself says full service is not a first-release offer and needs an assurance report before the first staffed client. Its $0.33bn is therefore a break-even for an offer the same package does not put first.

**Errors and double counts the research itself identified** (zero-based enterprise reports 00, 02 and 03, on the displacement closed form; the constraint-led package's prior-estimate challenges):

1. The $2.5m fixed cost contains $388,000 of build amortisation, which the loaded view then adds again.
2. A flat $0.3m for AI governance and oversight has no activity behind it.
3. A $25 per account "infrastructure" placeholder is about seven times the cloud cost either rebuild finds (a floor near $12,500 plus $0.10 to $0.20 per account).
4. A 0.75 utilisation factor is applied on top of hours that are already productive hours.
5. A $59,000 residual is unexplained.
6. A salaried controller is counted and the same work is counted again in event minutes.
7. The assumptions register still carries a stale $2.3m.
8. The constraint-led package records that an earlier $98 per account figure wrongly included first-customer step costs, and that an earlier "$133,000" comparison was wrong.

The enterprise rebuild's own verdict is that the closed form was "built wrongly but lands in roughly the right place": $3.85m against $3.89m. The errors are real but do not explain the gap between the two rebuilds.

One further difference was found in this re-computation and is not in the research: the displacement model's fully loaded figure rebuilt from its stated inputs is $2.321bn against the published $2.326bn (−0.2%). The source formula also amortises a per-account migration cost that the documents do not state.

**Cannot be reconciled from the documents:**

1. The labour gap. Neither rebuild cites a measurement of hours per account, per grant or per sponsor in a running staffed servicer. One says about 69 servicer minutes per account-year, the other 135. The older models say 53 to 66.
2. Whether three employees with contractors can meet segregation-of-duties, on-call and assurance requirements for five sponsors. The enterprise model's minimum-staff rules encode a "no"; the constraint-led model's retainers encode a "yes". Neither cites an examined control environment of that size.
3. The models' summary inputs. A closed form from the stated fixed and marginal figures misses the published break-even by −1.5% to −10% at $250,000 and by about +50% at $100,000 (capital-minimisation), by −7% at $250,000 (enterprise two-point line), and gives seven customers where the engine gives five at 10 bps (constraint-led ladder). Cost in every engine is stepped, so two numbers describe one operating point only.
4. The mean balance. The constraint-led model has no balance input; its two-customer result has a mean of about $183,000. Section 3 puts it on a $250,000 synthetic profile to compare, which is a re-cut of this document, not a source figure.

## 6. What each model is fit for

No model is named as governing. The documents do not justify it: the two rebuilds were not tested against each other, and the deciding inputs are unmeasured.

- **Constraint-led commercial model:** a lower bound on cash cost for a founder-led operation that buys cover by the hour and leaves rails with the sponsor. Fit for asking what the minimum viable cost is and what must be true for it to hold. Not fit as an estimate of a staffed servicer's steady-state cost.
- **Zero-based enterprise model:** an estimate for an operation staffed to named-role minimums. Fit for asking what a servicer costs if it must hold dedicated control, compliance and engineering staff from the first sponsor. Sensitive to its sponsor-count rule at low balances.
- **Capital-minimisation model:** fit for comparing staffing designs and the build-or-buy platform choice on one cost base. Its standalone headline includes build amortisation, so it is not a cash figure.
- **First study:** fit as the earliest reference point only. It assumes a platform exists.
- **Displacement closed form:** superseded on cost inputs. Fit only for tracing where the $1.92bn figure came from.
- **Budget memo:** withdrawn. Not to be cited.

## 7. How the exhibit should present it

Exhibit EXH-035 should be rebuilt from `report/exhibits/data/EXH-035-break-even.csv`.

1. Main panel: break-even assets at 20 bps on the common definition, one group per model, bars for $100,000, $250,000 and $500,000 mean balances, cash and fully loaded shown as paired marks. "Never" cells are drawn as open-ended bars to the axis limit and labelled.
2. Beside each model, its own headline on its own definition, so that a reader can see the common definition did not create or remove the gap.
3. A small bridge chart from $0.30bn to $1.95bn using the nine steps of section 4.
4. A sensitivity strip for 10, 15 and 30 bps at $250,000.
5. Every mark labelled "model output; no input measured". The legend names each model and its commissioning purpose. The two re-cut cash views are footnoted.
6. Not a heat map from one model, and no model drawn as the reference line.
7. Text should state ranges with the model and basis each time, for example: "cash break-even at 20 basis points, a $250,000 mean balance and five sponsors is $0.30bn in one model and $1.2bn to $2.0bn in four others".

## 8. What measurement would settle it

In order of how much of the gap each would close:

1. **Hours.** A time record from a running staffed administrator, or a pilot, giving servicer hours per account-year, per grant and per sponsor by function. This addresses $1.15m of the $3.05m directly.
2. **Minimum staffing.** The staff list and control matrix of an administrator that holds a current assurance report while serving about five sponsors: how many named people, and which duties are covered by contractors. This addresses the $1.41m rate and capacity effect.
3. **An executed administration contract** showing which party bears payment-rail fees, screening and exception handling. This addresses the $0.13m external-cost line and the sponsor-side costs.
4. **Quoted prices** for the assurance examination, insurance and retained counsel at that scale ($0.16m).
5. **Observed sponsor counts and balances** for the target customers, to replace the $250,000 assumption: the filing-derived FY2024 means are $97,680 on all corrected accounts and $124,808 on the ongoing-advisory basis, At $100,000 and 20 bps four of the five models need $1.7bn to $5.1bn on the common definition, and at $50,000 three never break even.

None of these is in the repository. Obtaining the first three needs contact with operating organisations, which requires the owner's authorisation and has not been sought.

## 9. Limits of this re-computation

- The engines were loaded unchanged and re-run. Agreement shows that the published figures follow from the published code and inputs. It does not show that the inputs are right.
- The common definition is one choice among several. A different sponsor count or grid would move individual cells, most of all at $100,000 and below.
- The bridge applies category differences measured at one operating point as fixed charges. The two cost curves have different slopes ($40 and $156 per account), so the step sizes would differ at another point; the end points would not.
- The constraint-led model was run on a synthetic five-customer profile to give it a mean balance. Its own published results use its own customer mixes and are reproduced separately.
