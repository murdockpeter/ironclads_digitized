# Ironclads — Ferrol & Hampton Roads
**St. Louis bespoke model (1.12.10-dev).** An independent French hull with tumblehome, twin 305 mm gunhouses, two funnels and military masts, a fitted central battery and boat deck. Launch `./Start-Ironclads.ps1 -Pantelleria`; select France / French 1st / St. Louis. The Fleet panel retains the previous-model comparison. [Model, evidence and limits](Documentation/StLouis-Replacement-Prototype.md).

**Pantelleria observability (1.12.9-dev).** Short right-click a ship and choose **Show sighting / identification rings**. The daylight guide distinguishes heavy smoke, ship sighting, optional nationality/class possibilities and the 100% detection band. Right-drag still orbits. Identification remains a judge/D10 decision; the private map is not fog of war. [Rules, initial contact times and controls](Documentation/Pantelleria-Observability.md).

**Pantelleria one-button fleet turns (1.12.8-dev).** Set courses/speeds in **Fleet / orders**, then choose **Move ALL ships — 3 minutes** or **30 minutes**. One click applies the plotted orders, moves both sides and advances the clock. One Undo restores the whole turn. [Fleet turn guide](Documentation/Pantelleria-Fleet-Turns.md).

**Pantelleria compass (1.12.7-dev).** Click the compass beside the ship name to orient North toward the top of the view. Its red needle shows true North as you orbit. Location, zoom, tilt, selected ship and game state are retained. The desktop resume shortcut uses this build. [Compass guide](Documentation/Pantelleria-Compass.md).

**Pantelleria desktop resume (1.12.6-dev).** **Pantelleria - Resume Last Save** opens the newest named or original quick save without modifying it. Command: `./Start-Ironclads.ps1 -ResumePantelleria`. [Shortcut guide](Documentation/Pantelleria-Resume-Shortcut.md).

**Pantelleria H display cycle (1.12.5-dev).** Press H once for panels hidden with ship labels visible, again for a clean 3D view, and a third time to restore the normal interface. Camera controls and placement remain available. [Display modes guide](Documentation/Pantelleria-Display-Modes.md).

**Pantelleria named saves (1.12.4-dev).** Open **Results / save**, enter a name and choose **Save as named game**. Select an existing game to load or update; updates retain the previous version as a backup. Original quick saves remain available. [Named saves guide](Documentation/Pantelleria-Named-Saves.md).

**Pantelleria click placement (1.12.3-dev).** Choose **Click to reposition ships**, click a hull or square marker, then click its new water position. Right-click cancels a pending move; Undo restores the previous state. Heading, speed, clock and movement allowance are retained. Works with H-hidden controls. Launch `./Start-Ironclads.ps1 -Pantelleria`. [Placement guide](Documentation/Pantelleria-Click-Placement.md).

**ACW operational map (1.12.2-dev).** Launch `./Start-Ironclads.ps1 -Campaign`. **MAP POSITIONS** offers All positions / Union only / Confederate only for ships and support markers, with filtered labels and selection. **Open Operational Map — ACW Breakout** is available near the top of the Civil War tactical panels. [Campaign guide](Documentation/Breakout-Campaign.md).

**Pantelleria optional automatic damage (1.12.1-dev).** The judge can enable confirmed-hit damage and critical determination across all 42 vessels: queue a phase, preview seeded dice and supported consequences, then apply with Undo. Includes shell/armor calculations, mounting and engineering losses, fires/flooding, magazine effects, saved audit logs and explicit reviews for unresolved cases. Manual play remains available; to-hit, damage-control and listed exceptions are still judged. Launch `./Start-Ironclads.ps1 -Pantelleria` and open **Auto damage**. [Resolver guide](Documentation/Pantelleria-Automatic-Damage.md) · [Fleet records and coverage](Documentation/Pantelleria-Combat-Records.md).

The left admin panel now includes a bottom horizontal scrollbar for wide controls, alongside vertical scrolling.

