# Pantelleria click placement

Launch with `.\Start-Ironclads.ps1 -Pantelleria` (1.12.3-dev or later).

Choose **Click to reposition ships**, click a hull or its square marker, then click
the water at its new position. Clicking a different ship switches the pending
selection. Each successful placement clears the pending selection, ready for
the next ship. Right-click cancels a pending move and still operates the camera.
Turn the mode off when setup is complete.

Placement changes position only. Heading, speed, orders, game clock and movement
allowance are retained. **Undo last table action** restores the previous state.
Normal ship-control permissions and map limits apply; sunk ships cannot be picked.
Clicks on the sidebar, header or footer do not place ships. Camera drags and
Alt-click measurement are separate from placement. The mode also works with the
controls hidden using H. Outside the mode, the existing Shift-click shortcut remains.

The mode is local UI state and does not change the save format or network protocol.
The launcher prefers `Builds/Windows-Pantelleria-Placement`. Build using
`Ironclads.Editor.ProjectBuilder.DeliverPantelleriaPlacement`.

Runtime verification checks selection across all 42 hulls, two-click placement,
UI exclusion, hidden controls, sunk selection, exact Undo, and preservation of
all non-position ship and fleet data, alongside the existing fleet regressions.

Validation passed in the delivered standalone player: all 42 selections, placement
and Undo checks, plus the full existing fleet/movement/orders/combat/save/module
regressions. The measured placement error was 0 pixels (about 0.0022 m at Hood's
test position). Placement constructs its direction in camera space to avoid
near-plane precision loss at the fleet's large world coordinates. Reports and
captures: `Artifacts/Pantelleria/Placement/Runtime-Verified/`.
