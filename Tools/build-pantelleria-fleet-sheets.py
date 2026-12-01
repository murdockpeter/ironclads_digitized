"""Fill the owned DoB form for the remaining Pantelleria ships; keep Canopus intact.

Uses the source-linked fleet catalogue as an index, verifies source cells in the
owned PDFs, and adds explicit corrections/aliases only to these PDF deliverables.
Does not modify the template, approved prototype, books or application catalogue.
"""
from pathlib import Path
from fractions import Fraction
from collections import OrderedDict
from io import BytesIO
from xml.sax.saxutils import escape
import csv
import hashlib
import json
import math
import re
import unicodedata
import pymupdf as pdf
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.enums import TA_LEFT
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, KeepTogether
from reportlab.lib.pagesizes import letter

ROOT = Path(__file__).resolve().parents[1]
CONTEXT = ROOT / 'contextonly'
OUT = CONTEXT / 'pantelleria_ship_sheets'
REVIEW = ROOT / 'Artifacts/Pantelleria/ShipSheets/Fleet'
TEMPLATE = CONTEXT / 'DOB_DORS_Form_1_V1.4.pdf'
PROTOTYPE = OUT / 'HMS_Canopus_1901_prototype.pdf'
MAHAN = CONTEXT / "In_Mahan's_Wake.pdf"
MONROE = CONTEXT / 'Monroes_Legacy_30_Jul_19.pdf'
RULES = CONTEXT / 'Dawn_of_the_Battleship_1.1_Rules_17_Feb_23.pdf'
CATALOGUE = ROOT / 'Assets/Resources/PantelleriaCombat/OrderOfBattle.json'
NATIONS = ['Great Britain', 'Italy', 'France', 'Russia']


def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def norm(text): return re.sub(r'\s+', ' ', text).strip()
def ascii_text(text):
    return unicodedata.normalize('NFKD', str(text)).encode('ascii', 'ignore').decode()
def num(value): return '?' if value is None else f'{value:g}'
def quarter(value):
    if value is None: return '?'
    whole = int(value)
    rem = Fraction(str(value)) - whole
    glyph = {Fraction(0): '', Fraction(1,4): '¼', Fraction(1,2): '½', Fraction(3,4): '¾'}[rem]
    return (str(whole) if whole or not glyph else '') + glyph
def width(text, size): return pdf.get_text_length(text, fontname='helv', fontsize=size)


def wrap(text, max_width, size):
    """Explicit wrapping also breaks arc strings at separators, rather than clipping."""
    lines = []
    for original in str(text).split('\n'):
        line = ''
        for token in re.findall(r'[^\s/]+/?|/', original):
            candidate = line + ('' if line.endswith('/') or not line else ' ') + token
            if width(candidate, size) <= max_width:
                line = candidate
            else:
                if line: lines.append(line)
                line = token
                while width(line, size) > max_width:
                    stop = max(1, int(len(line) * max_width / width(line, size)))
                    while width(line[:stop], size) > max_width: stop -= 1
                    lines.append(line[:stop]); line = line[stop:]
        lines.append(line)
    return '\n'.join(lines)


def load_records(doc):
    cleaned = []
    for page in doc:
        t = re.sub(r'(?m)^In Mahan’s Wake\n\d+\n|^A-\d+\n|^  \(Order #[^\n]+\n', '', page.get_text())
        cleaned.append(t)
    text = '\n'.join(cleaned)
    heads = list(re.finditer(r'(?m)^([^\n]+)\n(?:BB|BM|CR|PG|DD|TB|PC)\nDisplacement:', text))
    return {m[1].strip(): text[m.start():heads[i+1].start() if i+1<len(heads) else len(text)] for i,m in enumerate(heads)}


def shell(name, variant, pen, damage, source):
    return dict(name=name, variant=variant, penetration=pen, damage=damage, source=source)


