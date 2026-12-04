# Pantelleria one-button fleet turns

Launch `.\Start-Ironclads.ps1 -Pantelleria` (1.12.8-dev), or use the desktop resume
shortcut. Open **Fleet / orders**. The two buttons remain above the scrolling
orders area:

- **Move ALL ships — 3 minutes**
- **Move ALL ships — 30 minutes**

Set each division's course/speed preset and choose **Set these orders for the
division**, or edit individual course/speed fields below it. **Show all 42 ships'
orders** opens the entire roster for direct editing. Courses are true degrees,
speeds are knots, and R means astern. Staged orders are saved with the game;
typing them does not move ships. Invalid entries block the fleet buttons until
corrected. Keyboard camera shortcuts pause while an orders field is being edited.

One fleet-button click applies each active ship's plotted heading, speed and
astern order; moves all nationalities; advances the clock by the chosen interval;
increments the turn once; and resets movement rulers. No separate Apply, interval
selection or End Turn is required. It retains the camera location and zoom.
**Undo last table action** restores the entire previous turn with one click,
including positions, clock and timed effects, while retaining the staged orders.

If ships have already moved manually this turn, only their unused portion of the
chosen interval is moved. A ship that has already spent the whole interval stays
where it is. If time already spent exceeds the chosen interval, or any active
ship would leave the board, the whole action is rejected before anything moves.
Sunk/destroyed ships do not move. Stopped ships remain stationary. Existing
automatic timed effects run as they do when manually ending a turn.

These are straight-line umpire movement tools at the entered orders, not an
automatic adjudication of acceleration, turn advances/losses, encounters,
collisions, grounding or combat. Approve the orders before advancing. The existing
manual per-division and clock controls are under **Show advanced manual movement
controls**; per-ship tools remain in **Ship movement**.

Only the host/umpire can advance the whole fleet in multiplayer; individual
captains can stage their own orders. The host can stage all nationalities without
claiming every ship. The existing snapshot protocol carries the result to guests.

Build: `Ironclads.Editor.ProjectBuilder.DeliverPantelleriaFleetTurns`.

Validation: 268 editor checks passed for every ship at both durations, varied
bearings, astern/stopped/inactive ships, previously consumed movement, clock and
turn increments, roundtrip saves, whole-action rejection and timed effects.
Standalone checks passed staging, both fleet buttons, exact whole-turn Undo,
camera retention, host control of unassigned fleets and guest rejection. The
complete existing fleet/compass/display/placement/combat/save/module regressions
also passed without logged runtime errors. Reports and captures are under
`Artifacts/Pantelleria/FleetTurns/Runtime-Release/` and its parent directory.
