# Bouvet replacement model prototype

Bouvet has an independent saved replacement model for Pantelleria ship slot 24. Her hull, quarterdeck, superstructure, masts and gunhouses are authored specifically for this prototype. Charles Martel and the other French ships retain their generated models; Canopus retains its own replacement. Use **France > French 3rd > Bouvet > Inspect selected ship**. The comparison control switches Bouvet alone between the prototype and previous model.

The model has **161,965 vertices and 946 mesh components**, including the national ensign and commissioning pennant, excluding decorative hoists. The Jane's-guided revision retains a fleet-comparable geometry budget. The previous Bouvet model has 152,500 vertices and 1,170 components; most generated fleet models are near 140,000-155,000 vertices and roughly 900-1,100 components. Counts measure instantiated mesh components, not draw calls or independently researched designs.

## Research and interpretation

**Early configuration interpretation; offsets and fine fittings remain interpreted.** The target is the early arrangement appropriate to the scenario's February 1901 setting. Period photographs, the contemporary 1898 account and the body-plan reproduction guide separate features; their stern descriptions are not fully reconciled. Exact February 1901 fittings and paint are not independently established.

| Source ID | Reference | Coverage |
| --- | --- | --- |
| GARBETT-1897-F112 | H. Garbett, *Naval Gunnery*, 1897, chapter XV, printed pp. 322-323, figure 112; [ETH/e-rara chapter](https://www.e-rara.ch/download/pdf/21977870.pdf) | Period profile and deck diagram. It discusses a group of French designs, including projected/common features, and is not an as-fitted survey of Bouvet. |
| BRASSEY-BOUVET-1899 | [W. F. Mitchell illustration, Brassey's Naval Annual 1899](https://commons.wikimedia.org/wiki/File:Bouvet_-_Brassey%27s_Naval_Annual_1899.jpg), following p. 210 | Early silhouette, bridge, unequal masts, widely spaced funnels and low quarterdeck. An illustration rather than measured geometry. |
| SA-BOUVET-1899 | [Photograph published in Scientific American, 28 January 1899](https://commons.wikimedia.org/wiki/File:Bouvet_1899-01-28_Scientific_American.jpg), Symonds & Co attribution | Early photographic check of the mast/bridge arrangement, gun positions and tumblehome. |
| ISSW-BOUVET-2014 | [Billard et al., Forensic Study of Bouvet Capsizing](https://www.shipstab.org/files/Proceedings/ISSW/ISSW_2014_Kuala_Lumpur_Malaysia/Papers/ISSW_2014_s3-p05.pdf), printed pp. 110-113, figure 1, table 1 and figure 6 | Reproduced body plan, dimensions and arrangement context. The reproduction does not supply verified numerical offsets, and the study concerns the later loss condition. |

Additional cross-checks:

- **IWM-Q22256:** [Imperial War Museums, Symonds and Co Collection Q 22256](https://www.iwm.org.uk/collections/item/object/205093986), catalogued as Bouvet underway circa 1900; [accessible reproduction and catalogue fields](https://commons.wikimedia.org/wiki/File:Symonds_and_Co_Collection_Q22256.jpg). Early bridge/mast and sheer comparison; exact date and dimensions remain unverified.
- **USNI-BOUVET-1898-APR:** [Proceedings, April 1898, Professional Notes, Bouvet](https://www.usni.org/magazines/proceedings/1898/april/professional-notes). Contemporary descriptions of armament supports and military/searchlight platforms. Its qualitative built-up-stern description supplies no measured deck heights and does not establish equal bow and after gun levels. Jane's explicit gun-height notes constrain this revision.
- **ROL-BOUVET-1912:** [Agence Rol, Bouvet in Toulon](https://commons.wikimedia.org/wiki/File:Bouvet_in_Toulon-Agence_Rol-2.jpeg), catalogue date 1912, Gallica provenance. User-supplied later comparison, excluded from the early mast configuration target.

Working dimensions follow the study's 122.6 m overall length, 21.4 m beam and 8.0 m nominal mean draft. Secondary summaries also report 122.4 m overall; the discrepancy is retained as a research issue. The working waterline span is now 397 ft / 121.0056 m, following the supplied Jane's page. Its endpoints (-60.5 to +60.5056 m), 21 outline stations, deck heights and mast heights remain authored interpretations. They do not establish a loading condition or a measured offset table. Length between perpendiculars is left unknown.

### Jane's page 95 reference check

The user supplied a photograph of the Bouvet entry on printed page 95, identifying the volume as Jane's 1904. The page is cached under `JANES-BOUVET-1904-P95`; the edition attribution has not been independently verified. It contains a profile, plan, broadside photograph and useful close-ups of the starboard amidship guns and forward bridge. The profile has the bow at left; the broadside photograph has it at right. The diagram's armor hatching and gun classification symbols must not be interpreted as paint colors.

The clearest numerical checks are:

| Quantity | Jane's page | Current prototype | Follow-up |
| --- | --- | --- | --- |
| Waterline length | 397 ft = 121.01 m | 121.0056 m | Span matched; endpoints and loading remain inferred. |
| Bow heavy-gun height above water | About 28 ft = 8.53 m | Nominal axis 8.5344 m | Matched as a visual target, not a claim of four-decimal source accuracy. |
| After heavy-gun height above water | Other big guns about 21 ft = 6.40 m | Nominal axis 6.4008 m | Quarterdeck and axial foundation lowered together. |
| Wing heavy-gun height above water | Other big guns about 21 ft = 6.40 m | Nominal axes 6.4008 m | Lower pillars, shallow pedestal caps and inset upper sides. |

Current axes are calculated from the authored turret roots and barrel offsets, with the ship level at the nominal waterline; live heave, trim and elevation are excluded. Jane's numbers are stated approximately. They provide a stronger constraint than estimating gun levels from a perspective photograph, but do not establish a measured hull section or the exact February 1901 loading.

The quarterdeck and mount arrangement now follow these height constraints. The after weather deck is about 4.45 m at the stern and 4.85 m under the after heavy mount, with a rise toward the central deck. Bow, after and wing mount centers are at +36, -34 and +8 m longitudinally; wing centers are 8.1 m outboard. These horizontal placements are interpretations of the page's schematic plan. The smaller amidship gunhouses flank the wing mount fore and aft, with separate pairs toward the ends. No surveyed offset accuracy is claimed.

The upper sides/deck are inset around the wing nest so the lowered gunhouses can sit on armored pillars and shallow caps rather than the previous high hull aprons. The boat galleries remain open. The forward bridge has an additional chartroom/gallery tier, supported companionways and screens around the low military top, following the page's close-ups. Exact gallery dimensions and secondary-gun heights remain interpreted.

The printed heights supersede the previous prototype's 6.5 m after-deck assumption. The 1898 prose statement and imagery remain research context; an original as-fitted plan and a known loading condition are still needed for full verification.

The structural pass retains the early heavy foremast and lighter aftermast. Wider, shorter unequal funnels, compact stacked bridge galleries, shallow cylindrical secondary gunhouses and foundations blended into the hull replace the exaggerated tall pipes and deep cone shapes. Rounded deck ends and fuller forward waterline shoulders soften the bow. Upper sections change curvature toward the ends; deck rounding, rail placement and scuttles share the same section geometry. Waterline widths still match the CPU and shader contact profile exactly. Boats sit on visible crutches clear of the wider funnels, and curved davits carry their falls. The outboard decorative battery has separate platforms clear of the boat stowage. Pale upperworks over a charcoal hull are a tonal interpretation, not a verified paint specification.

The user's high-resolution early view reinforces the tiered bridge, unequal mast construction, funnel-cap stays and compact gunhouses. Their separate Agence Rol photograph is catalogued as 1912. It is retained as a later comparison, not the configuration target; the user selected the early arrangement for 1901. No precise refit date is inferred from comparing those images.

The rounded counter is retained, but its deck and after turret sit lower to respect the Jane's gun-height relationship. The nominal draft remains the study's 8 m working mean; Jane's maximum-draft figure is a different condition and is not substituted for that mean without further loading research.

The central boat deck has separate uptake houses, a low shelter, columns, knee braces and open galleries instead of a continuous tall wall. Bevelled bridge galleries, companionways, communication pipes and ventilation louvres break up the upperworks. The end and small amidship mounts retain hull-fitting aprons; heavy wing mounts now use the lower armored-pillar arrangement described above. The gunhouses, eighteen active slots and muzzle bindings are retained.

Research PDFs/images stay under `contextonly/PantelleriaHullResearch/France/Bouvet/`; no source scans are embedded in the player. The period reproductions' catalogues identify public-domain originals. The 2014 paper remains research material with its own copyright; its drawings are not redistributed as textures.

## Gunhouse paint interpretation

The paint pass separates the ten side gunhouses (two 274 mm wing mounts and eight 138 mm mounts) from the two axial 305 mm gunhouses. Side armor is charcoal, close to the hull tone; axial armor retains a warmer light finish. The [Marius Bar photograph published in July 1901](https://commons.wikimedia.org/wiki/File:French_battleship_Bouvet_at_anchor.jpg), in *The Navy and Army Illustrated*, supports a light forward gunhouse contrasted with much darker visible side mounts. Its publication date is later than the scenario's February start, and it does not verify the exact February finish. The after axial gunhouse remains light as an explicitly unverified continuation of the earlier prototype.

Exact pigments and hues cannot be established from these monochrome photographs. The charcoal and warm light colors are visual interpretations. Painted armor has lower metallic response and smoothness than the existing steel barrels, with restrained upward-facing roof darkening and reduced highlights. Roof treatment uses optional surface-material properties whose zero defaults preserve other fleet materials. Hull form, fittings, mount positions, active muzzles, operations and geometry counts are unchanged.

## Integration

The saved entry is `Assets/Resources/PantelleriaReplacements/Bouvet.prefab`, with `BouvetGeometry.asset`, `BouvetMaterials.asset` and `BouvetDefinition.json`. Runtime creates an instance of the prefab rather than running the authoring generator. A later hand-authored replacement can retain the same attachment contract.

The shared `PantelleriaReplacement` binding restores turret assemblies and funnel markers from saved transforms, handles motion dimensions and exposes the interpreted waterline. Bouvet and Canopus use separate shader waterline arrays so a close encounter does not overwrite either hull's contact profile. Their local model preferences are independent.

Four active heavy mounts (two axial 305 mm and two fixed wing 274 mm), eight secondary mounts and six representative light mounts preserve the existing eighteen operational muzzle slots. Eight additional 100 mm visual fittings are decorative. End turrets retain their existing training controls; the fixed side mounts preserve the current rules' behavior. This does not add a complete researched light battery or change firing rules, ship ratings, save packets, orders or scenario state.

National colours, flowing pennants and decorative rigging attach to the replacement's own mast anchors. Existing individual weathering, rain response, smoke, motion, waterline wash and spray remain enabled. All fixed structural fittings and the sheer rails are included in the geometry budget.

## Build and review

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.2.12f1\Editor\Unity.exe' -batchmode -nographics -quit -projectPath (Get-Location).Path -executeMethod Ironclads.Editor.ProjectBuilder.DeliverPantelleriaBouvetJanes -logFile Artifacts/Pantelleria/build-bouvet-janes-final.log
.\Tools\Verify-Pantelleria.ps1 -BuildDirectory Builds/Windows-Pantelleria-BouvetJanes -OutputDirectory Artifacts/Pantelleria/Bouvet/Runtime-Janes -ScreenWidth 3840 -ScreenHeight 2160
.\Start-Ironclads.ps1 -Pantelleria
```

The Jane's delivery method explicitly regenerates Bouvet before reviewing and building it. The original DeliverPantelleriaBouvet method preserves an existing prefab and generates it only if missing. The explicit **Ironclads > Rebuild Bouvet replacement asset** menu regenerates its three named asset outputs. Use that only when regeneration is intended, particularly after hand-editing or importing a model. `BouvetAssetBuilder.RebuildAndDeliver` performs the explicit regeneration followed by delivery.

Editor checks cover fleet-comparable geometry, hull bounds/draft, closed outward-facing bow and stern, actual tumblehome, eighteen valid muzzles, deck contact, twelve assembly bindings, two trainable end turrets, two exhausts, French flag anchors and independent waterline data. Runtime comparison captures cover broadside, quarter, bow, stern, plan and wing-gunhouse views, plus firing and unchanged operational state during swaps.

## Remaining research

- Obtain legible original hull sections and offsets and reconcile perpendicular, waterline and overall lengths.
- Verify the exact February 1901 configuration, gunhouse positions, mast heights, boats and paint against dated records.
- Replace inferred fittings and section curves where stronger evidence becomes available.
- Expand the light battery visually only after reconciling it with the game's representative muzzle slots.


Validation for 1.10.23-dev: 1,319 fleet editor checks, 53 Canopus checks and 71 Bouvet checks passed (1,443 total). The full standalone run passed model swaps, firing, all 42 ships and 14 divisions moving, orders, save/load, all fleet funnels, sunk controls and module switching with no logged runtime errors. Broadside, quarter, bow, stern, plan and gunhouse captures were reviewed, along with native 4K reference renders. Runtime output: `Artifacts/Pantelleria/Bouvet/Runtime-Janes/`. Measured reference comparisons are written by the editor review to `Artifacts/Pantelleria/Bouvet/janes-measurements.csv`. The x/z columns in that file are muzzle coordinates; the model_m column is the nominal gun-axis height (or waterline span in its first row).

Windows capped the previous 4K player request to 1920 x 1080. Runtime screenshots use the supported window size. A separate native 3840 x 2160 orthographic model study can be generated without depending on desktop resolution:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.2.12f1\Editor\Unity.exe' -batchmode -quit -projectPath (Get-Location).Path -executeMethod Ironclads.Editor.BouvetAssetBuilder.CaptureReference4K -logFile Artifacts/Pantelleria/bouvet-janes-reference-4k.log
```

Studies are written to `Artifacts/Pantelleria/Bouvet/References/bouvet-early-broadside-4k.png`, `bouvet-early-bow-hull-4k.png`, `bouvet-early-stern-hull-4k.png` and `bouvet-early-plan-4k.png`. The end-on studies concentrate on the hull and lower fittings and intentionally crop the mastheads. Their flat waterline mask hides the submerged hull for silhouette comparison; each is an interpreted model render, not an original shipyard drawing.

The prior silhouette study is preserved as `bouvet-silhouette-v20-broadside-4k.png` in the same References directory.

The structural pass broadside is retained as `bouvet-structure-v21-broadside-4k.png` for paint comparison.

The preceding paint-pass broadside is preserved as `bouvet-paint-v22-broadside-4k.png` for comparison.
