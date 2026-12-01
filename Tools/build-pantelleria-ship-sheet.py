"""Create the Canopus prototype using a read-only copy of the owned DoB form.

Ship/weapon data: supplied In Mahan's Wake annexes, cross-checked against the
owned books. Monroe's Legacy F-2 supplies explicit yard units for torpedoes.
Rule-derived fields are distinguished in the provenance manifest. No Unity
assets or source PDFs are modified. This prototype deliberately does not batch
the fleet until its layout and treatment of missing dates have been reviewed.
"""
from pathlib import Path
from fractions import Fraction
import hashlib
import json
import re
import pymupdf as pdf

ROOT = Path(__file__).resolve().parents[1]
CONTEXT = ROOT / "contextonly"
OUT = CONTEXT / "pantelleria_ship_sheets"
REVIEW = ROOT / "Artifacts/Pantelleria/ShipSheets"
TEMPLATE = CONTEXT / "DOB_DORS_Form_1_V1.4.pdf"
MAHAN = CONTEXT / "In_Mahan's_Wake.pdf"
MONROE = CONTEXT / "Monroes_Legacy_30_Jul_19.pdf"
RULES = CONTEXT / "Dawn_of_the_Battleship_1.1_Rules_17_Feb_23.pdf"


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def compact(value):
    return re.sub(r"\s+", " ", value).strip()


def number(value):
    return f"{value:g}"


