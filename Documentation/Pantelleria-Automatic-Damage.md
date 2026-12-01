# Pantelleria: optional automatic damage and criticals

Version **1.12.0-dev** adds a judge-controlled resolver for the entire 42-ship order of battle. It uses the supplied Dawn of the Battleship v1.1 rules, chapter 6, the expanded B/C critical tables, and the existing source-linked weapon catalogue. Assistance starts **off**. Manual play and visual salvos continue to work as before.

## Run and resolve a phase

```powershell
.\Start-Ironclads.ps1 -Pantelleria
```

1. Open **Auto damage** and enable assistance. Only the offline judge or network host can change combat state.
2. Set the phase. Select the attacking ship, target, equipment group and shell. Confirm the shell's availability, eligibility to fire and successful attack rolls yourself, using **Rules check** as an aid.
3. Enter **barrels per successful roll** and **successful attack rolls**. These are not the number of individual shell strikes. Heavy guns resolve each mounting independently. Range is measured from current table positions.
4. Queue all confirmed hits for both sides in the same phase. Queuing and previewing do not inflict damage. Changing phase, clock or turn invalidates queued attacks until reviewed and requeued.
5. Set a seed and choose whether to use the optional D10 penetration rule. **PREVIEW phase damage / criticals** produces the calculations, dice and proposed effects on a private copy of the table.
6. Review the preview, including every **JUDGE REVIEW** item. **APPLY reviewed resolution** commits the phase together. **Undo last table action** restores the complete prior state, including the queue. Any intervening table change invalidates a preview; an applied result cannot be applied twice.
7. Export fleet/resolutions/dice for the play-by-post record. Applied history, dice, pending reviews and casualty state save with the scenario and replicate to clients. This shared table is not a hidden-information report channel.

## Determinations and state changes

- Four-band shell DP and penetration; short/long grouped-barrel multipliers; reaction-fire damage treatment; target special damage modifiers.
- Face-hardened armor reductions by shell family; strict greater-than penetration; optional D10 table; half DP for nonpenetration; thin-armor through-shot damage and fire exclusion.
- Phase damage ratio using DP **after** damage; rounded-down ratio row and D6 critical count; expanded penetrating/nonpenetrating B/C D100 results.
- Component armor exceptions and reuse of the same D100 on failed component penetration. An unchanged armor/penetration comparison reuses the initial optional penetration result. A different protected component gets its own optional penetration check.
- Random mounting allocation including already destroyed mounts; weapon-category transfer if absent; permanent and temporary mounting losses; light battery reductions; engineering and stack losses; boiler explosion damage and associated fire; fire/flood severity; magazine explosions and immediate sinking; rudder, bridge, rangefinder, searchlight and communications records.
- Secondary explosion damage generates further damage-ratio/critical waves. Direct damage to both sides is applied before casualties can affect further orders.
- Massive-damage weapon loss, speed potential and subsequent coasting at half Fast B deceleration; DP exhaustion leaves a destroyed navigation hulk with a recorded D10 × 3-turn sinking deadline. Main magazine explosions sink immediately. Destroyed vessels cannot issue movement or visual firing commands.

The combat inventory is separate from illustrative 3D gun meshes. Logical mounting losses affect the rule checker and saved records; individual visual guns are not removed or rebuilt from casualty data. Light-battery loss is recorded in thirds of the original rating; three losses exhaust it. The current light attack checker reports this rating, but light attacks themselves remain manual.

## Judge packets and underwater damage

For an unlinked weapon or an independently adjudicated attack, choose **Judge surface DP**. Enter final DP, caliber and penetrating/nonpenetrating status. This packet accepts component penetration as already judged. Do not expect another armor, grouping, reaction or ship-specific DP adjustment. Its critical rolls and subsequent effects are still automated. Enter non-shell caliber as zero.

**Judge underwater DP** accepts one confirmed torpedo/mine/ram damage packet per target per preview in Movement Phase. Enter attack DP before the optional narrow torpedo aspect reduction; select the narrow/stern flags only where the torpedo aspect rule applies. The resolver adds the automatic 2D6+4 flooding severity, immediate flood DP, subsequent flooding severity, the underwater critical table and stern engineering/rudder priority. It does not determine whether a torpedo, mine or ram hits, or derive its warhead damage. Resolve successive underwater hits on the same ship separately to retain attack attribution.

## Ongoing effects and repairs

Shell fire/flood effects first become due after three Tactical Turns (+9 minutes); later intervals are 30 minutes. Underwater flood damage is immediate, with the subsequent interval in 30 minutes.