**Re Umberto replacement (1.10.24-dev).** An independent Italian hull with a single military mast, forward funnels abreast, open twin barbettes and a fitted deck. 158,752 vertices and 834 mesh components, comparable to the generated model. Launch `./Start-Ironclads.ps1 -Pantelleria`; select Italy / Italian 1st / Re Umberto and Inspect selected ship. Sicilia and Sardegna remain generated pending individual research. [Sources, limits and comparison](Documentation/ReUmberto-Replacement-Prototype.md).

**Bouvet Jane's reference revision (1.10.23-dev).** The supplied page guides a 121.01 m waterline, 8.53 m bow gun axis and 6.40 m aft/wing axes, with a revised quarterdeck, clustered amidship guns and stacked bridge galleries. Mixed gunhouse paint is retained. 161,965 vertices and 946 mesh components. Launch `./Start-Ironclads.ps1 -Pantelleria`; select France / French 3rd / Bouvet. [Measurements, model and source limits](Documentation/Bouvet-Replacement-Prototype.md).

**Operational campaign desk (1.10.18-dev).** H hides/restores the UI for full-window map shots. Revised KS guides: 25 named ships, 31 support-resource groups, another fourfold ship-marker mesh increase, and preserved NLCD 2021 map colors. Launch `./Start-Ironclads.ps1 -Campaign`. [Geography and visual update](Documentation/Campaign-Geography.md).

**Canopus replacement prototype (1.10.15-dev, additional fittings).** An independent swap-in prefab for Canopus, with a class-specific silhouette, inferred underwater form, revised casemates and early-appearance upperworks. Compare it with the previous model in the Fleet controls; Ocean remains the original model. `./Start-Ironclads.ps1 -Pantelleria` selects the prototype build. [Model, sources and comparison](Documentation/Canopus-Replacement-Prototype.md).

**Pantelleria historical hull research.** [TODO and research sequence](Documentation/Pantelleria-Historical-Hulls-TODO.md), [42-ship reference tracker](Documentation/Pantelleria-Hull-Research.csv), [source register](Documentation/Pantelleria-Hull-Sources.csv) and [reference worksheet](Documentation/Pantelleria-Hull-Reference-Template.md) for replacing the shared hull templates with historically researched shapes.

**Pantelleria hull contact and seas (1.10.12-dev).** Wave-driven hull motion, crest-contact foam and brief impact droplets, finer near water, and speed/length-scaled displacement wash. Recessed gun bores and bridge-window trim finish the existing detailed models; individual hull/deck weathering remains. `./Start-Ironclads.ps1 -Pantelleria` selects this build. [Guide, references and validation](Documentation/Pantelleria-Seas.md).

**Pantelleria rigging flags (1.10.7-dev).** Animated full-dress strings with 26 extra flags/pennants per ship, or twelve flags on yardarm hoists. Choose **Weather → Rigging flags**; colours-only remains available. Displays are decorative and do not issue game orders. Existing ship geometry and supported mounts remain. [Guide and period references](Documentation/Pantelleria-Rigging-Flags.md).

**Pantelleria polish (1.10.6-dev).** Richer painted surfaces, restrained hull weathering, warmer planked decks and more varied, less uniform coal exhaust across all 42 ships. Geometry, supported mounts and animated colours are retained. `./Start-Ironclads.ps1 -Pantelleria` selects this build. [Changes and verification](Documentation/Pantelleria-Polish.md).

**Pantelleria mounting repair (1.10.5-dev).** Exposed main guns now have visible carriage beds, cheeks, bearings and recoil slides; secondary/light guns gain pedestals and supported platforms. Existing gun axes, muzzle points and battery groups are retained. `./Start-Ironclads.ps1 -Pantelleria` selects this build. [Explanation and checks](Documentation/Pantelleria-Gun-Mounts.md).

**Latest Pantelleria: third detail pass (1.10.4-dev).** The same `./Start-Ironclads.ps1 -Pantelleria` command opens the latest build. All 42 ships gain planked decks, finer hulls and gunhouses, ribbed boats, mast ladders, fighting-top rails and improved gun/deck fittings. Animated national colours remain. Measured against the preceding flags build: **2.31× vertices and 2.05× render meshes** per ship on average. [Changes and validation](Documentation/Pantelleria-Detail3.md).

