"""Compile the owned book into dated, reviewable fleet data (not PDF scans).

Requires PyMuPDF. Curated 1901 amendments are explicit below; source extracts
stay in ignored Artifacts. No model geometry is used as combat evidence.
"""
from pathlib import Path
import re,json,hashlib,unicodedata,csv,copy
import pymupdf

ROOT=Path(__file__).resolve().parents[1]
BOOK=ROOT/'contextonly'/"In_Mahan's_Wake.pdf"
RULES=ROOT/'contextonly/Dawn_of_the_Battleship_1.1_Rules_17_Feb_23.pdf'
OUT=ROOT/'Assets/Resources/PantelleriaCombat';OUT.mkdir(parents=True,exist_ok=True)
REVIEW=ROOT/'Artifacts/GunneryResearch';REVIEW.mkdir(parents=True,exist_ok=True)
doc=pymupdf.open(BOOK)
def norm(s):return re.sub(r'\s+',' ',s).strip()
def key(s):return re.sub('[^a-z0-9]+','-',unicodedata.normalize('NFKD',s).encode('ascii','ignore').decode().lower()).strip('-')
def clean(s):
 s=re.sub(r'(?m)^In Mahan’s Wake\n\d+\n','',s)
 s=re.sub(r'(?m)^A-\d+\n\s*\(Order #[^)]+\)\s*','',s)
 return s
full='\n'.join(clean(p.get_text()) for p in doc)
heads=list(re.finditer(r'(?m)^([^\n]+)\n(?:BB|BM|CR|PG|DD|TB|PC)\nDisplacement:',full))
records={h[1].strip():full[h.start():heads[j+1].start() if j+1<len(heads) else len(full)] for j,h in enumerate(heads)}
classes=['Canopus','Majestic','Renown','Royal Sovereign','Hood','Admiral class','Re Umberto','Ruggiero Di Lauria','Italia','Charlemagne','Bouvet','Charles Martel','Jauréguiberry','Brennus','Bouvines','Jemmapes','Terrible','Marceau','Imperator Aleksandr II','Dvenadtsat’ Apostolov','Tri Sviatitelia','Rostislav','Ekaterina II','Georgii Pobedonosets']
assert all(c in records for c in classes),set(classes)-records.keys()
pages={c:next(i+1 for i,p in enumerate(doc) if re.search(r'(?m)^'+re.escape(c)+r'\s*\n(?:BB|BM)\n',p.get_text())) for c in classes}
source=ROOT/'Assets/Scripts/PantelleriaScenario.cs'
roster=[]
for n,d,c,names in re.findall(r'Add\((\d+),(\d+),(\d+),([^;]+)\);',source.read_text(encoding='utf-8')):
 for name in re.findall(r'"([^"]+)"',names):roster.append(dict(name=name,nation=int(n),division=int(d),classIndex=int(c)))
assert len(roster)==42
NATIONS=['Great Britain','Italy','France','Russia']
def weapon_rows(text):
 block=text.split('Weapons:',1)[1]
 block=re.split(r'Lt Btry|Searchlights:|Remarks:',block)[0]
 rows=[];row=''
 for line in block.splitlines():
  line=line.strip()
  if not line:continue
  if re.fullmatch(r'[CF](?:/[A-Za-z .-]+)?',line):
   rows.append((norm(row),line));row=''
  else:row+=' '+line
 assert not row.strip(),row
 return rows
def light_rows(text):
 return [(norm(m[1]),float(m[2])) for m in re.finditer(r'Lt Btry[^:]*:\s*([^\n]+)\s*\n\s*\(([\d.]+)\)',text)]
def track(text):
 tail=text.split('Damage & Speed Breakdown:',1)[1]
 tracks=[]
 for m in re.finditer(r'(?m)^([^\n:]+):\s*([^:]+?)(?=\n[^\n:]+:|\Z)',tail):
  values=re.findall(r'(?<!\w)\d+(?:\.\d+)?',m[2])
  if len(values)>=5:tracks.append(dict(label=norm(m[1]),values=[float(x) for x in values[:6]]))
 return tracks
def get(text,name):
 m=re.search(re.escape(name)+r':\s*([^\n]+)',text);return norm(m[1]) if m else ''
