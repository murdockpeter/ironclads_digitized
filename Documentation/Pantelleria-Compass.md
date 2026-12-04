# Pantelleria header compass

The small compass immediately beside the selected ship/class name has a red
needle for true North. Its needle follows North's projected direction as the
camera rotates. The N moves with the red tip; the pale half points south.

Click the compass to orient the sea view north-up. The camera keeps its current
location, zoom, tilt and selected ship. This rotates the view, without moving
ships or changing their headings, orders or clock. Normal mouse orbit remains
available afterward. A pending click placement is retained; clicking the compass
does not place a ship. The compass is part of the header and disappears in both
H modes with hidden panels.

The compass is available in the sea view, beside the ship name. It does not
force a vertical overhead view or apply orders to the fleet.

Launch `.\Start-Ironclads.ps1 -Pantelleria` (1.12.7-dev), or use the existing
**Pantelleria - Resume Last Save** desktop shortcut; its launcher selects the
updated player. Build: `Ironclads.Editor.ProjectBuilder.DeliverPantelleriaCompass`.

Validation passed for all four cardinal needle directions, vertical on-screen
North after clicking, unchanged camera target/zoom/tilt/selection, unchanged
fleet state, repeated clicks, and safe interaction with pending ship placement.
Rotated and north-up screenshots were visually reviewed. The full existing
fleet, resume, display-cycle, movement, combat, orders and save/load regression
passed without logged runtime errors. Reports and images are in
`Artifacts/Pantelleria/Compass/Runtime/`.
