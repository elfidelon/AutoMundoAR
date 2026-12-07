#!/usr/bin/env python3
"""Diagnóstico reproducible de targets. ORB es una heurística; no un rating Vuforia."""
from pathlib import Path
import csv, json, math
import cv2
import numpy as np

ROOT=Path(__file__).resolve().parents[1]
BASE=ROOT/'Docs/Revista/targets'
OUT=BASE/'revision'
NAMES=[m['nombre'] for m in json.loads((BASE/'targets.json').read_text())]


def revisar():
 OUT.mkdir(parents=True,exist_ok=True)
 report=[]
 md=['# Revisión local de targets','',
     'Gris a 1024 × 683 px, rejilla 6 × 4. ORB: nfeatures=8000, fastThreshold=10,',
     'edgeThreshold=16, ocho niveles, scaleFactor=1.2. Se cuentan todos los keypoints',
     'de la pirámide: no son esquinas únicas ni estrellas de Vuforia.',
     'Celda pobre: menos de 12 puntos. Celda vacía: 0 puntos. Coordenadas F1–F4 / C1–C6.',
     '',
     'Zonas lisas: bloques de 64 px con desviación estándar <10 y densidad de bordes',
     'Canny <1 %. Se agrupan bloques contiguos y se reporta la mayor región (área',
     'aproximada y caja). Esto también detecta fondos intencionalmente planos.',
     '',
     '| Target | Puntos ORB | Mín./celda | Pobres | Vacías | Zona lisa mayor |',
     '|---|---:|---:|---:|---:|---:|']
 tables=[]
 for name in NAMES:
  bgr=cv2.imread(str(BASE/f'{name}.jpg'))
  if bgr is None: raise FileNotFoundError(BASE/f'{name}.jpg')
  gray=cv2.cvtColor(bgr,cv2.COLOR_BGR2GRAY)
  h=round(gray.shape[0]*1024/gray.shape[1]);gray=cv2.resize(gray,(1024,h),interpolation=cv2.INTER_AREA)
  orb=cv2.ORB_create(nfeatures=8000,fastThreshold=10,edgeThreshold=16,nlevels=8,scaleFactor=1.2)
  keypoints=orb.detect(gray,None)
  counts=np.zeros((4,6),np.int32)
  for kp in keypoints:
   x,y=kp.pt;counts[min(3,int(y/h*4)),min(5,int(x/1024*6))]+=1
  poor=[{'fila':r+1,'columna':c+1,'puntos':int(counts[r,c])} for r in range(4) for c in range(6) if counts[r,c]<12]
  # Se evalúa la textura sin usar las líneas de la rejilla superpuesta.
  bs=64;nr=math.ceil(h/bs);nc=math.ceil(1024/bs);smooth=np.zeros((nr,nc),np.uint8)
  edges=cv2.Canny(gray,60,140)
  for r in range(nr):
   for c in range(nc):
    tile=gray[r*bs:min(h,(r+1)*bs),c*bs:min(1024,(c+1)*bs)]
    e=edges[r*bs:min(h,(r+1)*bs),c*bs:min(1024,(c+1)*bs)]
    if tile.size and tile.std()<10 and np.count_nonzero(e)/e.size<.01:smooth[r,c]=1
  ncpt,lab,stats,_=cv2.connectedComponentsWithStats(smooth,connectivity=4)
  regions=[]
  for st in stats[1:]:
   x,y,w,hh,area=map(int,st)
   if area<2:continue
   box=[x*bs,y*bs,min(1024,(x+w)*bs),min(h,(y+hh)*bs)]
   regions.append({'bloques':area,'area_aprox_pct':round(area*bs*bs/(1024*h)*100,2),'caja_px':box})
  regions.sort(key=lambda x:x['bloques'],reverse=True)
  largest=regions[0]['area_aprox_pct'] if regions else 0
  record={'nombre':name,'ancho_px':1024,'alto_px':h,'total_orb':len(keypoints),'conteos':counts.tolist(),'minimo':int(counts.min()),'pobres':poor,'vacias':int((counts==0).sum()),'regiones_lisas':regions}
  report.append(record)
  md.append(f'| {name} | {len(keypoints)} | {counts.min()} | {len(poor)} | {(counts==0).sum()} | {largest:.2f} % |')
  tables += ['',f'## {name}','', '| | C1 | C2 | C3 | C4 | C5 | C6 |','|---|---:|---:|---:|---:|---:|---:|']
  for r in range(4): tables.append('| F'+str(r+1)+' | '+' | '.join(map(str,counts[r]))+' |')
  tables+=['','Celdas pobres: '+(', '.join(f"F{p['fila']}C{p['columna']} ({p['puntos']})" for p in poor) if poor else 'ninguna')+'.']
  tables+=['Regiones lisas de al menos dos bloques: '+(str(len(regions))+f'; mayor: {largest:.2f} %, caja {regions[0]["caja_px"]}.' if regions else 'ninguna.')]
  tables+=['',f'![Gris y puntos ORB]({name}-gris-orb.png)']
  cv2.imwrite(str(OUT/f'{name}-gris.png'),gray)
  viz=cv2.cvtColor(gray,cv2.COLOR_GRAY2BGR)
  # Gris con puntos pequeños; cada celda muestra el conteo, se resaltan las pobres.
  for kp in keypoints:
   x,y=map(lambda q:int(round(q)),kp.pt);cv2.circle(viz,(x,y),1,(75,140,20),-1)
  for r in range(4):
   for c in range(6):
    x0=round(c*1024/6);y0=round(r*h/4);x1=round((c+1)*1024/6);y1=round((r+1)*h/4)
    color=(0,0,220) if counts[r,c]<12 else (110,90,0)
    cv2.rectangle(viz,(x0,y0),(x1-1,y1-1),color,1)
    cv2.rectangle(viz,(x0+4,y0+4),(x0+87,y0+29),(255,255,255),-1)
    cv2.putText(viz,str(counts[r,c]),(x0+10,y0+23),cv2.FONT_HERSHEY_SIMPLEX,.58,color,1,cv2.LINE_AA)
  # Caja de mayor región plana, para encontrarla fácilmente al mirar la lámina.
  if regions:
   x0,y0,x1,y1=regions[0]['caja_px'];cv2.rectangle(viz,(x0,y0),(x1-1,y1-1),(180,0,180),2)
  cv2.imwrite(str(OUT/f'{name}-gris-orb.png'),viz)
 (OUT/'conteos.json').write_text(json.dumps(report,indent=2,ensure_ascii=False)+'\n')
 with (OUT/'conteos.csv').open('w',newline='') as f:
  wr=csv.writer(f);wr.writerow(['target','fila','C1','C2','C3','C4','C5','C6'])
  for rec in report:
   for r,row in enumerate(rec['conteos']):wr.writerow([rec['nombre'],r+1,*row])
 md+=['','La caja violeta en las láminas marca la mayor región lisa detectada.',
      'El marco exterior, los sellos y los folios quedan fuera del análisis y del target.',
      'Pendiente: prueba de reconocimiento y seguimiento con iPhone y hojas impresas.',
      'ORB es un diagnóstico local; no sustituye la calificación de Vuforia ni la prueba física.',*tables]
 (OUT/'REPORTE.md').write_text('\n'.join(md)+'\n')
 for rec in report:
  print(rec['nombre'],rec['total_orb'],'mínimo',rec['minimo'],'pobres',len(rec['pobres']),'vacías',rec['vacias'],rec['conteos'],flush=True)
 return report

if __name__=='__main__':revisar()