def group(row,code,index):
 m=re.match(r'(.+?)\s*\((\d+)\)(\d+)\s+(.+)',row);assert m,row
 arcs,barrels,mounts,name=m.groups();barrels=int(barrels);mounts=int(mounts)
 kind='torpedo' if re.search(r'\bTT\b',name) else 'gun'
 country='GB Export' if 'GB Exp' in code else 'France' if 'France' in code else ''
 parts=[]
 for part in arcs.split('/'):
  qty=re.match(r'^(\d+)([A-Za-z&]+)$',part)
  if qty:parts.extend([qty[2]]*int(qty[1]))
  else:parts.append(part)
 resolved=len(parts)==mounts and 'Casemate' not in arcs
 if not resolved:parts=[arcs]*mounts
 return dict(id=f'g{index:02}',kind=kind,name=name,country=country,mounts=mounts,barrels=barrels,arcNotation=arcs,mountArcs=parts,arcDistributionVerified=resolved,sourceRow=row,sourceCode=code,weaponId='',notes='',mountArmor='',ammunitionTotal=-1)
def replace_group(groups,index,row,code='C'):
 g=group(row,code,index);g['notes']='1901 configuration amendment from ship remarks.';groups[index]=g
def add_group(groups,row,code='C'):
 g=group(row,code,len(groups));g['notes']='1901 configuration amendment from ship remarks.';groups.append(g)
def caliber(name):
 m=re.search(r'(\d+(?:\.\d+)?)\s*(mm|cm|in)\b',name)
 if m:return round(float(m[1])*{'mm':1,'cm':10,'in':25.4}[m[2]],4)
 m=re.match(r'(\d+(?:\.\d+)?)/',name)
 if m:return float(m[1])
 m=re.search(r'(\d+)\s*pdr',name)
 return {1:37,2:40,3:47,6:57,12:76.2}.get(int(m[1]),0) if m else 0

# Weapon annex extraction: a shell row has eight Pen/Dam cells. Continuation
# names are retained, and weapon/shell links are only accepted on exact aliases.
weapon_book=[];current=None;pending=[]
countries={'France','GB','Great Britain','GB Export','Ge Exp','Italy','Japan','China','Russia','Germany','Austria-Hungary','A-H','Argentina','Chile','USA','Spain','Sweden','Turkey','Brazil','Netherlands','Greece','Portugal','Romania'}
shell_types={'AP','APC','APp','AP Shot','Palliser','SAP','SAPC','CP','CPC','Com','HE','BHE','NHE','Shrapnel','Solid'}
for n in range(123,136):
 lines=[l.strip() for l in doc[n-1].get_text().replace('\t','\n').splitlines() if l.strip()]
 try:lines=lines[lines.index('Remarks')+1:]
 except ValueError:continue
 i=0
 while i<len(lines):
  token=lines[i]
  if token in countries:
   current=dict(id='',country='Great Britain' if token=='GB' else token,name='',gunType='Reg',shells=[],incompleteShells=[],pdfPage=n,source=f"In Mahan's Wake C-{n-122}; printed {n-1}; PDF {n}")
   weapon_book.append(current);pending=[];i+=1;continue
  if current is not None and token in shell_types and i+8<len(lines) and all(re.fullmatch(r'\d+(?:\.\d+)?',x) for x in lines[i+1:i+9]):
   typ=next((x for x in pending if x in {'QF','RF','SF','SL1','SL2','SL3','Reg'}),current['gunType'])
   name=norm(' '.join(x for x in pending if x not in {'QF','RF','SF','SL1','SL2','SL3','Reg'}))
   qualifier=' '.join(re.findall(r'\([^)]*\)',name))
   if not current['name']:current['name']=re.sub(r'\s*\([^)]*\).*','',name).strip()
   elif name and not name.startswith('('):current.setdefault('continuationNotes',[]).append(name)
   current['gunType']=typ;current['shells'].append(dict(name=token,variant=qualifier,penetration=[float(x) for x in lines[i+1:i+9:2]],damage=[float(x) for x in lines[i+2:i+9:2]],source=current['source']));pending=[];i+=9;continue
  if current is not None and token in shell_types:
   current['incompleteShells'].append(token+': blank/non-numeric extracted range cells; review original PDF page '+str(n)+'.');pending=[]
  else:pending.append(token)
  i+=1