def supplementary_weapons(monroe):
    # These are explicit nominal-caliber/design-family aliases, not caliber-only substitutions.
    french = dict(name='274mm/40 Mle 1893-96', gunType='SF', source="Monroe's Legacy C-3 / PDF 87",
        shells=[shell('AP','M1877',[44,39,33,28],[17,16,15,14],"Monroe PDF 87"),
                shell('Com','M1887',[15,13,11,9],[18,17,17,16],"Monroe PDF 87"),
                shell('APC','M1900',[47,41,35,29],[18,17,16,15],"Monroe PDF 87"),
                shell('CPC','M1900',[26,23,20,16],[23,22,22,21],"Monroe PDF 87")])
    russian = dict(name='6in/35 M1877', gunType='Reg', source="Monroe's Legacy C-9 / PDF 93",
        shells=[shell('AP','M1884',[17,14,9,8],[13,12,9,9],"Monroe PDF 93"),
                shell('Com','M1884',[6,5,3,3],[13,13,10,10],"Monroe PDF 93"),
                shell('AP','M1887',[14,12,8,7],[13,13,10,10],"Monroe PDF 93"),
                shell('CP','M1887',[6,5,3,3],[14,13,11,11],"Monroe PDF 93"),
                shell('Com','M1887',[5,4,3,2],[15,15,12,12],"Monroe PDF 93"),
                shell('APC','M1892',[18,15,10,8],[15,15,12,12],"Monroe PDF 93"),
                shell('CP','M1892',[7,6,4,3],[17,17,14,14],"Monroe PDF 93")])
    for weapon, page in ((french,87),(russian,93)):
        text = norm(monroe[page-1].get_text())
        assert weapon['name'] in text
        for s in weapon['shells']:
            cells = ' '.join(num(x) for pair in zip(s['penetration'],s['damage']) for x in pair)
            assert s['name'] + ' ' + cells in text, (weapon['name'],s)
    return {'274.4mm/40 Mle 1893': french, '152mm/35 Pattern 1877': russian}


# Mahan 2022 F-1/F-2. Decimal ranges are kiloyard-sized values under a
# mislabeled yards header; Monroe's explicit yard entries establish the scale.
# Later range upgrades explicitly dated 1904 are excluded from the 1901 fit.
TORPEDOES = {
 'RGF 18in MkV*': (138,[500,1500],[33,27],57,95,'Gyro'),
 'RGF 18in MkIV': (138,[800],[28],53,78,'None'),
 'RGF 18in MkIII': (138,[800],[31],53,78,'None'),
 'RGF 18in MkII': (138,[800],[30],55,85,'None'),
 'RL 14in MkVIII': (137,[600],[26],39,29,'None'),
 'B90/450': (138,[400,1100],[30,25],56,90,'None'),
 'B57/356': (138,[700,1100],[24,21],48,57,'None'),
 'Mle 1892': (137,[400,900],[31,28],53,75,'None'),
 'Mle 1889': (137,[400,900],[32,28],53,75,'None'),
 'Mle 1885 14 inch': (137,[400],[26],34,20,'None'),
 'Mle 1880': (137,[400],[22],33,18,'None'),
 'Model 1889 B': (138,[700],[23],54,80,'None'),
 'Model 1889 O': (138,[700],[25],54,80,'None'),
 'Model 1892': (138,[700],[25],55,86,'None'),
 'Model 1894 C': (138,[700],[27],54,80,'None'),
 'Model 1898': (138,[600,1000],[29,25],50,66,'None'),
}


def enrich(ship, raw):
    ship = json.loads(json.dumps(ship))
    review = []
    base_remarks = norm(raw.split('Remarks:',1)[1].split('Damage & Speed Breakdown:',1)[0])
    # Retain all base qualifications; dated changes are separately controlled by the 1901 fit.
    base = base_remarks.split('•',1)[0].strip()
    if ship['className']=='Admiral class':
        ship['searchlights']='2F/P/S/2A 60cm (1880)'
        ship['displacement']='10619 n'
    if ship['name'] in ('Re Umberto','Sicilia','Sardegna'):
        ship['displacement']={'Re Umberto':'13673','Sicilia':'13058','Sardegna':'13641'}[ship['name']]
    if ship['className']=='Italia':
        ship['displacement']='13678 n' if ship['name']=='Italia' else '13336 n'
    if ship['name'] in ('Chesma','Sinop'):
        ship['displacement']='11396' if ship['name']=='Chesma' else '11310'
        for armor in ship['componentArmor']:
            if armor['component']=='Main barbette hood': armor['rating']='5'
    # Annex paragraphs explicitly contain these exceptions missed by the older catalogue index.
    if ship['className']=='Dvenadtsat’ Apostolov':
        ship['componentArmor']=[dict(component='Main barbette hood',rating='5'),dict(component='Main magazine',rating=ship['armor'].split('/')[0]),dict(component='152-mm gun / port-starboard above-water tubes',rating='8')]
    total = re.search(r'Total torpedo loadout:\s*(\d+)',base)
    if total:
        ship['torpedoStock']=int(total[1])
    if ship['className']=='Italia': ship['torpedoStock']=4 if ship['name']=='Italia' else 0
    capacity = re.search(r'Can carry (\d+) mines',base,re.I)
    ship['mineCapacity']=int(capacity[1]) if capacity else 0
    ship['pre1895']=bool(re.search(r'Laid down before 1895',base,re.I))
    ship['classServiceOnly']=ship['name'].lower()!=ship['className'].lower()
    if not ship['pre1895']:
        review.append('Laydown-age band not given: severity fields show pre-1895 / 1895-1907 alternatives. Do not use the class service year as a keel date.')
    if ship['classServiceOnly']:
        review.append('In-service year marked * is the class-annex reference, not a verified individual commissioning date.')
    for issue in ship['issues']:
        if not issue.startswith(('Individual mount arcs','Shell allocation','Keel-laying')):
            review.append(issue)
    if ship['className']=='Royal Sovereign':
        review.append('1899-1902 light-battery removal is not dated for each ship: base 12 x 3pdr / rating 7.2 retained; confirm whether this vessel should instead have 6 / 3.6.')
    if '(1890)' in ship['searchlights']:
        review.append('Annex labels searchlights 1890. Ranges use the rulebook early (1880) technology table; confirm this interpretation.')
    if ship['mineCapacity']:
        review.append(f'Mine capacity {ship["mineCapacity"]}; actual load and mine type are unspecified. No mine damage/type is assumed.')
    ship['baseRemarks']=base
    ship['review']=review
    if ship['name']!='Rostislav':
        ship['notes']=[n.replace('; Rostislav treated as tumblehome for this rule.', '.') for n in ship['notes']]
    return ship


