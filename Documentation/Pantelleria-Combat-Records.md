# Pantelleria: full fleet records and manual rules checks

Version 1.11.0-dev introduced the information and state-tracking layer for **all 42 vessels**. It supports manually adjudicated play, including play by post, and establishes a separate combat model for later automatic damage and critical-hit resolution.

Version **1.12.0-dev** adds optional judge-controlled damage and critical-hit determination. See the [automatic damage guide](Pantelleria-Automatic-Damage.md) for phase queues, previews, applied consequences, dice logs and remaining judge decisions. The manual workflow below remains available.

Run `./Start-Ironclads.ps1 -Pantelleria`. Select a vessel and open **Ship records** or **Rules check**. The existing visual firing controls remain available under Gunnery.

## What is in place

- Forty-two independent ship definitions and live records, across the four national commands and fourteen divisions.
- **297 equipment/inventory groups**, totaling **1,678 mount or light-inventory items**. This total includes individual light-gun inventory entries; it is not a claim that every physical gun position or arc is known.
- Named guns, barrels per mounting, mount counts, original arc notation, dated configuration amendments, light-battery composition and aggregate rating, torpedo fits, searchlights, crew, propulsion and source references.
- Individual damage capacity and damage/speed tracks, component armor exceptions, special damage modifiers and flooding-severity modifiers.
- **34 linked weapon definitions** with separate shell/reference rows and four range-band penetration/damage cells. Unresolved names retain explicit gaps instead of receiving a caliber-based substitute.
- Persistent per-mount disablement, disabled-barrel counts and ready-turn records; per-group target, aggregate and per-shell ammunition records; per-vessel casualties, severity, activity and review clocks.
- A saved audit ledger containing the rule report, actual manual die result, adjudicated hits/damage, notes and manual checklist acknowledgments.

The 3D models remain illustrative. Their visible tubes and `GunMount` components do not determine this combat inventory. No new visual salvo changes ammunition, casualty or damage records.

## Sources and dates

Rules authority: the supplied `contextonly/Dawn_of_the_Battleship_1.1_Rules_17_Feb_23.pdf`. Ship and weapon ratings come from the supplied `contextonly/In_Mahan's_Wake.pdf`, Annex A and Annex C. Definitions include printed/PDF page references; the catalogue records SHA-256 fingerprints of both inputs. Original scans and full-text extracts remain outside player assets.

The configuration date is **14 February 1901**, with Gunnery Standard 0. The Russian entries that print 0* retain that annex value separately and flag the date-based standard choice. Examples of applied amendments include Terrible's 1898 main guns, the Admiral-class 1896–97 secondary/light changes, Lauria's 1900 light battery, Italia/Lepanto's 1890s changes and Chesma's main-gun exception.

The [coverage register](Pantelleria-Combat-Coverage.csv) has one row per ship. Sources may themselves contain inconsistencies. In particular:

- Re Umberto's game annex lists 57-mm weapons where the institutional historical inventory lists 120-mm weapons. Game records preserve the annex fit, with the conflict visible.
- Italia's printed secondary rows produce a questionable combined count/distribution. The literal rows and dated replacement are retained with a review flag; this is not a certified as-fitted inventory.
- Royal Sovereign-class light removals span 1899–1902. Individual February 1901 completion dates remain unresolved; the base twelve light guns remain the explicit testing fit.
- Jauréguiberry's printed light inventory repeats a gun designation. The original repeated labels remain visible.
- Individual casemate end coverage and many small-gun positions are not defined by the inventory alone.
- Keel-laying years for age-dependent critical severity remain unsourced. Commissioning dates are retained separately and are not silently substituted.
- Some shell rows contain blank/unreadable extracted cells. Those rows remain explicit review items; only complete numeric rows appear in the range-cell display. A linked weapon is not a certified complete ammunition list.

Five gun designations still lack an unambiguous Annex C mapping: French 274.4mm/40 Mle 1893 and 340mm/35 Mle 1893; the Admiral-class 13.5in/30 MkI/II/III/IV designation; Russian 152mm/35 Pattern 1877 and 305mm/30 Pattern 1877. A record exists for each; missing ratings are not guessed. Explicit weapon-family aliases used elsewhere are recorded in the group's notes.

## Manual workflow

1. In **Ship records**, review the ship's source, dated fit and outstanding questions. Record ammunition stocks when known; **-1 means unknown**, not unlimited. Initial loading and casualties need your adjudication.
2. Use **Weapons / ammo** to record disabled mounts/barrels, target assignments, shell stocks and the turn a mounting becomes ready. The readiness field does not establish that every loading rule has been followed.
3. In **Rules check**, choose the target, equipment group, fire phase and confirmed barrel count. Set the game sea state, applicable smoke/night/rangefinder conditions and other reviewed modifiers.
4. Read the report and review the checklist. Record the actual die result and your adjudicated outcome. You may log an incomplete or conflicting check for later discussion; no legal-shot certificate is issued.
5. Apply your ruling separately in the vessel records: damage, ammunition, disabled mounts and casualties. The saved check does not apply these changes a second time.
6. Export the table and ledger for play-by-post records. Exports include JSON and a readable text companion under `Application.persistentDataPath/PantelleriaReports`. The full catalogue can be exported separately.