weapon_book=[w for w in weapon_book if w['name'] and w['shells']]
for w in weapon_book:w['id']=key(w['country']+' '+w['name'])
def canonical(s):
 s=s.replace('Mkl','MkI').replace('Mkll','MkII').replace('Mle ','Mle').replace('Pattern ','Pattern')
 return re.sub(r'[^a-z0-9*]+','',s.lower())
aliases={
 '6in/40 QF MkI/II':'6in/40 QF MkI-III',
 '6in/40 QF MkII':'6in/40 QF MkI-III',
 '12pdr/12cwt QF MkI':'12pdr/12cwt QF MkI, II',
 '6pdr/8cwt QF MkI':'6pdr/8cwt QF MkI, II',
 '10in/32 BL MkIV':'10in/32 BL MkI-IV',
 '6in/26 BL MklV/VI':'6in/26 BL MkIV, VI',
 '6in/26 QF MkI-III, IV':'6in/26 QF MkI-III/VI',
 '13.5in/30 BL MkI/II/III/IV':'13.5in/30 BL MkI - IV',
 '138.6mm/45 Mle 1891':'138.6mm/45 Mle 1891-93',
 '76mm/40 A 1897':'76/40 A 1897',
}
fleet=[];used=set()
for index,ship in enumerate(roster):
 c=classes[ship['classIndex']];t=records[c];issues=[];notes=[]
 gs=[group(row,code,j) for j,(row,code) in enumerate(weapon_rows(t))]
 light=light_rows(t);lightName,lightRating=light[0] if light else ('',0)
 dpTracks=track(t)
 # Apply remarks effective by the scenario date; keep date ranges unresolved.
 if c=='Re Umberto':
  gs=[g for g in gs if '(Sicilia, Sardegna)' not in g['name']] if index==13 else [g for g in gs if '(Re Umberto)' not in g['name']]
  notes.append('Annex lists 57-mm batteries here; institutional historical inventory lists 120-mm guns instead. Keep game and historical evidence distinct.')
  issues.append('Historical 120-mm inventory conflicts with game annex; verify before changing game weapon identity.')
 if c=='Admiral class':
  replace_group(gs,1,'P/S(1)6 6in/26 QF MkI-III, IV');lightName,lightRating='10 3pdr',6.0
  notes.append('1896–97 QF secondary and light-battery amendment applied.')
 if c=='Ruggiero Di Lauria':lightName,lightRating='10 3pdr, 12 1pdr, 5 1pdr revolver, 2 mg',7.5;notes.append('1900 light-battery amendment applied; main battery excludes bow/stern arcs.')
 if c=='Italia':
  gs=[gs[0]]
  add_group(gs,'Casemate(1)6 152/32 A 1882')
  add_group(gs,('PB&SB(1)7' if index==19 else 'PB&SB/PQ&SQ(1)2')+' 152/32 A 1882')
  add_group(gs,'PW/SW(1)4 120/32 A 1885')
  add_group(gs,'P/S(1)2 76mm/40 A 1897')
  if index==19:add_group(gs,'P/S(1)2 aw 356mm TT w/2 B57/356','F')
  lightName,lightRating='6 3pdr, 10 1pdr',6.6
  notes.append('1890s rearmament applied. Secondary/tertiary batteries cannot fire with the main battery. Italia retains two above-water tubes; Lepanto has none.')
  issues.append('1890s secondary replacement preserves the printed pre-refit mount counts; exact revised distribution needs confirmation.')
 if c=='Terrible':
  gs=[g for g in gs if '(C, I, R)' not in g['name']]
  replace_group(gs,0,'F/A(1)2 340mm/35 Mle 1893');notes.append('1898 Terrible main-battery replacement applied; no 420-mm guns retained.')
  issues.append('Submerged-tube torpedo stock is unspecified in the annex.')
 if c=='Marceau':
  for g in gs:
   if '138.6' in g['name']:g['name']+=' QFC';g['notes']='1892 quick-firing conversion applied.'
 if c=='Bouvines' and index==28:lightName,lightRating=light[1]
 if c=='Imperator Aleksandr II':gs=[g for g in gs if '(Imp. Nik.)' not in g['name']]
 if c=='Ekaterina II' and index==39:
  replace_group(gs,0,'PW/SW/A(2)3 305mm/35 Pattern 1885');notes.append('Chesma main-gun exception applied.')
 if c=='Royal Sovereign':issues.append('Six 3-pdr removals span 1899–1902; exact February 1901 vessel status unresolved. Base twelve retained for testing.')
 if c=='Hood':notes.append('1894 bilge-keel turning improvement applied conceptually; low-freeboard heavy-sea exception remains relevant.')
 if c in ['Tri Sviatitelia','Rostislav']:issues.append('Annex prints GS 0*; the 1901 scenario uses GS 0 under rules §5.1.1. Both values retained.')
 if c=='Majestic':
  gs[0]['name']=gs[0]['name'].split('//')[0]
  notes.append('Optical rangefinder FA2 entry retained as a sensor, not a gun. Secondary same-target rangefinder exception needs manual check.')
 if c=='Brennus':notes.append('October 1900 reserve status is historical context; scenario deploys the ship.')
 if 'Tumblehome hull' in t or c=='Rostislav':notes.append('Additional flooding-severity modifier applies; Rostislav treated as tumblehome for this rule.')
 if 'special damage' in t:notes.append('Special damage modifier in annex remarks must be checked before resolving damage.')
 if re.search(r'open barbette|barbette hood',t,re.I):notes.append('Main mounting protection can differ from magazine or hull armor; check component-specific armor.')
 for j,g in enumerate(gs):
  g['id']=f'g{j:02}';g['caliberMm']=caliber(g['name']);g['country']=g['country'] or NATIONS[ship['nation']]
  lookup=g['name'].split(' (')[0]
  wanted=canonical(aliases.get(lookup,lookup))
  matches=[w for w in weapon_book if w['country']==g['country'] and canonical(w['name'])==wanted]
  if len(matches)==1 and g['kind']=='gun':
   g['weaponId']=matches[0]['id'];used.add(matches[0]['id'])
   if lookup in aliases:g['notes']+=' Explicit ship-to-annex weapon-family alias for review/testing: '+lookup+' -> '+aliases[lookup]+'.'
   for gap in matches[0].get('incompleteShells',[]):issues.append('Incomplete shell row for '+g['name']+': '+gap)
  elif g['kind']=='gun':issues.append('Weapon-table link pending: '+g['name'])
  if not g['arcDistributionVerified']:issues.append('Individual mount arcs require review: '+g['name']+' ('+g['arcNotation']+').')
  g['source']=f"In Mahan's Wake A-{pages[c]-74}; printed {pages[c]-1}; PDF {pages[c]}"
 torp=re.search(r'Total torpedo loadout:\s*(\d+)',t)
 totalTorp=int(torp[1]) if torp else -1
 if c=='Italia':totalTorp=4 if index==19 else 0
 if c=='Imperator Aleksandr II':totalTorp=10
 if c=='Re Umberto':totalTorp=5 # five tubes w/1; no shared reload inventory printed
 for g in gs:
  if g['kind']=='torpedo':g['ammunitionTotal']=-1
 # Hull/sister damage tracks are distinct; unresolved labels stay visible.
 damage=[x for x in dpTracks if x['label'].startswith(('Dam Pts','DP'))]
 speeds=[x for x in dpTracks if 'Speed' in x['label'] or 'Spd' in x['label']]
 damageChoice=0
 if c=='Re Umberto':damageChoice=index-13
 if c=='Italia':damageChoice=0 if index==19 else 1
 if c=='Ekaterina II':damageChoice=index-38
 if len(damage)>damageChoice:selectedDP=damage[damageChoice]
 else:selectedDP=damage[0] if damage else dict(label='Unresolved',values=[]);issues.append('Sister-specific damage track not parsed; review source.')
 if c=='Ruggiero Di Lauria' and index>16:chosenSpeed=speeds[1] if len(speeds)>1 else speeds[0]
 elif c=='Ekaterina II' and index==40:chosenSpeed=speeds[1] if len(speeds)>1 else speeds[0]
 else:chosenSpeed=speeds[0] if speeds else dict(label='Unresolved',values=[])
 lightGroups=[]
 for j,m in enumerate(re.finditer(r'(\d+)\s+([^,]+)',lightName)):
  lightGroups.append(dict(id=f'l{j:02}',kind='light',name=m[2].strip(),country=NATIONS[ship['nation']],mounts=int(m[1]),barrels=1,arcNotation='Light battery: unspecified positions',mountArcs=['Unknown']*int(m[1]),arcDistributionVerified=False,weaponId='',caliberMm=caliber(m[2]),source=gs[0]['source'],notes='Inventory contribution; combat uses the annex aggregate light-battery rating. Individual positions unverified.',mountArmor='',ammunitionTotal=-1,sourceRow='',sourceCode=''))
 issues.append('Shell allocation, rounds carried, initial loading and current casualties require umpire initialization; unknown is not unlimited.')
 crew=get(t,'Crew')
 if c=='Re Umberto':crew=str([733,736,794][index-13])
 if c=='Bouvines':crew='362' if index==28 else '343'
 if c=='Jauréguiberry':issues.append('Printed light inventory repeats 1-pdr revolver labels; original labels retained pending clarification.')
 if c=='Italia' and index==20:selectedDP=damage[1] if len(damage)>1 else selectedDP
 fleet.append(dict(id=f'PANT-{index:02}',index=index,name=ship['name'],nation=ship['nation'],division=ship['division'],className=c,configurationDate='1901-02-14',source=gs[0]['source'],displacement=get(t,'Displacement'),sizeClass=get(t,'Size Class') or get(t,'Size class'),commissioned=get(t,'In Service'),crew=crew,propulsion=get(t,'Propulsion'),armor=get(t,'Armor Rtng'),annexGunneryStandard=get(t,'Gunnery Standard'),gunneryStandard='0',lightBattery=lightName,lightBatteryRating=lightRating,searchlights=get(t,'Searchlights'),damageThresholds=selectedDP['values'],speedSteps=chosenSpeed['values'],damageTrackLabel=selectedDP['label'],speedTrackLabel=chosenSpeed['label'],allDamageTracks=damage,allSpeedTracks=speeds,torpedoStock=totalTorp,groups=gs+lightGroups,notes=notes,issues=list(dict.fromkeys(issues))))

