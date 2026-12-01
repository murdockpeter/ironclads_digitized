# Re Umberto replacement prototype

This independent replacement represents **Re Umberto**, in Pantelleria's Italian 1st Division. It uses period profile and deck-plan evidence instead of the common generated battleship outline. Sicilia and Sardegna retain their existing models pending their own dimensional and configuration checks.

The working configuration targets the early fleet appearance appropriate to the 1901 scenario. Exact February 1901 fittings and paint are not verified. This is a source-informed visual reconstruction, not an as-fitted survey.

## Evidence and interpretation

| Source | What it supports | Limits |
| --- | --- | --- |
| [Marina Militare: Re Umberto](https://www.marina.difesa.it/noi-siamo-la-marina/pilastro-operativo/mezzi/mezzi-storici/Pagine/PQRS/re_umberto.aspx) | 127.6 m overall; 122 m between perpendiculars; 23.4 m beam; 9 m nominal draft | Reference dimensions do not establish the loading on the scenario date. |
| [Brassey's Naval Annual 1896, plate 66](https://commons.wikimedia.org/wiki/File:Re_Umberto_class_battleship_diagrams_Brasseys_1896.jpg) | Profile and plan; ram, counter, broad open barbettes, single military mast, forward abreast funnels and one aft funnel; interpreted equipment locations | Class schematic with a note on Sardegna's differing dimensions; not an offset table. Armor hatching is not a paint guide. |
| [Noble, Artillery and Explosives, 1906, plate XXIII and pp.509–510](https://commons.wikimedia.org/wiki/File:Re_Umberto_13.5_inch_gun_barbette_right_elevation.jpg) | Open 13.5-inch twin mounting, sloped annular protection and exposed hydraulic carriage | Later publication; used to interpret machinery, not to establish a 1901 refit. |
| [Official photograph, reproduced from Marina Militare](https://commons.wikimedia.org/wiki/File:Corazzata_Re_Umberto_foto_ufficiale.jpg) | Major silhouette and contrast between hull and upperworks | Broadly dated late nineteenth/early twentieth century; precise pigments and date unknown. |
| [De Martino illustration in Brassey's 1894](https://commons.wikimedia.org/wiki/File:Re_Umberto_-_Brassey%27s_Naval_Annual_1894.png) | Early visual cross-check of the abreast funnels and low, broad fighting positions | Artistic illustration; not dimensional evidence. |

Original reference scans are cached under `contextonly/PantelleriaHullResearch/Italy/ReUmberto/`. They are not included in the player. The source register records provenance and reproduction terms. `Tools/fetch-re-umberto-references.ps1` can refresh the public research scans.

## Model

- Independent 384-station hull with a separate fitted planked deck, ram and rounded counter. Twenty-one normalized outline stations are explicit in `ReUmbertoDefinition.json`.
- Separate deck, waterline and underwater endpoints. The **120.5 m visual waterline is inferred**; the sourced 122 m LBP is not presented as a measured waterline.
- Two large sloped open barbettes with exposed twin 343-mm carriages, recoil cylinders and rim fittings. Main mounts retain operational training.
- One central military mast with fighting tops, signal yards, shrouds, ratlines and boat derricks; forward funnels abreast and a single aft funnel.
- Layered bridge galleries, secondary platforms, supported companionways, open boats with floorboards, ventilators, scuttles, hatches, mooring equipment and anchor chain.
- Existing ship-specific weathering, animated Italian colours, decorative hoists, exhaust and hull-contact wash are retained. Single-mast dressing distributes its 26 flags along the bow and stern spans instead of clustering ten between coincident masts.

All numerical sections, waterline endpoints, exact equipment coordinates and paint hues remain interpreted. Hull and gun positions should be reviewed against original scaled plans when available. The existing eighteen active muzzle slots, game ratings, fleet orders, save format and network protocol are preserved; the full historical light battery is not claimed.

One source discrepancy remains: the institutional narrative describes the main guns as approximately 10 m above water. The working profile interpretation places their axes at 7.70 m (4.65 m deck plus 3.05 m mounting). This follows the schematic's relative deck/mount silhouette; it is not a verified historical height. Resolve the discrepancy with a scaled as-fitted elevation before treating gun heights as measured. The institutional inventory also lists sixteen 120-mm guns in addition to the eight 152-mm guns; the visual battery retains the existing game's representative slots rather than presenting a complete historical weapons inventory.

## Run and compare

```powershell
.\Start-Ironclads.ps1 -Pantelleria
```

Select **Italy → Italian 1st → Re Umberto**, then **Inspect selected ship**. The Fleet controls provide **Compare with previous model / Use Re Umberto prototype**. This local appearance choice preserves the table's positions, clock and orders.

Build target: `Builds/Windows-Pantelleria-ReUmberto/Ironclads.exe`, version `1.10.24-dev`. Editor delivery method: `Ironclads.Editor.ProjectBuilder.DeliverPantelleriaReUmberto`.

## Validation and captures

The editor review measures replacement and generated geometry on the same basis: mesh-component vertices including national colours, excluding decorative hoists. It checks dimension bounds, hull ends, muzzle clearance, active batteries, mount support, single mast, funnel arrangement, saved assets and independent waterline data.

Full standalone verification exercises movement, orders, firing, model comparison, saves and switching through the other modules. Reports are in `Artifacts/Pantelleria/ReUmberto/`. Four native 3840 × 2160 orthographic model studies are written under its `References` directory by `Ironclads.Editor.ReUmbertoAssetBuilder.CaptureReference4K`.

Current measured budget: **158,752 vertices and 834 mesh components**, against **147,528 and 956** for the generated alternative: 7.6% more vertices and 12.8% fewer mesh components. This counts mesh instances rather than distinct shared mesh assets. Geometry is spent on the documented arrangement and fittings rather than arbitrary subdivision.

Delivery verification passed: **1,508 editor checks** (1,319 fleet, 53 Canopus, 71 Bouvet and 65 Re Umberto) and the complete standalone fleet regression, including the new replacement comparison and salvo checks. Native 4K references were rendered and visually reviewed. `git diff --check` passed.
