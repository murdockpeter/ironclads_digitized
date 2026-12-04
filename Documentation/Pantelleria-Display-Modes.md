# Pantelleria display modes

Launch `.\Start-Ironclads.ps1 -Pantelleria` (1.12.5-dev).

H cycles three local display modes:

1. First press: hide the admin, header and footer panels; keep ship labels and
   square selection markers visible across the wider view.
2. Second press: hide those labels and markers too, leaving a clean 3D view.
   No H hint or other HUD text is drawn in this mode.
3. Third press: restore the normal panels and labels.

Camera controls and click placement remain available with the UI hidden. The
cycle does not change the game state, clock, orders, camera position or saves.
Typing H in the named-save field still enters text; click the map to leave text
editing before using the shortcut.

The cycle is shared by tactical modules in this player. The ACW operational
campaign desk keeps its separate existing H toggle.

Build: `Ironclads.Editor.ProjectBuilder.DeliverPantelleriaDisplayModes`. The
launcher prefers `Builds/Windows-Pantelleria-DisplayModes`.

Validation: six display-mode checks passed, including repeated cycles and
unchanged fleet, clock and camera state. Screenshots of all three stages were
visually reviewed; the second stage contains no HUD text or selection markers.
The full existing fleet/placement/movement/orders/combat/save/module regression
also passed without logged runtime errors. Reports and captures are in
`Artifacts/Pantelleria/DisplayModes/Runtime/`.