armor_exceptions={
 'Canopus':{'6-in casemate':'11F','12-pdr':'4'},
 'Majestic':{'6-in casemate':'11F','12-pdr':'4','Above-water stern tube':'6'},
 'Renown':{'6-in casemate':'11F','12-pdr':'4','Above-water stern tube':'6'},
 'Royal Sovereign':{'Main open barbette':'0','Main magazine':'25','Upper six 6-in shields':'4','Lower four 6-in casemates':'9','Port/starboard above-water tubes':'7','Stern tube':'6'},
 'Hood':{'6-in casemate':'9','Port/starboard above-water tubes':'7','Stern tube':'6'},
 'Admiral class':{'Main open barbette':'0','Main magazine':'22','6-in gun shields':'3','Torpedo tubes':'0'},
 'Re Umberto':{'Main magazine':'18','152-mm gun':'3'},
 'Ruggiero Di Lauria':{'Main mounting':'4','Main magazine':'19','120-mm gun':'4','Torpedo tubes':'4','Steering gear':'4'},
 'Italia':{'Main open barbette':'0','152-mm gun':'4','120-mm gun':'4','Torpedo tubes':'4'},
 'Charlemagne':{'138.6-mm casemate/turret':'5','Above-water torpedo tubes':'5'},
 'Bouvet':{'138.6-mm gun':'8','100-mm gun':'5'},
 'Charles Martel':{'138.6-mm gun':'7','Above-water torpedo tubes':'0'},
 'Jauréguiberry':{'138.6-mm gun':'7','Above-water torpedo tubes':'7'},
 'Brennus':{'164.7-mm casemate':'10','164.7-mm turret':'7','Above-water torpedo tubes':'10'},
 'Bouvines':{'100-mm gun':'5','Torpedo tubes':'0'},
 'Jemmapes':{'100-mm gun':'5','Torpedo tubes':'0'},
 'Marceau':{'Main barbette hood':'2','Main magazine':'22','138.6-mm gun':'5','Above-water torpedo tubes':'5'},
 'Imperator Aleksandr II':{'Main barbette hood':'5','Main magazine':'17','229-mm gun':'5','152-mm gun':'3','Torpedo tubes':'0'},
 'Tri Sviatitelia':{'152-mm casemate':'10F','120-mm casemate':'0','Above-water torpedo tubes':'0'},
 'Rostislav':{'152-mm turret':'10F','37-mm casemate':'0','Above-water torpedo tubes':'0','OPTIONAL upper belt':'12F'},
 'Ekaterina II':{'Main barbette hood':'3','152-mm gun':'0','Above-water torpedo tubes':'0'},
 'Georgii Pobedonosets':{'Main barbette hood':'5','152-mm gun':'0','Above-water torpedo tubes':'0'},
}
for s in fleet:
 c=s['className'];a=copy.deepcopy(armor_exceptions.get(c,{}))
 s['shipType']='BM' if c=='Jemmapes' else 'BB'
 s['classCount']=get(records[c],'In Class') or get(records[c],'In class')
 s['laidDownYear']=-1
 s['issues'].append('Keel-laying date for age-dependent critical severity is not yet sourced; do not substitute commissioning year.')
 if c=='Ekaterina II' and s['index']!=38:a['Main barbette hood']='5'
 s['componentArmor']=[dict(component=k,rating=v,source=s['source']) for k,v in a.items()]
 s['specialDamageModifierPct']=-25 if c in ['Renown','Terrible','Jemmapes','Italia','Tri Sviatitelia','Ekaterina II','Georgii Pobedonosets'] else -15 if c=='Rostislav' else 0
 s['floodingSeverityModifierPct']=1 if c in ['Bouvet','Charlemagne','Charles Martel','Jauréguiberry','Brennus','Rostislav'] else 0
 s['otherBatteriesBlockedByMain']=c=='Italia'
 if c=='Italia' and s['name']=='Lepanto' and len(s['allDamageTracks'])>1:s['damageThresholds']=s['allDamageTracks'][1]['values']