def effective_variant(value):
    m = re.search(r'(?:Mle\s*)?M?((?:18|19)\d\d)',value)
    if m: return ('est ' if 'est' in value else 'M') + m[1]
    return ''


def gun_rows(ship, weapons, supplements, mahan):
    rows=[]; details=[]
    for battery,g in enumerate((g for g in ship['groups'] if g['kind']=='gun'),1):
        w=weapons.get(g['weaponId']) or supplements.get(g['name'])
        alias=g['name'] in supplements
        if w is None:
            ship['review'].append(f'UNRESOLVED WEAPON: {g["name"]}. Neither supplied gun annex gives a verified exact match. Ballistic cells marked ?; no caliber-only substitute.')
            shells=[shell('TBC','',[None]*4,[None]*4,'Unresolved designation')]
            rate='TBC'
        else:
            shells=json.loads(json.dumps(w['shells']))
            rate=w['gunType']
            if '(SL1)' in g['name']: rate='SL1'
            if alias:
                ship['review']=[issue for issue in ship['review'] if issue!='Weapon-table link pending: '+g['name']]
                ship['review'].append(f'EXPLICIT DESIGNATION ALIAS: {g["name"]} uses {w["name"]} in {w["source"]}; caliber/model family and source are shown for judge review.')
                if g['name']=='152mm/35 Pattern 1877':
                    ship['review'].append('The newer Mahan gun table labels its 152mm/35 row Pattern 1887, differing from the ship entry. This sheet uses Monroe\u2019s explicitly labeled 6in/35 M1877 row; confirm the designation before play.')
            if not alias:
                source=norm(mahan[w['pdfPage']-1].get_text())
                for s in shells:
                    cells=' '.join(num(x) for pair in zip(s['penetration'],s['damage']) for x in pair)
                    assert s['name']+' '+cells in source,(g['name'],s)
            if w.get('incompleteShells'):
                assert w['name']=='340mm/29 Mle 1884'
                shells.append(shell('Com','',[None,11,10,8],[11,16,15,14],"Mahan C-4 / PDF 126; short Pen is blank"))
                ship['review'].append('340mm/29 Mle 1884 Com row has a blank short-range penetration in the source. That cell alone is ?; the seven printed cells are retained.')
        buckets=OrderedDict()
        for s in shells:
            variant=effective_variant(s.get('variant',''))
            buckets.setdefault(variant,[]).append(s)
        first=True
        for variant, ammo in buckets.items():
            for offset in range(0,len(ammo),2):
                rows.append(dict(battery=battery, group=g, shells=ammo[offset:offset+2], variant=variant, rate=rate, continuation=not first, alias=alias))
                first=False
        details.append(dict(battery=battery, group=g, weapon=w, shells=shells, alias=alias, rate=rate))
    return rows,details