def pen_text(value):
    """Exact compact quarter fractions fit the form's narrow diagonal cells."""
    whole = int(value)
    fraction = Fraction(str(value)) - whole
    glyph = {Fraction(0): "", Fraction(1, 4): "¼", Fraction(1, 2): "½", Fraction(3, 4): "¾"}[fraction]
    return (str(whole) if whole or not glyph else "") + glyph


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    REVIEW.mkdir(parents=True, exist_ok=True)
    inputs = {p.name: sha(p) for p in (TEMPLATE, MAHAN, MONROE, RULES)}
    catalogue = json.loads((ROOT / "Assets/Resources/PantelleriaCombat/OrderOfBattle.json").read_text(encoding="utf-8"))
    ship = next(s for s in catalogue["ships"] if s["name"] == "Canopus")
    weapons = {w["id"]: w for w in catalogue["weapons"]}
    mahan = pdf.open(MAHAN)
    monroe = pdf.open(MONROE)
    rules = pdf.open(RULES)
    block = re.search(r"Canopus\s+BB\s+Displacement:.*?(?=Renown\s+BB\s+Displacement:)", mahan[98].get_text(), re.S).group()
    # Refuse silent changes in the application catalogue: the owned annex is authority.
    assert ship["source"].endswith("PDF 99")
    for literal in ("Crew: 683", "Armor Rtng: 16F/4", "In Service: 1899", "Searchlights: F/P/S/A 60cm (1896)"):
        assert literal in compact(block), literal
    assert ship["crew"] == "683" and ship["armor"] == "16F/4" and ship["commissioned"] == "1899"
    assert ship["damageThresholds"] == [0, 101, 202, 303, 364, 404]
    assert ship["speedSteps"] == [18, 14, 9, 5, 0]
    assert ship["lightBatteryRating"] == 3.6 and ship["torpedoStock"] == 18
    assert all(compact(g["sourceRow"]) in compact(block) for g in ship["groups"] if g["kind"] != "light")
    assert re.search(r"RGF 18in MkV\*\s+Gyro\s+500\s+33\s+457\s+95\s+57\s+1897", monroe[97].get_text())
    assert "1500" in monroe[97].get_text() and "27" in monroe[97].get_text()
    assert "A “Fast” ship has a maximum speed ≥18 knots." in rules[20].get_text()

    fields = {
        "Ship_Name": "HMS CANOPUS", "In_Service": "1899", "Ship_Class": "Canopus",
        "Ship_Type": "BB", "Size_Class": "B", "Size_Description": "Medium",
        "Propulsion_Type": "Coal Recip", "Crew": "683", "Armor": "16F/4", "Ship_Speed": "18",
        "Gunnery_Standard": "0", "Searchlight1_tech": "1896", "Searchlight1_Arcs": "F/P/S/A",
        "Seachlight1_diameter": "60", "Searchlight2_tech": "-", "Searchlight2_diameter": "-",
        "Light_Battery_Guns": "6 x 3pdr", "Light_Battery_Rating": "3.6 total / 1.8 per side",
        "Damage_0": "0", "Damage25": "101", "Damage50": "202", "Damage75": "303",
        "Damage90": "364", "Damage100": "404", "ship_spd0": "18", "ship_spd25": "14",
        "ship_spd50": "9", "ship_spd75": "5", "Advance_Standard": "300", "Advance_Hard": "200",
        "Speed_Loss_Standard": "3", "Speed_Loss_Hard": "4", "Accel_Less75": "4",
        "Accel_Greater_75": "2", "Decel": "6", "chFire": "D6+2%", "chFlood": "D6+2%",
        "chUWD": "2D6+4%", "chkTumblehome": "Off", "chkCalcSpeed": "Off",
        # These paired entries explicitly avoid substituting commissioning for laydown date.
        "SeverityLevel0": "1-7/1-8", "SeverityLevel1": "8-12/9-13",
        "SeverityLevel2": "13-14/14-15", "SeverityLevel3": "15+/16+",
        "Mine1_Type": "Not listed",
        "Remarks1": (
            "PANTELLERIA | 14 FEB 1901 | British 8th\n"
            "Displacement: 13,150 t normal.\n"
            "Ship: In Mahan's Wake A-25 (PDF 99).\n"
            "Guns: C-7/C-8 (PDF 129/130).\n"
            "12in CP row continues the SAME four guns;\n"
            "do not add another mounting or salvo.\n"
            "6in casemate armor 11F; 12pdr armor 4.\n"
            "Pen cells: normal / face-hardened. Exact\n"
            "fractions retained; AP/SAP x3/4, CP/HE x1/2."
        ),
        "Remarks2": (
            "Torpedoes: Monroe's Legacy F-2 (PDF 98).\n"
            "Each row: FAST / SLOW speed settings.\n"
            "Four submerged tubes: P/S and PQ/SQ.\n"
            "Two shared rooms, 9 torpedoes each; 18 total.\n"
            "Per-tube distribution is not specified.\n"
            "Dist/turn = nominal 3-minute movement;\n"
            "stop at the 500 / 1500-yard maximum run.\n"
            "Gyro; 95-kg warhead; 57 DP. No mines listed."
        ),
        "Remarks3": (
            "RULE-DERIVED: DoB v1.1\n"
            "3-2 maneuvers; 4-5 searchlights;\n"
            "6-2/3 armor and criticals.\n"
            "SEVERITY percentages are paired:\n"
            "pre-1895 / 1895-1907 laydown.\n"
            "Keel year absent from annexes;\n"
            "confirm band before play. In-service\n"
            "1899 is NOT the laydown date.\n"
            "Rounds carried per shell: not given."
        ),
    }
    # Typographical legacy names in the supplied form are intentionally preserved.
    for suffix, value in (("10perc", 5000), ("25perc", 4500), ("50perc", 4000), ("90perc", 3000)):
        fields["Searchlight1_" + suffix] = str(value)
    fields["Searchligh1_75perc"] = "3500"  # Header is 75%; final '90perc' field is under 100%.
    for key in ("Advance_Standard", "Advance_Hard", "Speed_Loss_Standard", "Speed_Loss_Hard", "Accel_Less75", "Accel_Greater_75", "Decel"):
        fields["cbo" + key] = fields[key]

    gun_groups = [g for g in ship["groups"] if g["kind"] == "gun"]
    rows = [(gun_groups[0], [0, 1], False), (gun_groups[0], [2], True),
            (gun_groups[1], [0, 1], False), (gun_groups[2], [0, 1], False)]
    provenance_rows = []
    for row, (group, shells, continuation) in enumerate(rows, 1):
        weapon = weapons[group["weaponId"]]
        source_text = compact(mahan[weapon["pdfPage"] - 1].get_text())
        assert compact(weapon["name"]) in source_text
        key = f"Gun{row}_"
        fields[key + "mounts"] = ("SAME GUNS\nas row 1" if continuation else
            (f'{group["arcNotation"]}\n({group["barrels"]}){group["mounts"]}'))
        fields[key + "Design"] = {1: "12in/35 BL\nMkVIII", 2: "12in/35 BL\nMkVIII", 3: "6in/40 QF\nMkII", 4: "12pdr/12cwt\nQF MkI"}[row]
        fields[key + "Remarks"] = ("SF\nCP cont." if continuation else weapon["gunType"])
        fields[f"Alt_GS_{row-1}"] = "0"
        for band, (low, high) in enumerate(((0, 1000), (1001, 2500), (2501, 4500), (4501, 7000))):
            fields[f"GS_low_range_{row-1}_{band}"] = str(low)
            fields[f"GS_high_range_{row-1}_{band}"] = str(high)
        for slot, shell_index in enumerate(shells, 1):
            shell = weapon["shells"][shell_index]
            values = " ".join(str(int(v)) if int(v) == v else str(v) for pair in zip(shell["penetration"], shell["damage"]) for v in pair)
            assert shell["name"] + " " + values in source_text, (weapon["name"], shell)
            fields[key + f"Shell{slot}"] = shell["name"]
            factor = .75 if shell["name"] in ("AP", "SAP") else 1 if shell["name"] in ("APC", "SAPC") else .5
            for band in range(1, 5):
                prefix = key + f"Shell{slot}_"
                fields[prefix + f"Pen{band}"] = number(shell["penetration"][band-1])
                fields[prefix + f"Pen{band}_F"] = pen_text(shell["penetration"][band-1] * factor)
                fields[prefix + f"Damage{band}"] = number(shell["damage"][band-1])
            provenance_rows.append({"formRow": row, "group": group["name"], "shell": shell, "faceHardenedFactor": factor, "continuation": continuation})
    for row, arc in enumerate(("P/S", "PQ/SQ"), 1):
        prefix = f"Torp{row}_"
        for name, value in {"Mounts": arc + "(1)2", "Tube": "subm.", "Type": "RGF 18in MkV*", "torps_per_mount": "9/room",
                            "Range": "500/1500", "speed": "33/27", "dist_per_turn": "3300/2700", "Damage": "57"}.items():
            fields[prefix + name] = value

    doc = pdf.open(TEMPLATE)
    page = doc[0]
    fonts = {}
    for widget in list(page.widgets()):
        name = widget.field_name
        value = fields.get(name, "")
        if name in ("txtCalcSpeeds", "Text3"):
            value = widget.field_value  # Preserve the template's visible captions.
        if widget.field_type == pdf.PDF_WIDGET_TYPE_CHECKBOX:
            value = "Off"
        elif widget.field_type == pdf.PDF_WIDGET_TYPE_COMBOBOX and not value:
            choices = [c[0] if isinstance(c, (list, tuple)) else c for c in widget.choice_values or []]
            value = "-" if "-" in choices else ""
        widget.field_value = value
        widget.text_color = (0, 0, 0)
        if value and widget.field_type != pdf.PDF_WIDGET_TYPE_CHECKBOX and name not in ("txtCalcSpeeds", "Text3"):
            if name.startswith("Remarks"):
                size = 7 if name != "Remarks3" else 6.8
            elif name.startswith("Gun") and ("Pen" in name or "Damage" in name):
                size = 6 if name.endswith("_F") else 7.5
            elif name.startswith("Gun") and name.endswith(("mounts", "Design", "Remarks")):
                size = 7
            elif name.startswith("Torp"):
                size = 6 if name.endswith(("Mounts", "torps_per_mount", "Range", "dist_per_turn")) else 7
            elif name.startswith("SeverityLevel"):
                size = 6.4
            elif name in ("chFire", "chFlood", "chUWD"):
                size = 7
            elif name == "Light_Battery_Rating":
                size = 8
            else:
                size = 9
            if "\n" not in value:
                width = pdf.get_text_length(value, fontname="helv", fontsize=1)
                if width:
                    size = min(size, (widget.rect.width - 2) / width)
            widget.text_fontsize = size
            fonts[name] = size
            if "\n" in value:
                widget.field_flags |= pdf.PDF_TX_FIELD_IS_MULTILINE
            # Field dimensions and printed artwork remain exactly as supplied.
        widget.update()
    actual = {w.field_name: w.field_value for w in page.widgets()}
    assert all(actual.get(k) == v for k, v in fields.items()), [(k, actual.get(k), v) for k, v in fields.items() if actual.get(k) != v]
    # Vector appearances, not a screenshot. Flatten only the deliverable so browser
    # PDF viewers cannot recalculate defaults, change flags or lose filled values.
    doc.bake(annots=False, widgets=True)
    catalog = doc.pdf_catalog()
    for key in ("AcroForm", "Names", "OpenAction", "AA"):
        doc.xref_set_key(catalog, key, "null")
    doc.set_metadata({"title": "HMS Canopus — Pantelleria 1901 prototype ship sheet", "author": "Pantelleria umpire preparation", "subject": "Completed DoB/DORS Form 1 v1.4; owned annex sources; conditional laydown-age severity", "keywords": "Canopus, Pantelleria, 1901, DoB, prototype"})
    target = OUT / "HMS_Canopus_1901_prototype.pdf"
    doc.save(target, garbage=4, deflate=True)
    doc.close()
    assert inputs[TEMPLATE.name] == sha(TEMPLATE), "Original template was changed"
    finished = pdf.open(target)
    assert len(finished) == 1 and not list(finished[0].widgets() or [])
    assert tuple(finished[0].rect) == (0, 0, 612, 792)
    text = finished[0].get_text()
    for required in ("HMS CANOPUS", "1899", "683", "16F/4", "404", "SAME GUNS", "57", "2D6+4%"):
        assert required in compact(text), required
    finished[0].get_pixmap(matrix=pdf.Matrix(2, 2)).save(REVIEW / "HMS_Canopus_1901_prototype.png")
    (REVIEW / "filled-text.txt").write_text(text, encoding="utf-8")
    manifest = {"output": str(target.relative_to(ROOT)), "outputSha256": sha(target), "inputsSha256": inputs,
                "originalTemplateUnchanged": True, "pages": 1, "pageSizePoints": [612, 792],
                "fields": fields, "fontSizes": fonts, "gunRows": provenance_rows,
                "sources": {"ship": "In Mahan's Wake A-25 / printed 98 / PDF 99", "guns": "C-7/C-8 / printed 128-129 / PDF 129-130", "torpedoes": "Monroe's Legacy F-2 / PDF 98; Mahan F-2 PDF 138 cross-check", "maneuvers": "DoB v1.1 3-2 / PDF 21", "searchlights": "DoB 4-5 / PDF 30", "armor": "DoB 6-2 / PDF 43", "fireSeverity": "DoB 6-3 / PDF 44"},
                "unresolved": ["Annex omits Canopus laydown year; conditional severity bands are shown, not inferred from 1899 commissioning.", "Per-shell ammunition stocks and per-tube allocation within each shared nine-torpedo room are not supplied."],
                "delivery": "One-page flattened vector PDF; original form remains fillable and untouched."}
    (REVIEW / "prototype-provenance.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    print(target)
    print("PASS: original template unchanged; 261 template widgets processed; 7 sourced shell entries; exact page dimensions; static vector output and provenance saved.")


if __name__ == "__main__":
    main()