Damage points and the previous percentage ledger describe the same damage. Entering adjudicated DP updates that percentage; the displayed remaining DP and reference speed follow the printed track. Reference speed does not automatically change movement, and reaching the DP capacity does not automatically mark the vessel sunk.

Casualty records support fire, flooding, batteries, machinery, steering, bridge, magazines, rangefinders, searchlights, torpedo tubes and other effects. A fire/flooding record initially schedules a +9-minute manual review. Use **Effect due now** for immediate underwater flooding and **Reviewed / next 30-minute effect** after adjudicating subsequent effects. Severity, damage control, repair success, weapon disablement and damage remain manual. Due effects appear in shot-check reports.

## Automatic checks and limits

Implemented calculations use the 1901 GS 0 table, range bands, relative bearing, target aspect, source-defined arcs, known weapon availability, known ammunition stocks and the documented hit modifiers. They distinguish independent heavy/slow-mount rolls from grouped batteries, and detect intervening afloat ships within ±5° of the line of fire. Sea-state no-fire restrictions, including Hood's low-freeboard case, are flagged.

Rangefinder eligibility, overconcentration inputs, illumination, battle smoke, course-change history, physical deck obstructions, casemate end coverage, detection and tactical intentions require confirmation. Some inputs are therefore explicit manual confirmations rather than inferred facts. The not-under-fire bonus requires the vessel's **This-turn condition flags reviewed** confirmation. An extra modifier needs a reason in the audit record. Slow-loading designations alone do not imply an unverified slow-fire accuracy or reaction-damage rule; the report requests a ruling or an explicit reviewed rate override.

Light inventory entries are **not** separate light-battery attacks: the checker reminds you to use half the aggregate battery rating per side. Light-battery attack math is not implemented. Torpedo records are present; the checker flags reaction-fire and high-speed submerged-tube restrictions, but does not resolve torpedo attacks.

The Rules check tab itself does not resolve attacks. Optional **Auto damage** now handles supported shell/armor damage, multipliers and critical rolls after confirmed hits; shell-date eligibility, damage control and the documented exception cases remain judged. The twelve review prompts point back to the rulebook and keep these remaining adjudications visible. A partial report always identifies itself as partial.

## Persistence, multiplayer and adjustments

Existing Pantelleria saves gain the records through an explicit `combatDataVersion` migration, retaining positions, orders, damage and sunk flags. New records save with the scenario and work with undo snapshots. Edited full fleet-state JSON may be loaded through **Load reviewed fleet JSON** after structural validation; other scenarios are rejected.

Only the host/umpire edits combat records during a network session. Host records replicate with the full shared table, so this is not a double-blind intelligence channel. All participants need the new **protocol 12** build. Snapshots include automatic effects and resolution history and remain bounded below the 256-KB transport frame limit.

The detailed ledger is bounded to 100 entries and a conservative snapshot budget. **Export, then archive this ledger** writes the complete current table and readable report before clearing its in-table ledger. Export failures leave the ledger intact.

Definitions live in `Assets/Resources/PantelleriaCombat/OrderOfBattle.json`. Rebuild from the owned PDFs with:

```powershell
python Tools/build-pantelleria-combat-data.py
```

Testing amendments belong in `Tools/PantelleriaCombatOverrides.json`: select a stable ship ID, specify fields in `set`, and give a reason. The compiler records the override reason as a review issue. Adjust all related fields together when changing a fit. Changes to group identities/counts or catalogue ID require reconciliation of existing snapshots; malformed state is rejected rather than silently discarded. Rebuild the player and use the same definitions across network peers.

## Path to full automation

- [x] Full fleet definitions, source references, dated variants, coverage flags and mutable per-vessel/per-mount records.
- [x] Read-only gunnery checks, manual adjudication ledger, casualty reminders and exports.
- [ ] Resolve remaining source designations, ambiguous fits, individual arcs and starting ammunition assumptions.
- [ ] Implement aggregate light-battery attacks, automatic concentration checks and complete loading cycles.
- [x] Add reproducible automatic damage/critical dice resolution, shell/armor interaction and damage multipliers.
- [x] Add supported automatic critical hits, judge-reviewed ongoing fire/flood DP and speed/weapon consequences.
- [ ] Automate damage-control attempts, repairs, forced maneuvers, chain casemates and remaining magazine-source cases.
- [ ] Add torpedo resolution and the remaining combat systems.
- [ ] Drive the physical gun representations from the verified combat mounting definitions.

The optional resolver consumes these same records and writes an auditable event result, so manual review and automatic assistance share one state model.

## Verification

Editor checks cover every vessel, dated fit changes, sibling DP/speed differences, shell records, save migration, malformed-state rejection, the published Indiana hit-chance example, range/arc boundaries, ammunition, sea-state and line-of-fire restrictions, read-only checking and network payload size. Standalone and real-network checks exercise persistence and replication alongside the existing complete fleet regressions. Delivery passed **1,670 editor checks**, full standalone fleet verification (including rounded-field view preservation), and a host/two-guest real-socket regression with combat/ammunition replication. The exact generated catalogue was verified inside the built resources. Reports are under `Artifacts/Pantelleria/Combat/`.