def base_fields(ship):
    speed=ship['speedSteps'][0]; fast=speed>=18
    f={'Ship_Name':('HMS ' if ship['nation']==0 else '')+ship['name'], 'Ship_Class':ship['className'],
       'In_Service':ship['commissioned']+('*' if ship['classServiceOnly'] else ''),
       'Ship_Type':ship['shipType'],'Size_Class':'B','Size_Description':'Medium','Propulsion_Type':ship['propulsion'],
       'Crew':ship['crew'],'Armor':ship['armor'],'Ship_Speed':num(speed),'Gunnery_Standard':ship['gunneryStandard'],
       'Light_Battery_Guns':ship['lightBattery'],'Light_Battery_Rating':num(ship['lightBatteryRating'])+' total / '+num(ship['lightBatteryRating']/2)+' per side',
       'Advance_Standard':'300','Advance_Hard':'200','Speed_Loss_Standard':'3','Speed_Loss_Hard':'4',
       'Accel_Less75':'4' if fast else '3','Accel_Greater_75':'2','Decel':'6' if fast else '5',
       'chFire':'D6+2%','chFlood':'D6+3%' if ship['floodingSeverityModifierPct'] else 'D6+2%',
       'chUWD':'2D6+5%' if ship['floodingSeverityModifierPct'] else '2D6+4%',
       'chkTumblehome':'Yes' if ship['floodingSeverityModifierPct'] else 'Off','chkCalcSpeed':'Off',
       'Mine1_Type':'Unspecified' if ship['mineCapacity'] else 'Not listed',
       'Mine1_Number':'TBC' if ship['mineCapacity'] else ''}
    for i,key in enumerate(('Damage_0','Damage25','Damage50','Damage75','Damage90','Damage100')):f[key]=num(ship['damageThresholds'][i])
    for i,key in enumerate(('ship_spd0','ship_spd25','ship_spd50','ship_spd75')):f[key]=num(ship['speedSteps'][i])
    vals=['1-7','8-12','13-14','15+'] if ship['pre1895'] else ['1-7/1-8','8-12/9-13','13-14/14-15','15+/16+']
    for i,value in enumerate(vals):f['SeverityLevel'+str(i)]=value
    for k in ('Advance_Standard','Advance_Hard','Speed_Loss_Standard','Speed_Loss_Hard','Accel_Less75','Accel_Greater_75','Decel'):f['cbo'+k]=f[k]
    lights=re.search(r'(.+?)\s+(\d+)cm\s+\((\d+)\)',ship['searchlights'])
    if lights:
        arcs,diam,tech=lights.groups();f.update(Searchlight1_tech=tech,Searchlight1_Arcs=arcs,Seachlight1_diameter=diam)
        early={40:[3500,3000,2500,2000,1500],60:[4000,3500,3000,2500,2000],75:[4500,4000,3500,3000,2500],90:[5000,4500,4000,3500,3000]}
        late={40:[4000,3500,3000,2500,2000],60:[5000,4500,4000,3500,3000],75:[5500,5000,4500,4000,3500],90:[6000,5500,5000,4500,4000]}
        keys=['Searchlight1_10perc','Searchlight1_25perc','Searchlight1_50perc','Searchligh1_75perc','Searchlight1_90perc']
        for k,v in zip(keys,(late if tech=='1896' else early)[int(diam)]):f[k]=str(v)
    return f


def torpedo_data(ship, mahan):
    result=[]
    for g in (g for g in ship['groups'] if g['kind']=='torpedo'):
        match=next((key for key in sorted(TORPEDOES,key=len,reverse=True) if key in g['name']),None)
        assert match,g
        page,ranges,speeds,damage,warhead,guidance=TORPEDOES[match]
        assert match.replace('14 inch','14in') in norm(mahan[page-1].get_text()).replace('14 inch','14in'),match
        stock=re.search(r'w/(\d+|\?)',g['name'])
        count=stock[1] if stock else '?'
        shared=(ship['className'] in ('Canopus','Majestic','Renown') and 'subm' in g['name'])
        result.append(dict(group=g, type=match, ranges=ranges, speeds=speeds, damage=damage, warhead=warhead, guidance=guidance,
                           nominalStock=count, stockLabel=(count+'/room' if shared else count+'*'), source=f'Mahan F-{page-136} / PDF {page}'))
    return result