In **Ship records → Casualties**, adjudicate damage control first: adjust severity, clear Active when extinguished/repaired, and record the ruling. In Resolution Phase, confirm that damage control has been reviewed, then **PREVIEW due fire / flooding** to determine the due DP and any new criticals. This also accepts manually logged Fire/Flooding records with a due time. Duplicate application at the same clock is prevented. Effects overdue by a full 30-minute interval require returning to the appropriate clock and adjudicating in sequence.

Automatic assistance does **not** roll damage-control, repair, capsize or conflagration tests. It reports combined severity and its laydown-era requirement. Unknown keel years are not inferred from commissioning dates. Illumination, voluntary slowing for flood control, forced steering, bridge maneuvers and command delay remain judge-applied. The rudder speed cap is included in speed potential. Temporary weapon losses expire as the clock advances; permanent losses require a judge override if a correction is needed.

Clear or correct actual mounting status in **Weapons / ammo**; edit engineering, stack, light and signaling losses or clear the rudder jam in **Auto damage**. Deactivating a casualty record alone does not restore a lost weapon or engineering step. Restoring destroyed status does not repair DP or mounting losses. Turning assistance off stops automatic clock effects and new resolutions; it does not undo previously applied damage.

## Explicit review cases and interpretations

The tool does not invent missing ship-specific facts. These produce review records instead:

- Unconfirmed optical rangefinder fit, ambiguous component armor assignment or unlinked magazine shell damage.
- Torpedo-room explosion damage requiring actual room contents and warhead DP. Launcher loss is recorded; missing explosion DP remains outstanding.
- Adjacent casemate layout and chain explosions. The initial local explosion is applied; adjacency, chain dice and extra gun losses are judged manually.
- Main-magazine blast against a ship in physical contact. Neighbors within 500 yards receive the baseline one-shell DP; contact is not inferred from model centers. Add the other three shell-equivalents after confirming contact.

The following conventions are visible in the report and can be corrected by the judge:

- Penetrating criticals are the **floor** of total criticals times the penetrating share of phase DP; the remainder use the nonpenetrating table. The rule gives the proportional split without a fractional-critical rounding procedure.
- Where multiple hits could originate a critical, a separate seeded selection weights candidates by their DP. This retains their shell/through-shot/component-penetration properties.
- DP stays fractional in the shared DP/percentage ledger. Percentage severity reductions round down, minimum one percent, following the printed fire example.
- A damage ratio of at least 3 leaves at most 10% original DP and uses the extrapolated 3.0 row for its critical count. It never restores DP if actual damage already left less than 10%.
- At 25% DP remaining, the specified primary/secondary batteries and torpedoes stop working. At 10%, all weapons stop working. Tertiary guns are not silently added to the first list.

To-hit rolls, detection, individual firing arcs needing source review, shell-date eligibility, ammunition expenditure, loading cycles, aggregate light attacks and torpedo hit determination remain manual. A visual salvo does not prove eligibility or expenditure. This release automates confirmed-hit damage and supported critical consequences, not the entire combat sequence.

## Persistence and verification

Old saves gain an explicit `damageVersion` migration with assistance disabled. Network protocol is **12**; every participant must use the same build. The current catalogue's known unresolved weapon identities remain visible and require a judge DP packet.

Limits fail before applying a partial result: 128 queued packets, 2,048 dice, 32 secondary-damage waves, 128 casualty records per vessel, 20 detailed resolutions, 1,024 applied IDs and a 190,000-byte compact snapshot budget. Export and archive detailed history before it fills. Applied IDs remain to prevent reuse. Use **Export then archive inactive casualties** in Ship records to free completed records. Reconcile active effects in an exported state when necessary.

Build method: `Ironclads.Editor.ProjectBuilder.DeliverPantelleriaAutoDamage`. The editor suite passed **2,182 checks**, including **512 damage-specific checks** and 247 sampled critical rolls. It covers read-only previews, repeatability, stale/double apply rejection, simultaneous damage, armor exceptions, explosion effects, ongoing casualties, save migration and transport budgets. Standalone/multiplayer verification reports are saved under `Artifacts/Pantelleria/AutoDamage/`.


Delivery also passed the rendered standalone fleet regression (including automatic preview/apply, Undo and save/load) and a real host/two-guest TCP regression with automatic damage and dice-history replication. Reports: `Runtime-Delivery/runtime-verification.txt` and `Network-Delivery/lobby-0.txt` through `lobby-2.txt` under that artifact directory.
