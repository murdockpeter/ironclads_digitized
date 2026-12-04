# Pantelleria detection and identification guides

Use the desktop resume shortcut or `.\Start-Ironclads.ps1 -Pantelleria` with
1.12.9-dev. A short **right-click on a ship or its square marker** opens its
observability menu. A short right-click on empty water uses the selected ship.
Choose **Show sighting / identification rings**, then **Fit observability rings
in view** if the circles extend outside the current close-up. Right-drag still
orbits the camera. Placement mode keeps right-click as Cancel; turn placement
off to use the context menu. Escape closes the context menu before quitting.

The observer stays fixed until you choose another observer. The guide is based
on its nearest opposing afloat ship, named in the legend. It updates with their
positions and the target's speed/boiler state. The initial OOB uses annex size B
for all 42 ships; model dimensions and Hood's gunnery-only size exception do not
change these sighting-table sizes.

## Initial scenario conditions

In Mahan's Wake, printed pp.70-71 (PDF 71-72): 1430 on 14 February 1901;
visibility 60%; wind 20 kn from 260; sea state 5; all forces initially 15 kn.
DoB v1.1 chapter 4, printed 4-1 to 4-4 (PDF 26-29), gives these unmodified
daylight B/B detection bands:

| Detection probability column | Range, yards |
|---|---:|
| 10% | 21,500 |
| 25% | 20,500 |
| 50% | 18,500 |
| 75% | 16,000 |
| 100% | 14,500 |

A D100 check is normally required during the Detection Phase, measuring to the
nearest ship in each formation. These are nominal, unmodified table bands;
cueing and coast-background modifiers remain for the judge. A detected contact
is maintained under the conditions in section 4.1.1. Optional intermediate-turn
sighting (4.1.3) instead uses unadjusted maximum sighting range without a roll;
it requires agreement and should not be confused with the 14,500-yard 100% band.

### Smoke is an earlier warning

The printed 4-2 modifier and 4.5.1 (printed 4-6 / PDF 31) allow heavy stack smoke
to be detected at twice normal daylight range. Every initial 15-kn ship is at
least 75% of its annex maximum, qualifying for the automatic heavy-smoke clause.
The guide doubles each normal probability-band distance, capped at 52 kyd:
43,000 / 41,000 / 37,000 / 32,000 / 29,000 yards. This is a smoke contact, not
proof that the hull, flag or class is visible. Visual particle density is not
used to determine rule eligibility.

The national lead ships Britain/France start about 29,552 yards apart, but the
editable division-column preset brings Canopus and Terrible to about 27,830
yards. Their formations can therefore produce smoke contacts in the 100% band
at the initial setup. This does not mean every ship or national commander has
automatically received the report: optional information-sharing rule 4.2 and
signaling delays remain umpire decisions.

At wind 20 kn or more, optional battle-smoke obstruction is dispersed under
4.5.2. That is separate from detecting high-speed stack smoke.

## Identification is not three guaranteed distance thresholds

Normal rules (4.1.4 introductory text) identify a visually spotted ship by class
immediately. The overlay's **Optional identification rule 4.1.4** checkbox is
on initially because the requested nationality/class stages use that optional
rule. Switching it off shows ordinary detection bands and the normal-rule note.

With the optional rule, the ship must have been detected in the previous
Tactical Turn before a D10 classification attempt. The B observer's hull-up
horizon is 19,000 yards from the 100% table, independent of the 60% sighting
maximum. The nationality/class circles are outer distances where a successful
result becomes *possible*, derived from the published D10 table and modifiers:

| Unmodified daytime range | Nationality chance per eligible D10 | Class chance |
|---|---:|---:|
| >19,000 yd | 0% in the initial 60% case | 0% |
| >18,500 to 19,000 yd | 20% | 0% |
| >16,000 to 18,500 yd | 30% | 10% |
| >14,500 to 16,000 yd | 40% | 20% |
| <=14,500 yd | 50% | 30% |

Thus the optional nationality ring is 19 kyd and the class ring 18.5 kyd for the
initial setup. Neither ring guarantees identification. Smoke-only contact does
not satisfy the prior ship-contact requirement. The prior-contact checkbox is
the judge's assertion, not an automatic detection log; changing the nearest
target clears it. No detection/classification dice are rolled by this display.

## When initial forces reach those ranges

These projections reproduce the app's editable 500-yard columns / 800-yard lanes
and assume all initial courses and 15-kn speeds continue unchanged. Each entry
is the first opposing ship pair, not every ship in either national fleet. The
times below use checks at three-minute increments from 1430:

| Opposing forces | First ship-sighting opportunity (D100) | First 100% ship band |
|---|---|---|
| Britain / France | 1442 | 1454 |
| Britain / Russia | 1500 | 1509 |
| Italy / France | 1512 | 1524 |
| Italy / Russia | 1515 | 1527 |

For Britain/France, optional nationality becomes geometrically possible at the
1445 check and class at 1448, *provided* the prior-contact condition and D10 roll
are satisfied. These are not promised identification times. Maneuvers, altered
formations, weather, contact modifiers and different turn/check schedules change
the result. Continuous crossing times and initial pairs are recorded in
`Artifacts/Pantelleria/Observability/initial-encounters.json`.

A single 30-minute fleet jump does not stop at a contact-range crossing. Use
three-minute checks when closing, or the proportional intermediate movement
allowed by section 3.1 (printed 3-1 / PDF 20), to avoid skipping the first
sighting opportunity. The app uses its existing exact navigation conversion;
the rulebook's three-minute movement shortcut is approximate.

## Scope and display behavior

This is a daylight, B/B reference overlay for the existing scenario, not a fog-of-war
system: truth labels and models on the private umpire map remain visible. It
does not publish reports or grant knowledge to either side. It does not detect
intervening land, resolve cues/background/squalls, or automate information sharing.
At night it withdraws the daylight rings and asks for the chapter 4 night and
illumination rules rather than presenting daytime identification as valid.

Printed visibility tables are used without interpolation; an in-between value
uses the displayed lower table. Target speed <=5 kn drops one table. Optional
battle smoke can be toggled by the judge and reduces one table only below 20 kn
wind. These adjustments and the displayed classification odds require judge
review when combining conditions beyond the initial setup. Burning targets may
also supply smoke; otherwise cold boilers do not create stack smoke.
Lower-speed heavy-smoke rolls under 4.5.1 are not resolved here; without an
automatic high-speed or recorded-fire signature the legend says smoke is not
established, rather than asserting that no smoke contact is possible.

H once hides the panels but retains ring geometry and labels; H twice gives a
clean view with all ring graphics/text hidden; H a third time restores the UI.
Context and legend clicks are excluded from camera/placement map clicks. The
overlay changes no ship state, contacts, ammunition, clock or save schema.

Numeric tables are generated from the privately supplied rulebook by
`Tools/build-pantelleria-observability.py`; the source PDF is unchanged and no
source scans are bundled. Build entry:
`Ironclads.Editor.ProjectBuilder.DeliverPantelleriaObservability`.

## Validation

The 1.12.9-dev delivery passed 93 source-table and sighting checks, followed by
the player runtime suite. Runtime checks cover the context menu, placement/UI
exclusion, five initial rings, all three H display modes, hiding/restoring rings,
and unchanged scenario data after viewing/fitting the guides. Screenshots and
the runtime report are in `Artifacts/Pantelleria/Observability/Runtime`.