def form_fields(ship, rows, torps, page_index, page_count):
    f=base_fields(ship)
    for i,row in enumerate(rows,1):
        g=row['group'];key=f'Gun{i}_';b='B'+str(row['battery'])
        f[key+'mounts']=('SAME '+b if row['continuation'] else g['arcNotation']+'\n('+str(g['barrels'])+')'+str(g['mounts'])+' '+b)
        design=re.sub(r'\s*\([^)]*\)','',g['name']).replace(' Pattern ',' P').replace(' EOC Pattern ',' EOC P')
        f[key+'Design']=design
        f[key+'Remarks']=row['rate']+('\n'+row['variant'] if row['variant'] else '')+('\ncont.' if row['continuation'] else '')
        f['Alt_GS_'+str(i-1)]=ship['gunneryStandard']
        for band,(lo,hi) in enumerate(((0,1000),(1001,2500),(2501,4500),(4501,7000))):
            f[f'GS_low_range_{i-1}_{band}']=str(lo);f[f'GS_high_range_{i-1}_{band}']=str(hi)
        for slot,s in enumerate(row['shells'],1):
            f[key+f'Shell{slot}']=s['name']
            factor=.75 if s['name'] in ('AP','SAP') else 1 if s['name'] in ('APC','SAPC') else .5
            for band in range(4):
                prefix=key+f'Shell{slot}_';pen=s['penetration'][band]
                f[prefix+'Pen'+str(band+1)]=num(pen)
                f[prefix+'Pen'+str(band+1)+'_F']=quarter(None if pen is None else pen*factor)
                f[prefix+'Damage'+str(band+1)]=num(s['damage'][band])
    for i,t in enumerate(torps,1):
        p=f'Torp{i}_';g=t['group']
        f.update({p+'Mounts':g['arcNotation']+'('+str(g['barrels'])+')'+str(g['mounts']),p+'Tube':'subm.' if 'subm' in g['name'] else 'aw/deck',
                  p+'Type':t['type'],p+'torps_per_mount':t['stockLabel'],p+'Range':'/'.join(map(str,t['ranges'])),p+'speed':'/'.join(map(str,t['speeds'])),
                  p+'dist_per_turn':'/'.join(str(v*100) for v in t['speeds']),p+'Damage':str(t['damage'])})
        if width(f[p+'Mounts'],4.8)>36:
            f[p+'Mounts']=f'({g["barrels"]}){g["mounts"]} notes'
    armor='; '.join(a['component']+' '+a['rating'] for a in ship['componentArmor'])
    f['Remarks1']=(f'PANTELLERIA | 14 FEB 1901 | {NATIONS[ship["nation"]]}\n'
                   f'{ship["id"]} | form {page_index+1}/{page_count}\n'+ship['source'].replace("In Mahan's Wake ",'Mahan ')+'\n'
                   'B# identifies a physical battery. SAME B#\ncontinues its ammunition, NOT extra guns.\n'
                   'Shell models in gun remarks; all are\nreference types, not confirmed ammo stocks.\nSee attached configuration/source notes.')
    f['Remarks2']=('Torpedo settings use matching order across\nrange / speed / nominal 3-min travel.\nStop at maximum run. * is source w/N\nstock notation, NOT an independent reload\npool for every tube; see shared-room notes.\n'
                   'Total torpedoes: '+('not specified' if ship['torpedoStock']<0 else str(ship['torpedoStock']))+'.\n'
                   + (f'Mine capacity {ship["mineCapacity"]}; type/load TBC.\n' if ship['mineCapacity'] else 'No mine fit stated in this annex entry.\n')
                   +'Pen: normal / F; exact fractions retained.')
    f['Remarks3']=('DoB v1.1: 3-2 maneuvers;\n4-5 lights; 6-2/3 damage.\n'+
        ('Severity: pre-1895 laydown\nexplicitly stated in annex.\n' if ship['pre1895'] else 'Severity % paired: pre-1895 /\n1895-1907. Keel date TBC.\n')+
        f'Damage modifier: {ship["specialDamageModifierPct"]}%.\n'+
        ('Flooding +1% incl. UWD.\n' if ship['floodingSeverityModifierPct'] else '')+
        ('* Service year is CLASS data.\n' if ship['classServiceOnly'] else '')+
        'Source ambiguities: see notes.')
    return f


def render_form(fields):
    # The form uses WinAnsi Helvetica; normalize typographic punctuation before
    # measuring it so font fallback cannot clip the last letter of a long name.
    fields={k:v.replace('\u2019',"'").replace('\u2018',"'").replace('\u2013','-').replace('\u2014','-') for k,v in fields.items()}
    doc=pdf.open(TEMPLATE);page=doc[0];rendered={};sizes={}
    for w in list(page.widgets()):
        name=w.field_name;value=fields.get(name,'')
        if name in ('txtCalcSpeeds','Text3'):value=w.field_value
        if w.field_type==pdf.PDF_WIDGET_TYPE_CHECKBOX:value=fields.get(name,'Off')
        elif w.field_type==pdf.PDF_WIDGET_TYPE_COMBOBOX:
            choices=[x[0] if isinstance(x,(list,tuple)) else x for x in w.choice_values or []]
            if not value:value='-' if '-' in choices else ''
            elif value not in choices:w.choice_values=choices+[value]
        if value and w.field_type!=pdf.PDF_WIDGET_TYPE_CHECKBOX and name not in ('txtCalcSpeeds','Text3'):
            multi=name.startswith('Remarks') or (name.startswith('Gun') and name.endswith(('mounts','Design','Remarks')))
            size=6 if name.endswith('_F') else 7.5 if name.startswith('Gun') and ('Pen' in name or 'Damage' in name) else 6.3 if name.startswith('Torp') else 6.4 if name.startswith('SeverityLevel') else 7 if multi or name in ('chFire','chFlood','chUWD') else 8 if name.startswith('Light_Battery') else 9
            if multi:
                while True:
                    value=wrap(fields[name],w.rect.width-3,size)
                    if len(value.split('\n'))*size*1.17 <= w.rect.height-3:break
                    size-=.15
                    assert size>=5.5,('Multiline field cannot fit legibly',name,fields[name])
                w.field_flags |= pdf.PDF_TX_FIELD_IS_MULTILINE
            else:
                padding=6 if name in ('Ship_Name','Ship_Class') else 2
                if width(value,1):size=min(size,(w.rect.width-padding)/width(value,1))
                assert size>=4.8,('Single-line field too small',name,value,size)
            w.text_fontsize=size; sizes[name]=size
        w.field_value=value;w.text_color=(0,0,0);w.update();rendered[name]=value
    visible=[]
    for w in page.widgets():
        flags=int(doc.xref_get_key(w.xref,'F')[1] or '0')
        if not flags&2 and w.field_name in sizes:
            visible.append((w.field_name,pdf.Rect(w.rect)))
    doc.bake(annots=False,widgets=True)
    for key in ('AcroForm','Names','OpenAction','AA'):doc.xref_set_key(doc.pdf_catalog(),key,'null')
    # Audit actual painted text within each field, including the bottom of wrapped fields.
    for name,rect in visible:
        painted=page.get_text(clip=rect+(-1,-1,1,1))
        compact=lambda value:re.sub(r'\s+','',value)
        assert compact(rendered[name]) in compact(painted),('Clipped field',name,rendered[name],painted)
    return doc,dict(values=rendered,fontSizes=sizes,visibleFieldsChecked=len(visible))