**Pantelleria fleet action (1.10.3-dev / protocol 10).** Run `./Start-Ironclads.ps1 -Pantelleria` for the fictional 1901 Mediterranean scenario: 42 ships, four national fleets and fourteen divisions. Includes [animated national ensigns and commissioning pennants](Documentation/Pantelleria-Flags.md), driven by apparent wind and ship motion. Second detail upgrade adds rounded gunhouses, finer hulls/railings/boats, gun jackets, funnel bands, ventilators, ladders, searchlights, anchors and scuttles, averaging 2.25× vertices and 1.98× render meshes over the first upgrade. Includes division orders/movement, an umpire result ledger, a separate save slot and a 32-player lobby. [Module guide](Documentation/Pantelleria-Module.md), [original baseline](Documentation/Pantelleria-Pass1-Baseline.csv), [first upgrade](Documentation/Pantelleria-Detail1-Comparison.csv) and [second upgrade](Documentation/Pantelleria-Detail2-Comparison.csv).

**Geographic Breakout campaign (1.9.1-dev).** Run `./Start-Ironclads.ps1 -Campaign` for the 3D James River campaign on a real GSHHG shoreline, USGS river-polygon and 3DEP elevation basemap, extending from the upper James through the Virginia Capes. Includes geographic placement, north-up views, scale/range tools and migration of existing campaign saves. Simplified ship markers and umpire adjudication remain. [Geographic map guide](Documentation/Campaign-Geography.md).

**Breakout! 3D campaign desk (1.9.0-dev).** Run `./Start-Ironclads.ps1 -Campaign` for the supplied December 22, 1864 Kriegsspiel: all 19 vessels on a 3D schematic river board, editable readiness and command plans, preparation/live phases, a flexible operational clock, delayed orders and intelligence, timed umpire events, private saves and separate Union/Confederate dispatch exports. This is a private umpire tool; movement, combat and escape remain adjudicated. [Campaign guide](Documentation/Breakout-Campaign.md).


**Close Action attached-head revision (1.8.13-dev):** the hull closes at its own stem, with a separate bow assembly containing curved timber headrails, open supports, the central knee, figurehead and rigid bowsprit.



**Close Action rounded-bow revision (1.8.12-dev):** compact head projection, rounded cheeks into the central stem and smooth planking across the painted bands on all ten prototypes.



**Close Action slimmer-bow revision (1.8.11-dev):** a shorter forecastle, finer upper bow sections and open headrail framing, with the lower hull still joined to the curved stem on all ten prototypes.



**Close Action integrated-bow revision (1.8.10-dev):** the forward hull and forecastle now meet the curved stem and figurehead support, with continuous planking and closed interiors across all ten prototypes.



**Close Action curved-head revision (1.8.9-dev):** an upward-sweeping knee, curved trailboards and headrails, and raised figureheads with clearance beneath the straight bowsprits on all ten prototypes.



**Close Action interior and bow ornament revision (1.8.8-dev):** closed inner hull bottoms, solid gun decks and ceilings, interior supports, and original carved/gilded bow structures across all ten prototypes. [Visual guide and references](Documentation/Close-Action-Visuals.md).



**Close Action headsail revision (1.8.7-dev):** three smaller, separate bow-area sails on their own stays across all ten prototypes, with independent wind animation and visibility by sail setting.



**Close Action bow and rig revision (1.8.6-dev):** straight bowsprits with parallel overlapping jibbooms, refined bow/stem/forefoot contours on all ten prototypes, and fuller canvas at every wind strength.



**Close Action powder revision (1.8.5-dev):** smaller, barrel-scaled plumes with a shorter outward throw, retaining slow-rising grey smoke lasting up to three minutes and farther-carrying reports with a longer rolling tail. [Smoke and audio guide](Documentation/Close-Action-Powder-Smoke.md).



**Close Action canvas revision (1.8.3-dev):** fuller wind-driven sails with smooth random gusts, small traveling folds and independent timing per sail and ship. Includes the ten class/family prototypes, station-based hull contours and visible weather controls from 1.8.2-dev. [Hull and weather guide](Documentation/Close-Action-Hull-Contours.md). [Visual guide and sources](Documentation/Close-Action-Visuals.md).