catalog=dict(version=1,id='pantelleria-1901-combat-v1',date='1901-02-14',rules='Dawn of the Battleship v1.1, 17 February 2023',rulesSha256=hashlib.sha256(RULES.read_bytes()).hexdigest(),annexSha256=hashlib.sha256(BOOK.read_bytes()).hexdigest(),ships=fleet,weapons=[w for w in weapon_book if w['id'] in used])
# Optional local testing amendments have an explicit, reviewed patch trail. Never
# derive ratings from caliber or rendered gun counts to fill an absent value.
patch_file=ROOT/'Tools/PantelleriaCombatOverrides.json'
if patch_file.exists():
 patches=json.loads(patch_file.read_text(encoding='utf-8'))
 for patch in patches.get('ships',[]):
  target=next(s for s in fleet if s['id']==patch['id'])
  assert patch.get('reason'), 'Every testing override needs a reason.'
  target.update(patch['set']);target['issues'].append('Testing override: '+patch['reason'])
 catalog['id']=patches.get('catalogId',catalog['id'])
(OUT/'OrderOfBattle.json').write_text(json.dumps(catalog,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
with (ROOT/'Documentation/Pantelleria-Combat-Coverage.csv').open('w',encoding='utf-8-sig',newline='') as f:
 writer=csv.writer(f);writer.writerow(['ship_id','ship','source','gun_barrels','torpedo_tubes','light_items','damage_capacity','reference_speed','issues'])
 for s in fleet:writer.writerow([s['id'],s['name'],s['source'],sum(g['mounts']*g['barrels'] for g in s['groups'] if g['kind']=='gun'),sum(g['mounts']*g['barrels'] for g in s['groups'] if g['kind']=='torpedo'),sum(g['mounts'] for g in s['groups'] if g['kind']=='light'),s['damageThresholds'][-1],s['speedSteps'][0],'; '.join(s['issues'])])
(REVIEW/'all-weapon-rows.json').write_text(json.dumps(weapon_book,ensure_ascii=False,indent=2),encoding='utf-8')
(REVIEW/'coverage.txt').write_text('\n'.join(f"{s['id']} {s['name']}: "+'; '.join(s['issues']) for s in fleet),encoding='utf-8')
print(f"{len(fleet)} ships; {sum(len(s['groups']) for s in fleet)} equipment groups; {sum(g['mounts'] for s in fleet for g in s['groups'])} mounts/light inventory items; {len(catalog['weapons'])} linked weapon definitions.")
print('Distinct unresolved gun identities:')
print('\n'.join(sorted({g['country']+' | '+g['name'] for s in fleet for g in s['groups'] if g['kind']=='gun' and not g['weaponId']})))
print('Damage/speed tracks:')
for s in fleet:print(s['name'],s['damageThresholds'],s['speedSteps'])