def appendix(ship, details, torps):
    buffer=BytesIO();styles=getSampleStyleSheet()
    styles.add(ParagraphStyle(name='Fine',fontName='Helvetica',fontSize=8.5,leading=11,spaceAfter=5,splitLongWords=True))
    styles.add(ParagraphStyle(name='Cell',fontName='Helvetica',fontSize=7.7,leading=9.7))
    def p(t,style='Fine'):return Paragraph(escape(str(t)).replace('\n','<br/>'),styles[style])
    story=[p(ship['name']+' — Pantelleria 1901','Title'),p(NATIONS[ship['nation']]+' | '+ship['id']+' | Configuration and source notes','Heading2')]
    story += [p('Class: '+ship['className']+'; displacement: '+ship['displacement']+'; crew: '+ship['crew']+'. '+ship['source'])]
    story += [p('READING THE FORM','Heading2'),p('B# labels identify distinct physical batteries. SAME B# only adds ammunition options; never add another mounting or salvo. Values in the diagonal penetration cells are normal / face-hardened, including exact quarter fractions. All shell models shown are dated 1900 or earlier (or undated in the annex); actual allocations and starting stocks remain for the umpire to confirm. In-service year is the annex reference: asterisk means class data, not a verified individual date.')]
    story += [p('1901 FIT / CRITICAL QUALIFICATIONS','Heading2'),p(ship['baseRemarks'])]
    if ship['notes']:story += [p('\n'.join(ship['notes']))]
    story += [p('COMPONENT ARMOR','Heading2'),p('; '.join(a['component']+': '+a['rating'] for a in ship['componentArmor']) or 'No separate component exceptions transcribed; apply the supplied annex and rulebook.')]
    story += [p('PHYSICAL GUN BATTERIES','Heading2')]
    data=[[p('ID','Cell'),p('Annex mounting / actual inventory','Cell'),p('Ballistics reference','Cell')]]
    for d in details:
        g=d['group'];w=d['weapon'];data.append([p('B'+str(d['battery']),'Cell'),p(g['arcNotation']+f' ({g["barrels"]}){g["mounts"]}: '+g['name'],'Cell'),p((w['source'] if w else 'UNRESOLVED — no verified exact match')+'; rate '+d['rate'],'Cell')])
    table=Table(data,colWidths=[28,270,220],repeatRows=1,hAlign='LEFT');table.setStyle(TableStyle([('VALIGN',(0,0),(-1,-1),'TOP'),('GRID',(0,0),(-1,-1),.3,colors.grey),('BACKGROUND',(0,0),(-1,0),colors.HexColor('#eeeeee')),('LEFTPADDING',(0,0),(-1,-1),5),('RIGHTPADDING',(0,0),(-1,-1),5)]));story.append(table)
    story += [Spacer(1,8),p('Light battery: '+ship['lightBattery']+'; aggregate '+num(ship['lightBatteryRating'])+', half per side '+num(ship['lightBatteryRating']/2)+'.'),p('SEARCHLIGHTS: '+(ship['searchlights'] or 'Not supplied in the annex.'))]
    if torps:
        story += [p('TORPEDO INVENTORY AND SETTINGS','Heading2')]
        for t in torps:
            g=t['group'];story.append(p(g['arcNotation']+f' ({g["barrels"]}){g["mounts"]} '+g['name']+'. '+t['source']+f'. Settings: '+', '.join(f'{r} yd at {v} kt' for r,v in zip(t['ranges'],t['speeds']))+f'; {t["damage"]} DP; {t["warhead"]} kg warhead; guidance {t["guidance"]}.'))
        story.append(p('Mahan F-1/F-2 prints decimal, kiloyard-sized ranges under a yards header. Sheet ranges convert those values to yards, cross-checked against Monroe F-1/F-3 explicit units. Where the books differ, newer Mahan 2022 ratings are retained, not silently replaced with older Monroe 2019 ratings. Range extensions explicitly dated 1904 are excluded. Nominal three-minute travel (knots x 100 yards) never permits exceeding the selected maximum run. Source w/N stock notation can represent common rooms: consult the paragraph above before allocating torpedoes by tube.'))
    story += [p('SOURCE CHECKS / UMPIRE DECISIONS','Heading2')]
    for issue in ship['review']:story.append(p('• '+issue))
    story.append(p('Rules: supplied DoB v1.1, printed 3-2 / PDF 21 (maneuvers), 4-5 / PDF 30 (searchlights), 6-2/6-3 / PDF 43-44 (armor, fire/flood and age bands). No new historical sources or 3D-model gun counts were substituted. Current fires/flooding and actual ammunition expenditures remain blank for play.'))
    def footer(c,doc):
        c.saveState();c.setFont('Helvetica',7);c.drawString(42,23,ship['id']+' | Configuration/source appendix | '+str(doc.page));c.restoreState()
    SimpleDocTemplate(buffer,pagesize=letter,rightMargin=42,leftMargin=42,topMargin=38,bottomMargin=38).build(story,onFirstPage=footer,onLaterPages=footer)
    return pdf.open(stream=buffer.getvalue(),filetype='pdf')