**Close Action module (protocol 9).** Run `./Start-Ironclads.ps1 -CloseAction` for Scenario 6, Nelson vs Brueys: 23 ships and three published force variants. Includes detailed sailing-ship models, chart-based movement and normal gunfire, sealed simultaneous orders, crew/sail logs, signals, saves, and a large multiplayer lobby. Complex critical hits, boarding, scattering and maintenance remain umpire-assisted. [Module guide and rule coverage](Documentation/Close-Action.md). The launcher now prefers `Builds/Windows-CloseAction-HeadFraming` for all modules.



**Stonewall at the Gates player briefings:** [Confederate PDF](Documentation/Briefings/Stonewall-at-the-Gates-Confederate.pdf) and [Union PDF](Documentation/Briefings/Stonewall-at-the-Gates-Union.pdf). Revised breakout objective: at least one Confederate ironclad free and clear beyond the forts, with onward open-sea transit abstracted. Includes full METT-TC, OCOKA, SMEAC, synchronization matrices and a shared 60-turn match contract.



**Local development: expanded coastal chart (1.7.1-dev).** Hampton Roads and Stonewall at the Gates now use a 480 ? 380 grid of 100-yard hexes across the modeled coastal region, with additional room beyond its shores. Existing positions/IDs are preserved; extended coordinates use `column/row` when they exceed the original two-digit range. Camera travel and coordinate entry cover the enlarged board. The launcher prefers `Builds/Windows-ExpandedChart`. Multiplayer requires matching protocol 8 builds. Tests were not run for this change, as requested.



