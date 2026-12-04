# Pantelleria named saves

Launch `.\Start-Ironclads.ps1 -Pantelleria` (1.12.4-dev). Open **Results / save**;
named saves are at the top of its scrolling panel.

Enter a name such as `Friday match - initial deployment`, then choose **Save as
named game**. Selecting a name in the saved-game list fills the name field;
choose **Load named game** to restore it. The list is newest first; Refresh picks
up changes made outside the app. **Open saved games folder** opens the location.

To keep a new checkpoint, change the name before saving. For an existing name,
the button reads **Update named save (keep previous backup)**. Updating atomically
replaces its JSON and keeps the previous version as `.json.bak`. All 42 ships,
orders, clock, movement, ammunition and combat/damage records use the existing
scenario format. Loading validates the file before replacing the table and
records Undo. Only the table manager can load a game during multiplayer play.

Names support letters, numbers, spaces, hyphens, underscores, parentheses and
apostrophes, up to 64 characters. Filename paths and Windows device names are
rejected. Saves live in `PantelleriaSaves` under the app's persistent-data folder.
They are separate from the ACW campaign desk. The original **Save table / Load
table** quick-save buttons and `pantelleria-1901.json` remain available.

Typing a name suspends camera keyboard shortcuts. Click the map to release text
focus. Named saves are local files; loading through the host changes the shared
table using its existing networking and Undo behavior.

Build: `Ironclads.Editor.ProjectBuilder.DeliverPantelleriaNamedSaves`. The launcher
prefers `Builds/Windows-Pantelleria-NamedSaves`.

Validation: 28 isolated save-store checks passed, covering independent names,
complete fleet roundtrips, repeated update/backup behavior, sorting, invalid
names, corrupt/wrong-module files, and preserving existing files after rejected
writes. The standalone panel was visually reviewed and the existing complete
fleet, placement, movement, orders, combat, save/load and module-switch regressions
passed without logged runtime errors. Reports and the panel screenshot are in
`Artifacts/Pantelleria/NamedSaves/`.