def main():
    OUT.mkdir(parents=True,exist_ok=True);REVIEW.mkdir(parents=True,exist_ok=True)
    protected={p:sha(p) for p in (TEMPLATE,MAHAN,MONROE,RULES,PROTOTYPE,CATALOGUE)}
    catalogue=json.loads(CATALOGUE.read_text(encoding='utf-8'));assert len(catalogue['ships'])==42
    mahan=pdf.open(MAHAN);monroe=pdf.open(MONROE);records=load_records(mahan)
    supplements=supplementary_weapons(monroe);weapons={w['id']:w for w in catalogue['weapons']}
    fleet=pdf.open();index=[];toc=[];manifest=[]
    for original in catalogue['ships']:
        first=len(fleet)+1
        if original['index']==0:
            unit=pdf.open(PROTOTYPE);target=PROTOTYPE;ship=original;form_count=1
            info={'approvedPrototypeRetained':True}
        else:
            raw=records[original['className']];ship=enrich(original,raw)
            for val in ship['damageThresholds']+ship['speedSteps']:
                assert re.search(r'(?<!\d)'+re.escape(num(val))+r'(?!\d)',raw),(ship['name'],val)
            rows,details=gun_rows(ship,weapons,supplements,mahan);torps=torpedo_data(ship,mahan)
            # Add every important source uncertainty, without populating plausible substitutes.
            ship['review'].append('Gun mounts marked Casemate retain source arc notation; individual firing sectors are not invented.')
            ship['review'].append('Per-shell starting ammunition and shell-model allocation are not specified; all ballistics are reference options, not proof of stock.')
            form_count=max(1,math.ceil(len(rows)/4),math.ceil(len(torps)/3));unit=pdf.open();pages=[]
            for page in range(form_count):
                fields=form_fields(ship,rows[page*4:page*4+4],torps[page*3:page*3+3],page,form_count)
                form,page_info=render_form(fields);unit.insert_pdf(form);form.close();pages.append(page_info)
            notes=appendix(ship,details,torps);unit.insert_pdf(notes);notes.close()
            unit.set_metadata({'title':ship['name']+' — Pantelleria 14 February 1901','author':'Pantelleria umpire preparation','subject':'Completed DoB/DORS Form 1 v1.4 with source/configuration appendix'})
            stem=ascii_text(('HMS_' if ship['nation']==0 else '')+ship['name']).replace("'",'')
            stem=re.sub(r'[^A-Za-z0-9_-]+','_',stem).strip('_')
            target=OUT/(f'{ship["index"]+1:02}_{NATIONS[ship["nation"]].replace(" ","_")}_{stem}_1901.pdf')
            # Deliverables are rebuilt only by this explicit batch command; inputs stay protected.
            unit.save(target,garbage=4,deflate=True)
            info={'ship':ship,'formPages':pages,'gunBatteries':details,'torpedoes':torps}
            (REVIEW/(ship['id']+'.json')).write_text(json.dumps(info,ensure_ascii=False,indent=2),encoding='utf-8')
        # Validate individual files and make separate visual-review rasters, not raster PDFs.
        check=pdf.open(target)
        assert len(check)==len(unit) and all(tuple(p.rect)==(0,0,612,792) for p in check)
        assert all(not list(p.widgets() or []) for p in check)
        canonical=lambda text:norm(text).replace('\u2019',"'").lower()
        assert canonical(original['name']) in canonical(check[0].get_text()),original['name']
        for p in range(form_count):check[p].get_pixmap(matrix=pdf.Matrix(1.4,1.4)).save(REVIEW/(original['id']+f'-form-{p+1}.png'))
        # Exact text in narrow fields is audited after flattening; no lost ships or duplicate IDs.
        (REVIEW/(original['id']+'-text.txt')).write_text('\n'.join(p.get_text() for p in check),encoding='utf-8')
        fleet.insert_pdf(check);check.close();unit.close()
        toc.append([1,NATIONS[original['nation']]+' — '+original['name'],first])
        index.append(dict(id=original['id'],ship=original['name'],nation=NATIONS[original['nation']],file=target.name,firstFleetPage=first,pages=len(fleet)-first+1,formPages=form_count,source=original['source']))
        manifest.append(dict(id=original['id'],file=target.name,sha256=sha(target),pages=len(fleet)-first+1,review=[] if original['index']==0 else ship['review']))
        print(original['id'],original['name'],'->',len(fleet)-first+1,'pages')
    fleet.set_toc(toc);fleet.set_metadata({'title':'Pantelleria 1901 — complete 42-ship reference packet','author':'Pantelleria umpire preparation','subject':'Owned DoB form / annexes; per-ship bookmarks; original Canopus prototype retained'})
    target=OUT/'Pantelleria_1901_Complete_Fleet_Ship_Sheets.pdf';fleet.save(target,garbage=4,deflate=True);fleet.close()
    with (OUT/'ship_sheet_index.csv').open('w',newline='',encoding='utf-8-sig') as f:
        writer=csv.DictWriter(f,fieldnames=index[0].keys());writer.writeheader();writer.writerows(index)
    for p,h in protected.items():assert sha(p)==h,('Protected input changed',p)
    assert len(index)==42 and len({i['file'] for i in index})==42
    final=pdf.open(target);assert len(final.get_toc())==42
    result=dict(ships=42,newShips=41,totalPages=len(final),fleetPdf=target.name,fleetBytes=target.stat().st_size,
                templateUnchanged=True,approvedCanopusUnchanged=True,protectedSha256={str(p.relative_to(ROOT)):h for p,h in protected.items()},shipsManifest=manifest)
    (REVIEW/'fleet-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
    notes=['PANTELLERIA 1901 — COMPLETE SHIP SHEETS','',
        '42 individual ship PDFs, plus a combined bookmarked fleet PDF. Canopus is the approved prototype, retained byte-for-byte.',
        'New individual PDFs use the original form for every gun-data page, followed by configuration/source notes.',
        'No source PDF, template, application catalogue or approved prototype was modified. The sheets are flattened vector PDFs for consistent printing/browser viewing.',
        'The CSV index maps each ship to its individual file and the combined packet page range.','',
        'BEFORE PLAY: read each ship’s source-check appendix. ? / TBC marks unresolved data, not zero.',
        'Some printed gun designations do not have a verified matching gun-annex entry. These remain explicitly marked rather than receiving an invented caliber-based replacement.',
        'Unresolved main-gun ballistics: Camperdown, Anson, Terrible, Imperator Aleksandr II, and Dvenadtsat\u2019 Apostolov. Review their appendices before using the sheets for automatic calculations.',
        'Bouvet 274.4mm/40 and Russian 152mm/35 M1877 use explicit, documented nominal-caliber/model-family aliases from Monroe’s Legacy.',
        'Mahan’s missing short penetration cell for Marceau’s 340mm Com shell is retained as ?; other printed cells are included.',
        'Class service dates marked * are not individual commissioning dates. Where laydown band is not stated, severity remains paired pre-1895 / 1895-1907 as in the approved prototype.',
        'Torpedo common-room inventories must not be multiplied per tube. Mine-carrying capacity does not establish actual load or mine type.',
        'SAME B# adds shell options to that battery; never count another mounting or salvo.',
        'Later refits (e.g. 1904 range/GS/torpedo upgrades) are excluded from the 14 February 1901 fit.',
        'Actual shell allocation and ammunition stocks remain umpire inputs. The 1900 shell models are reference options, not guaranteed supplies.','',
        'Sources: owned In Mahan’s Wake (2022), Monroe’s Legacy (2019), DoB v1.1 rules (2023), and DOB_DORS_Form_1_V1.4.pdf.',
        'Generator: Tools/build-pantelleria-fleet-sheets.py. Field/provenance manifests and rendered review pages: Artifacts/Pantelleria/ShipSheets/Fleet/.',
        f'Verified: 42 ships; {len(final)} combined pages; 42 bookmarks; all pages Letter; source/template/Canopus hashes unchanged.']
    (OUT/'README_fleet.txt').write_text('\n'.join(notes)+'\n',encoding='utf-8')
    print('PASS:',len(index),'ships;',len(final),'pages;',target.stat().st_size,'bytes; all protected hashes unchanged.')


if __name__=='__main__':main()