**Stable release: v1.7.0 ? enhanced multiplayer.** [Download the Windows x64 ZIP](https://github.com/murdockpeter/ironclads_digitized/releases/latest), extract everything and run `Ironclads.exe`. Includes all scenario modules and the protocol 7 lobby. The app checks for newer stable GitHub releases at startup; every scenario has **Check for updates** and a startup-check preference. Downloads and installation are manual. [Release notes](Documentation/RELEASE-1.7.0.md).



The entries below record earlier development deliveries.



**Latest: multiplayer lobby (1.7.0-dev / protocol 7).** `Start-Ironclads.ps1 -James1865` opens `Builds/Windows-Multiplayer` with six human ship commanders and an optional separate host/umpire. Includes an in-app direct TCP lobby, captain names and preferred sides, multiple ships per player, ready/start, host-approved control requests during play, reassignment and authenticated reconnect. All modules use the new lobby; every participant needs the matching build. [Connection and control instructions](Documentation/MULTIPLAYER.md).



**Latest: offset broadside measuring arcs.** Gunnery now offers port, starboard or both nested arcs from a movable pivot across the ship: Confederate 16?/40? and wooden / Union casemate 20?/50?, plus custom angles. The pivot offset and length are adjustable. `Start-Ironclads.ps1 -Ferrol` (or `-James1865`) opens `Builds/Windows-Broadside`. [Measuring controls and calibration](Documentation/GUNNERY-TOOLS.md).



**Latest: Stonewall at the Gates (1.6.0-dev).** `Start-Ironclads.ps1 -James1865` opens a new local Yaquinto Ironclads scenario: Onondaga, Mahopac and Sangamon versus Stonewall, Virginia II and Fredericksburg. Includes five new modeled ships, six-ship hex orders, turret training, arbitrary targeting, working batteries, smoke, coastal scenery and save/load. [Alternate-history briefing, ship outfits, objectives and sources](Documentation/Stonewall-at-the-Gates.md).



**Latest: sea audio controls (1.5.4-dev).** Use the always-visible **Sea sounds ON/OFF** button to mute ocean and wind ambience independently of cannon reports. Weather also offers a sea-volume slider. Both preferences are local and remembered between launches. `Start-Ironclads.ps1 -Ferrol` opens the latest `Builds/Windows-SeaAudio` player.



**Latest: photographed ship sheets (1.5.3-dev).** The local reference viewer uses `contextonly/ShipSheets/USS_Niagara.jpg` (the existing 1863 card) and the new `CSS_Stonewall.jpg` photograph. Open either under **Sources**; sheets fit the available space initially and have zoom, scrolling and a **Fit sheet** button. These private images remain ignored by Git. The selected 1865 Niagara working battery is retained. `Start-Ironclads.ps1 -Ferrol` uses `Builds/Windows-ShipSheets`.



**Latest: Niagara stern and paint (1.5.2-dev).** `Start-Ironclads.ps1 -Ferrol` opens the latest build with a raked round counter, finer lower stern, fitted gallery and near-black/off-white paint based on the retained 1863 photograph. Keeps the expanded map and 2,000-yard opening range. [Revision and historical limits](Documentation/Niagara-Stern-Revision.md).



**Latest: Ferrol playtest board (1.5.1-dev).** `Start-Ironclads.ps1 -Ferrol` opens the latest build with an 82 x 74, 100-yard hex chart and ships 20 hexes (2,000 yards) apart on reciprocal headings. This doubles both board dimensions. Use it offline for umpired orders and movement; End Turn advances time without moving ships. [Playtest setup](Documentation/Ferrol-Playtest.md).



**Latest: supplied Monitor/Virginia comparison (1.5.0-dev).** `Start-Ironclads.ps1 -SuppliedModels` opens optional hybrids using the user-provided OBJ/texture pairs. Sources offers per-ship local appearance switches. Monitor reuses the supplied hull with our detailed working turret; Virginia reuses most of the supplied exterior with our ten fitted guns and a source-funnel smoke binding. Originals remain selectable. [Comparison, counts and reuse details](Documentation/Supplied-Ship-Models.md).



**Latest: detailed Hampton Roads coastline (1.4.1-dev).** The local coast now uses full-resolution GSHHG shorelines and a USGS elevation grid sampled four times more closely in both directions. Continuous curved beach profiles, sand-to-meadow transitions and low outcrops replace straight independent strips. `Start-Ironclads.ps1` uses `Builds/Windows-Coastlines`; inspect the beach landmark under Scenarios. [Sources, measurements and limits](Documentation/Hampton-Coastline.md).



**Latest: CSS Patrick Henry at Hampton Roads (1.4.0-dev).** Run `Start-Ironclads.ps1 -PatrickHenry` for the new Confederate supporting side-wheeler, or add `-IronFire` for continuous movement. Includes a twelve-gun working battery, measured movement, rotating paddle wheels, funnel/powder smoke and save/load. The Virginia player controls her in TCP play; matching protocol 6 builds are required. [Instructions, sources and reconstruction limits](Documentation/Patrick-Henry.md).



**Latest: Ulsan bow closure and yellow funnels (1.3.2-dev).** `Start-Ironclads.ps1 -Ulsan` opens `Builds/Windows-Ulsan-BowFix/Ironclads.exe`. Cruiser bow/stern profiles are sealed, with exact deck-edge joins. Russian ships use yellow funnels with black caps as a user-selected scenario identification scheme, retaining olive hulls. [Notes](Documentation/Ulsan-Paint-and-Detail.md).



**Latest: Ulsan cruiser paint/detail pass (1.3.1-dev).** `Start-Ironclads.ps1 -Ulsan` opens `Builds/Windows-Ulsan-Detail/Ironclads.exe`. All seven cruisers receive wartime national paint interpretations, finer hull/gun surfaces and additional fittings, targeting at least twice the first-pass vertices and render meshes. [Paint sources, geometry and limits](Documentation/Ulsan-Paint-and-Detail.md).



**Latest: Battle of Ulsan (1.3.0-dev).** Run `Start-Ironclads.ps1 -Ulsan` for seven armored cruisers and Dawn of the Battleship movement/measuring tools. Russia and Japan each form a player command in direct TCP play (protocol 5). Includes advance-and-pivot bridge turns, 3/30-minute clocks, individual batteries, twin turret training, wind-driven gun/funnel smoke and a dawn viewing aid. Combat remains umpire-run; models are first-pass reconstructions. [Module instructions and limits](Documentation/Ulsan-Module.md). Earlier development deliveries below remain available.



**Latest: detailed ironclads and geographic terrain (1.2.2-dev).** `Start-Ironclads.ps1 -IronFire` opens `Builds/Windows-HamptonRoads-Detail/Ironclads.exe`. Monitor and Virginia have approximately twice their previous vertices, finer armor/gun surfaces and illustrative shot wear. Hampton Roads terrain now uses the campaign pipeline's Natural Earth coastlines and NOAA ETOPO elevation, with varied ground coloring and clustered mixed foliage. The terrain is a modern geographic approximation with local historical-fort corrections. [Details, sources and build instructions](Documentation/Hampton-Detail-and-Geography.md).



**Latest: supporting Union ships (1.2.1-dev).** `Start-Ironclads.ps1 -IronFire` opens `Builds/Windows-HamptonRoads-Union/Ironclads.exe`. Hampton Roads now includes **grounded USS Minnesota**, with adjustable usable batteries and engine exhaust, plus the wrecks of **USS Congress** and **USS Cumberland**. Open **Union ships / Minnesota & wrecks** for inspection and firing controls. The Monitor player also commands Minnesota's guns in TCP play; both players need protocol 4. Build with `Ironclads.Editor.ProjectBuilder.DeliverUnionShips`. [Details and historical limits](Documentation/Hampton-Union-Ships.md).



**Latest development build: Hampton Roads and Iron & Fire support (1.2.0-dev).** Run `Start-Ironclads.ps1` to open Hampton Roads, or `Start-Ironclads.ps1 -IronFire` to open it with miniatures movement. The executable is `Builds/Windows-HamptonRoads/Ironclads.exe`. **Scenarios / shores & forts** selects either ship pair and either tabletop mode. The published v1.0.0 release remains unchanged.



Hampton Roads adds **USS Monitor** with a manually rotating twin XI-inch turret, **CSS Virginia (Merrimack)** with a fixed ten-gun casemate, ship-specific firing/exhaust effects, approximate coastal terrain, Fort Monroe, the unfinished Rip Raps fort and shore batteries. Landmark camera controls are in the scenario panel. Terrain and forts are historical scenery; depth, grounding, line of sight and shore fire remain manual. [Reconstruction notes and sources](Documentation/Hampton-Roads.md).



**Iron & Fire**, based on the supplied David Manley third-edition rulebook, adds exact courses, measured straight/curved movement, 1 inch = 100 yards, turning-circle radii, separate current/ordered speeds, end-of-turn orders, drift and exact-position gunnery rulers. Combat and movement eligibility remain umpire decisions. TCP synchronizes both modes; both players need this build (protocol 3). [Miniatures instructions](Documentation/Iron-and-Fire.md).



Build with `Ironclads.Editor.ProjectBuilder.DeliverHamptonRoads`. Verify using `.tools/verify-player.ps1 -BuildDirectory Builds/Windows-HamptonRoads -Hampton` and `.tools/verify-network.ps1 -BuildDirectory Builds/Windows-HamptonRoads -Hampton -IronFire`. Private references remain excluded from Git and distributable assets.



**Development build: direct TCP/IP multiplayer.** Run `Builds/Windows-TCP/Ironclads.exe` (or `Start-Ironclads.ps1`) and open **Multiplayer · direct TCP/IP**. The host picks a ship and shares its reachable IPv4 address, TCP port (7777 by default) and session code. The guest receives the other ship. Weather/time/table management belong to the host; ship moves, engine settings and cannon triggers synchronize. See [connection instructions](Documentation/MULTIPLAYER.md). Build this development version with `Ironclads.Editor.ProjectBuilder.DeliverMultiplayer`; the published v1.0.0 release remains unchanged.



**Version 1.0.0** — a Windows virtual sea table for a human umpire. Download the Windows ZIP from [GitHub Releases](https://github.com/murdockpeter/ironclads_digitized/releases), extract the entire archive, then run `Ironclads.exe`. Keep its `_Data` folder and Unity DLLs beside it. No Unity installation or network connection is needed to play.



![Ironclads — Ferrol: Niagara with engine exhaust and umpire controls](Documentation/preview.png)



The public release includes the procedural ships, sea/globe, weather/sun, board tools, firing effects and engine exhaust. User-supplied rulebook/ship-sheet scans and research photographs are excluded. The reference panel handles their absence. This is an independent companion tool; no affiliation with or endorsement by the original board-game publisher is implied.



To build from source, use Unity **6000.2.12f1** and invoke `Ironclads.Editor.ProjectBuilder.DeliverRelease` (batch command in [build instructions](Documentation/BUILD.md)). The player is written to `Builds/Windows-v1.0.0`. Generated prefabs/meshes, development artifacts, private references and editor caches are intentionally excluded from Git; preparation regenerates the assets.



A Unity 6 desktop sea table for an umpire-run **USS Niagara vs CSS Stonewall** encounter. The globe, ocean and ships are rendered in 3D; the umpire controls the board and adjudicates the game.



**Current models: pass 4.** Niagara has a rounded stern, fuller quarters, curved gallery fittings and a matching taffrail. Both ships have approximately twice the vertices and twice the render meshes of the integrated forecastle revision, with finer hull/cannon surfaces and additional boat, armor and deck fittings. Use **Bow detail**, **Gun detail** and **Stern detail** to inspect them. See [pass-4 notes](Documentation/MODEL-PASS-4.md) and `Artifacts/Pass4/model-counts.txt` for measured changes and historical limits.



**Stonewall bow follow-up:** `Builds/Windows-BowRevision/Ironclads.exe` contains the integrated armored forecastle correction. It was built alongside the existing player to preserve the user's open session. The separate circular forward drum and roof have been replaced by a raised hull enclosure with an opening in the raked bow. See [revision notes](Documentation/STONEWALL-FORECASTLE-REVISION.md). Niagara's exact hull outline remains [unverified against a lines plan](Documentation/NIAGARA-HULL-REVIEW.md).



## Run



After building from source, open `Builds/Windows-v1.0.0/Ironclads.exe` or run `Start-Ironclads.ps1` from PowerShell. Previous local development players remain in their own directories. Keep the executable beside its `_Data` folder and Unity DLLs.



For development, add this directory to Unity Hub with **Unity 6000.2.12f1**, open `Assets/Scenes/Ferrol.unity`, and press Play. The scene controller creates the world at startup. There are no paid assets, API keys, accounts, or runtime network dependencies.



## At the table



- **Ships:** select a vessel, inspect it, place it by local hex ID, or hold Shift and click the sea. Ahead/astern move one hex; facing buttons change heading by 60°. No movement allowance or turning capacity is enforced.

- **End turn:** advances the scenario sun/clock by three minutes and increments the turn. It leaves ship positions as placed. Movement and combat phases remain under the umpire's control.

- **Chart:** toggle the 100-yard grid, four-digit local IDs, range line, overhead view, or Stonewall's supplied arc guides. Hex range is distinct from the straight-line distance.

- **Gunnery tools / bearings & arcs:** select Stonewall's sheet arcs or an adjustable custom sector, then measure to the other ship or Alt-click a target hex. Includes bearing, target aspect angle, distance bands and split-hex boundary warnings. Niagara's separate broadside pattern card is not reproduced; see [tool limitations](Documentation/GUNNERY-TOOLS.md).

- **Fire batteries / smoke & sound:** trigger Niagara's five-gun port/starboard Parrott salvos, Stonewall's forward 300-pounder or individual 70-pounders, or an all-guns display. Reports, flashes and powder smoke originate at the modeled muzzles. Adjust cannon volume, ripple timing and smoke density; weather wind transports existing clouds. [Effect details](Documentation/BATTERY-EFFECTS.md).

- **Ships → Engines & funnel smoke:** set each vessel's visual engine effort and boilers independently. Niagara's two funnels and Stonewall's single funnel emit dark coal-smoke trails with wind drift and billowing. Cold boilers stop new smoke; stopped screws with banked boilers retain light wisps. Settings save with the table and do not move ships. [Engine exhaust notes](Documentation/ENGINE-EXHAUST.md).

- **Weather:** adjust wind direction/speed, cloud, rain, wave scale and visual visibility. Set a UTC date/time and geographic location for the sun.

- **Sources:** view optional user-supplied ship sheets/PDFs when present. These scans are excluded from the public release. The 1865 scene keeps the ten-Parrott working outfit.

- **Model pass 2:** use **Bow detail** and **Gun detail** under Ships for closer inspection. Closed hull ends, joined deck seams, open gun ports and shaped cannon barrels replace the first-pass geometry. Earlier source/OBJ/image snapshots are retained in `Artifacts/Pass1`; second-pass review images and checks are in `Artifacts/Pass2`.

- **Save/Load:** stores positions, weather, time, turn and notes in `ferrol-scenario.json` under Unity's persistent data directory. **Log positions** appends a CSV snapshot; **Undo placement** restores a previous board state in the current session.

- Turn off hex placement for optional continuous heading and simple knot-based movement. This is a separate visual convenience; movement points are not converted into knots.



| Control | Action |

| --- | --- |

| Right mouse drag | Orbit camera or rotate globe |

| Wheel | Zoom |

| Middle mouse drag / WASD | Pan sea camera |

| 1 / 2 / F | Inspect Niagara / Stonewall / selected vessel |

| Tab | Globe / sea |

| Shift + left click | Place selected vessel in a local hex |

| H | Hide/show controls and labels |

| F12 | Save screenshot |

| Escape | Exit standalone player |



The globe is a separate scale from the meter-based tactical scene. Click it to relocate the sea board; local ship spacing is preserved. Local terrain and bathymetry are not generated from the satellite image. The globe is rendered with a geographic texture and day/night illumination; there is no seamless flight from orbit into coastal terrain.



## Rules compatibility



The supplied `contextonly/NEW_IRONCLADS_RULES.pdf` establishes approximately 100 yards per hex and three minutes per turn (p. 3), hexside facings (pp. 9–10), and shortest-path hex range (p. 18). The chart uses **91.44 meters between adjacent centers**, six facings and integer hex distance. Models retain their physical dimensions rather than being scaled as cardboard counters. Niagara's bowsprit extends beyond her occupied hex; the highlighted center hex determines her game location.



This is a **new 82 × 74 Ferrol open-sea board (Hampton Roads remains 41 × 37)** with custom local IDs, not a scan of mapboards I–IV. The original mapboard artwork is absent from the supplied folder. Their numbering, coastlines, active shoals, current zones and scenario entry/exit boundaries are not reproduced. The included Ferrol setup is a two-vessel what-if; the book's Scenario 4D also uses Sacramento. See [rules mapping](Documentation/RULES-COMPATIBILITY.md).



## Generated assets and verification



`Assets/Generated` contains reusable mesh assets, materials and ship prefabs. `Shipwright.Create(stonewall, combine: false)` regenerates individually named parts for editing; the default combines meshes by material for rendering. OBJ geometry exports and Unity-rendered previews are in `Artifacts`. OBJ exports contain geometry only; Unity prefabs include materials.



Use the **Ironclads** editor menu to prepare assets, verify the board/navigation, render previews, or build Windows. Batch commands are in [build instructions](Documentation/BUILD.md). Preparation runs behavioral checks for board scale, range, facings, globe coordinates, solar orientation and movement units. Runtime player logs provide separate rendering/startup checks.



## Visual scope



This release includes generated, historically informed ship reconstructions, animated waves and ship roll, directional sun and sky, procedural clouds, rain, funnel smoke, generated ocean ambience, and manual umpire tools. It is not a finished photorealistic ship simulator. Hull lines, rigging, deck furniture and gun mounts need plan-based refinement. Clouds, waves, fog and ship motion are artistic approximations. Cannon salvos are visual/audio effects; combat, damage, sinking, grounding, collisions and rules enforcement are not automated.



Historical dimensions and photographs, NASA imagery attribution, solar method and known disagreements are documented in [historical notes](Documentation/HISTORICAL-NOTES.md). The supplied rules and ship sheets remain user-provided reference material; their inclusion is not a license to distribute them.
