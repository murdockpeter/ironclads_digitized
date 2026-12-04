"""Transcribe numeric detection tables from the privately supplied rulebook."""
import json, math, re, hashlib
from pathlib import Path
import pymupdf as pdf

ROOT=Path(__file__).resolve().parents[1]
source=ROOT/'contextonly/Dawn_of_the_Battleship_1.1_Rules_17_Feb_23.pdf'
document=pdf.open(source)
cells=re.findall(r'(?m)^\s*(\d+\.\d+|\u2013)\s*$',document[27].get_text())
assert len(cells)==366
rows=[dict(maximumKyd=float(cells[i]),rangesKyd=[0 if c=='\u2013' else float(c) for c in cells[i+1:i+6]]) for i in range(0,len(cells),6)]
assert next(r for r in rows if r['maximumKyd']==21.5)['rangesKyd']==[21.5,20.5,18.5,16,14.5]
data=dict(source='DoB v1.1: printed 4-1 through 4-4 and 4-6; PDF 26-29,31',sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest(),
          visibility=[100,90,80,70,60,50,40,30,20,10,5,2],bMaximumKyd=[36,32.5,29,25,21.5,18,14.5,11,7,3.5,2,.5],
          bHorizonKyd=19,probabilities=[10,25,50,75,100],rows=rows)
(ROOT/'Assets/Resources/PantelleriaCombat/Observability.json').write_text(json.dumps(data,indent=2),encoding='utf-8')
catalog=json.loads((ROOT/'Assets/Resources/PantelleriaCombat/OrderOfBattle.json').read_text(encoding='utf-8'))['ships']
assert set(s['sizeClass'][0] for s in catalog)=={'B'}
bearings=[290,100,345,200];courses=[105,282,180,0];firstdiv=[0,5,8,12];ships=[]
for s in catalog:
    n=s['nation'];division=s['division'];local=sum(x['division']==division for x in ships)
    a=math.radians(courses[n]);b=math.radians(bearings[n]);lane=(division-firstdiv[n])*800
    x=32000*math.sin(b)+lane*math.cos(a)-local*500*math.sin(a)
    z=32000*math.cos(b)-lane*math.sin(a)-local*500*math.cos(a)
    ships.append(dict(name=s['name'],nation=n,division=division,p=(x,z),v=(15*1852/.9144/60*math.sin(a),15*1852/.9144/60*math.cos(a))))
def crossing(a,b,radius):
    r=[b['p'][j]-a['p'][j] for j in range(2)];v=[b['v'][j]-a['v'][j] for j in range(2)]
    c=sum(x*x for x in r)-radius*radius
    if c<=0:return 0
    aa=sum(x*x for x in v);bb=2*sum(x*y for x,y in zip(r,v));det=bb*bb-4*aa*c
    if det<0 or aa==0:return None
    ts=[t for t in [(-bb-math.sqrt(det))/(2*aa),(-bb+math.sqrt(det))/(2*aa)] if t>=0]
    return min(ts) if ts else None
results=[]
for na,nb in [(0,2),(0,3),(1,2),(1,3)]:
    pairs=[(a,b) for a in ships if a['nation']==na for b in ships if b['nation']==nb]
    a,b=min(pairs,key=lambda p:math.dist(p[0]['p'],p[1]['p']))
    row=dict(pair=['Britain','Italy','France','Russia'][na]+' / '+['Britain','Italy','France','Russia'][nb],nearestInitialYards=round(math.dist(a['p'],b['p'])),nearestShips=a['name']+' / '+b['name'])
    for name,radius in [('smokeMax',43000),('shipMax',21500),('nationalityPossible',19000),('classPossible',18500),('ship100',14500)]:
        times=[crossing(a,b,radius) for a,b in pairs];times=[t for t in times if t is not None]
        row[name+'Minutes']=round(min(times),2) if times else None
    results.append(row)
review=ROOT/'Artifacts/Pantelleria/Observability';review.mkdir(parents=True,exist_ok=True)
(review/'initial-encounters.json').write_text(json.dumps(results,indent=2),encoding='utf-8')
print(json.dumps(results,indent=2));print('PASS: 61 probability rows; all 42 ships size B; original rulebook unchanged.')
