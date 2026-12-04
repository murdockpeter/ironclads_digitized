# Resume Pantelleria from the desktop

Double-click **Pantelleria - Resume Last Save** on the Windows desktop.
The shortcut runs the repository launcher with `-ResumePantelleria`, which
selects the current player and passes `-resume-pantelleria` to the game.

The game compares the modification times of all named `PantelleriaSaves/*.json`
files and the original `pantelleria-1901.json` quick save. It validates and loads
the newest primary file. Backups and temporary files are excluded. Startup does
not write any saves. With no saves, it opens the original setup; an unreadable
or invalid newest file produces a status message and leaves the saved files
unchanged, rather than silently selecting an older game.

Command-line equivalent: `.\Start-Ironclads.ps1 -ResumePantelleria`.
The regular `-Pantelleria` command still opens the initial setup.

Recreate the shortcut with `.\Tools\New-PantelleriaShortcut.ps1` after building
`Ironclads.Editor.ProjectBuilder.DeliverPantelleriaResume` (1.12.6-dev). The
shortcut uses the Windows desktop folder, including redirected desktops, and
the repository launcher so later preferred builds can be selected normally.

Validation: 35 save-store checks and six standalone resume checks passed,
covering named/quick-save priority, complete fleet/model restoration, read-only
loading, empty stores and invalid newest files. The existing full fleet
regression also passed. The desktop link target and arguments were verified;
existing user save hashes and modification times remained unchanged. Reports
are under `Artifacts/Pantelleria/Resume/`.
