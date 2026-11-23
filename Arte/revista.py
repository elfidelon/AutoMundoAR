#!/usr/bin/env python3
"""Revista AutoMundo AR. Arte manual SVG, sin red. Ejecutar con .tools/venv/bin/python.
Los SVG de targets se incrustan literalmente en las páginas, sin recorte ni retoque.
"""
from pathlib import Path
import argparse, base64, html, io, json, math, re, textwrap
from xml.etree import ElementTree as ET
import resvg_py
import pymupdf as fitz
from PIL import Image, ImageFont

ROOT = Path(__file__).resolve().parents[1]
ART = ROOT / 'Arte'
OUT = ROOT / 'Docs/Revista'
FONT = ART / 'fuentes'
N='#071B3F'; M='#0B2A5E'; B='#1F4E9C'; L='#3B6DB8'; H='#E8EEF8'; W='#FFFFFF'
A='#F5C211'; R='#D8352A'; G='#1FA971'; T='#10203F'; GR='#5B6B88'; PALE='#F3F5F8'
PW=1100; PH=850; TW=1200; TH=800  # Carta horizontal, 100 unidades por pulgada.
PRINT_W=18/2.54*100; PRINT_H=PRINT_W*2/3; TX=(PW-PRINT_W)/2
MARGIN=52; RIGHT=PW-MARGIN; CONTENT_W=RIGHT-MARGIN
FONT_NAMES={400:'Barlow-Regular.ttf',500:'Barlow-Medium.ttf',600:'Barlow-SemiBold.ttf',700:'Barlow-Bold.ttf','title':'BarlowCondensed-BoldItalic.ttf'}
ACHIEVEMENTS=[('primera','Primera vuelta'),('coleccionista','Coleccionista'),('curioso','Curioso'),('mecanico','Mecánico'),('piloto','Piloto'),('claxon','Logro secreto')]
META=[
 {'nombre':'deportivo','modelo':'deportivo','pagina':4,'ancho_m':0.18,'seccion':'Deportivos','titulo':'HECHOS PARA LA CURVA','modelo_nombre':'Auto deportivo','datos':['450 hp','3.8 s 0-100','310 km/h'],'accion':'Abrir puertas','asset':'auto_deportivo','pie':'01 / Carretera de montaña, trazada de curvas y tacómetro.','kicker':'DISEÑO QUE SE PEGA AL ASFALTO'},
 {'nombre':'clasico','modelo':'clasico','pagina':5,'ancho_m':0.18,'seccion':'Clásicos','titulo':'ASÍ RODABAN LOS 60','modelo_nombre':'Auto clásico','datos':['180 hp','9.5 s 0-100','190 km/h'],'accion':'Tocar claxon','asset':'auto_clasico','pie':'02 / Una calle de los años 60: cromo, letreros y gasolina.','kicker':'MEMORIA SOBRE CUATRO RUEDAS'},
 {'nombre':'f1','modelo':'f1','pagina':6,'ancho_m':0.18,'seccion':'Carreras','titulo':'1000 HP EN LA PISTA','modelo_nombre':'Fórmula 1','datos':['1000 hp','2.6 s 0-100','350 km/h'],'accion':'Arrancar','asset':'auto_f1','pie':'03 / Monoplaza, tribuna y telemetría de una vuelta rápida.','kicker':'CADA MILÉSIMA CUENTA'},
 {'nombre':'electrico','modelo':'electrico','pagina':7,'ancho_m':0.18,'seccion':'El futuro','titulo':'EL FUTURO ES ELÉCTRICO','modelo_nombre':'Auto eléctrico','datos':['300 hp','5.0 s 0-100','500 km'],'accion':'Ver batería','asset':'auto_electrico','pie':'04 / Ciudad eléctrica: estación de carga y energía en pantalla.','kicker':'OTRA FORMA DE MOVERSE'},
 {'nombre':'v8','modelo':'v8','pagina':8,'ancho_m':0.18,'seccion':'Bajo el cofre','titulo':'EL V8, POR DENTRO','modelo_nombre':'Motor V8','datos':['8 cilindros','5.0 L','450 hp'],'accion':'Desarmar','asset':'motor_v8','pie':'05 / V8 ilustrado y despiece esquemático con seis componentes.','kicker':'LA FUERZA NACE AQUÍ'},
]

def rect(x,y,w,h,c,rx=0,stroke='none',sw=0):
 return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{rx}" fill="{c}" stroke="{stroke}" stroke-width="{sw}"/>'
def path(d,c='none',stroke=N,sw=5):
 return f'<path d="{d}" fill="{c}" stroke="{stroke}" stroke-width="{sw}" stroke-linecap="round" stroke-linejoin="round"/>'
def circle(x,y,r,c,stroke='none',sw=0):
 return f'<circle cx="{x}" cy="{y}" r="{r}" fill="{c}" stroke="{stroke}" stroke-width="{sw}"/>'
def txt(x,y,s,size=14,c=T,weight=400,title=False,anchor='start',spacing=None):
 fam='Barlow Condensed' if title else 'Barlow'
 style='italic' if title else 'normal'
 extra=f' letter-spacing="{spacing}"' if spacing is not None else ''
 return f'<text x="{x}" y="{y}" fill="{c}" font-family="{fam}" font-size="{size}" font-weight="{700 if title else weight}" font-style="{style}" text-anchor="{anchor}"{extra}>{html.escape(str(s))}</text>'
def g(s,x=0,y=0,scale=1,extra=''):
 return f'<g transform="translate({x} {y}) scale({scale}) {extra}">{s}</g>'
def wrap(s,width,size=14,weight=400,title=False):
 font=ImageFont.truetype(str(FONT/FONT_NAMES['title' if title else weight]),round(size*10))
 rows=[]
 for paragraph in s.split('\n'):
  line=''
  for word in paragraph.split():
   test=f'{line} {word}'.strip()
   if font.getlength(test)/10>width and line: rows.append(line);line=word
   else: line=test
  rows.append(line)
 return rows

def block(x,y,s,width,size=14,c=T,weight=400,leading=None,title=False,max_lines=None):
 rows=wrap(s,width,size,weight,title); leading=leading or size*1.3
 if max_lines is not None and len(rows)>max_lines: raise ValueError(f'Bloque no cabe: {s[:50]} ({len(rows)} > {max_lines})')
 return ''.join(txt(x,y+i*leading,line,size,c,weight,title) for i,line in enumerate(rows))

def svg(w,h,s,physical=None):
 width,height=physical or (w,h)
 return f'<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="{width}" height="{height}" viewBox="0 0 {w} {h}">{s}</svg>'
def render(s,width=None):
 kw={'svg_string':s,'font_dirs':[str(FONT)],'skip_system_fonts':True}
 if width: kw['width']=int(width)
 return resvg_py.svg_to_bytes(**kw)
def inner(p):
 return re.sub(r'</svg>\s*$','',re.sub(r'^.*?<svg[^>]*>','',p.read_text(),count=1,flags=re.S))
CACHE={}
def asset(cat,name,x,y,w):
 key=(cat,name)
 if key not in CACHE: CACHE[key]=inner(ART/'svg'/cat/(name+'.svg'))
 base=1200 if cat=='autos' else 1400 if cat=='logo' and name.startswith('logo_') else 512 if cat in ['logo','insignias'] else 128
 return g(CACHE[key],x,y,w/base)
def car(name,x,y,w=950): return asset('autos',name,x,y,w)
def cuts(x,y,s=1,c=A):
 return g(''.join(path(f'M {i*22+14} 0 H {i*22+27} L {i*22+13} 38 H {i*22} Z',c,'none') for i in range(3)),x,y,s)
def line(x1,y1,x2,y2,c=N,sw=1): return path(f'M {x1} {y1} L {x2} {y2}',stroke=c,sw=sw)
def label(x,y,s,c=N,bg=W,size=25,pad=14):
 ww=ImageFont.truetype(str(FONT/'Barlow-SemiBold.ttf'),size).getlength(s)+2*pad
 return rect(x,y,ww,size+2*pad,bg,3,N,4)+txt(x+pad,y+pad+size*.8,s,size,c,600)

def target_sport():
 s=rect(0,0,1200,800,H)
 s+=path('M 0 195 L 119 53 L 243 168 L 393 29 L 587 236 L 775 118 L 935 225 L 1080 73 L 1200 157 V 446 H 0 Z','#8AB9DB')
 s+=path('M 7 326 L 133 153 L 239 255 L 390 130 L 540 296 L 703 219 L 828 303 L 1006 181 L 1197 299 V 496 H 0 Z',M)
 s+=path('M 77 204 L 133 153 L 181 212 L 143 199 Z M 349 169 L 390 130 L 455 202 L 401 185 Z M 957 230 L 1006 181 L 1053 218 L 1008 209 Z',W,'none')
 s+=path('M 0 475 C 245 321 605 426 706 459 C 935 535 1174 337 1200 360 V 800 H 0 Z',W)
 s+=path('M 0 549 C 245 378 597 462 713 507 C 927 590 1116 450 1200 439 V 800 H 0 Z',GR)
 s+=path('M 0 563 C 239 396 596 480 710 525 C 935 609 1118 471 1200 458',stroke=N,sw=8)
 s+=path('M 60 680 L 204 609 M 373 584 L 503 588 M 781 623 L 913 607 M 1035 563 L 1168 519',stroke=H,sw=14)
 s+=path('M 60 358 V 243 M 29 243 L 61 183 L 96 243 Z',A,N,6)+path('M 54 228 L 66 207 M 67 228 L 55 207',stroke=N,sw=5)
 s+=label(244,50,'PUERTO 17',W,N,24)+label(743,70,'ALT. 2400',N,W,21)
 s+=circle(1032,194,123,W,N,8)+path('M 937 223 A 100 100 0 1 1 1128 221',stroke=N,sw=15)
 for a in [-150,-110,-65,-20,20]:
  x=1032+96*math.cos(math.radians(a));y=194+96*math.sin(math.radians(a)); xx=1032+77*math.cos(math.radians(a));yy=194+77*math.sin(math.radians(a))
  s+=line(x,y,xx,yy,N,6)
 s+=path('M 1032 194 L 1095 125',stroke=R,sw=9)+circle(1032,194,12,N)+txt(1032,252,'RPM ×1000',19,N,600,anchor='middle')
 s+=car('auto_deportivo',155,236,950)
 s+=label(33,685,'CURVA 08',N,A,28)+path('M 346 757 L 450 710 L 540 718 L 520 752 L 464 739 L 363 782 Z',H,N,4)
 s+=label(846,704,'KM 42',W,N,31)+path('M 1097 669 L 1137 624 L 1170 651 L 1127 697 Z',A,N,5)
 s+=label(628,711,'12 %',N,W,30)
 return s

def target_classic():
 s=rect(0,0,1200,800,'#F5EBD7')
 # Fachadas de alturas diferentes: arquitectura amplia, sin texturas en mosaico.
 s+=rect(0,42,286,354,'#C4D5E7',0,N,6)+rect(290,121,360,269,W,0,N,6)+rect(655,17,278,380,'#97AFCC',0,N,6)+rect(938,83,262,322,'#E6BC93',0,N,6)
 s+=label(21,69,'SERVICIO',W,N,30)+rect(34,158,104,148,M,0,N,5)+rect(160,177,94,101,W,0,N,5)
 s+=path('M 312 192 H 626 L 608 226 H 325 Z',R,N,5)+txt(468,173,'CAFÉ 60',34,N,700,anchor='middle')
 s+=rect(339,252,95,130,H,0,N,5)+rect(468,252,145,95,M,0,N,5)+path('M 531 253 V 347',stroke=W,sw=5)
 s+=rect(691,65,184,64,N,0,N,5)+txt(782,111,'RADIO',37,W,700,anchor='middle')+rect(684,165,84,131,H,0,N,5)+rect(808,193,93,188,M,0,N,5)
 s+=txt(1069,142,'RUTA',32,N,700,anchor='middle')+txt(1069,194,'1964',46,N,700,True,anchor='middle')+path('M 967 229 H 1160 V 368 H 967 Z M 1065 229 V 368',H,N,6)
 s+=path('M 0 406 L 1200 432 V 800 H 0 Z','#8D9AAA')+path('M 0 402 L 1200 428',stroke=N,sw=8)+path('M 20 667 L 277 646 M 446 637 L 669 624 M 888 606 L 1183 582',stroke=W,sw=13)
 s+=car('auto_clasico',5,306,330).replace('#8AB9DB','#D9B06D')
 # Surtidor simple en primer plano, asimétrico respecto al coche.
 s+=rect(54,354,94,224,R,10,N,6)+rect(67,372,67,58,W,3,N,5)+txt(100,412,'95',32,N,700,anchor='middle')+path('M 148 409 Q 210 407 183 503 L 166 518 V 453',stroke=N,sw=11)+rect(40,567,123,25,W,3,N,5)
 s+=car('auto_clasico',220,261,970)
 s+=label(25,704,'LEÓN · CALLE 6',N,W,24)+path('M 404 733 L 536 708 L 598 739 L 459 768 Z',M,N,5)+path('M 445 731 L 502 746 M 475 721 L 531 735',stroke=H,sw=6)
 s+=label(695,706,'SALIDA 12',W,N,30)+path('M 1037 722 H 1164 L 1125 688 M 1164 722 L 1125 757',stroke=N,sw=10)
 return s

def target_f1():
 s=rect(0,0,1200,800,'#B7C9E3')
 s+=path('M 0 59 L 734 0 L 793 247 L 0 302 Z',W,N,7)+path('M 0 145 L 750 88 M 0 227 L 776 168',stroke=M,sw=14)
 # Público como siluetas simples; distribución fija irregular.
 for x,y,r in [(36,95,14),(107,80,11),(180,99,15),(271,70,12),(349,64,16),(438,55,12),(542,50,17),(635,42,13),(701,59,11),(64,189,15),(152,180,12),(238,173,16),(322,162,11),(422,159,15),(499,133,13),(595,147,15),(708,135,17)]:
  s+=circle(x,y,r,N)+path(f'M {x-r*1.5} {y+37} L {x-r} {y+15} H {x+r} L {x+r*1.5} {y+37} Z',R if x%3==0 else M,'none')
 s+=rect(842,36,316,216,N,5,N,6)+txt(869,85,'TELEMETRÍA / 08',25,W,600)+txt(866,167,'350',82,A,700,True)+txt(1057,162,'km/h',27,W,600)
 s+=path('M 870 223 L 913 202 L 947 217 L 1007 187 L 1043 201 L 1096 181 L 1132 185',stroke=H,sw=5)
 s+=path('M 0 377 L 358 292 L 832 318 L 1200 263 V 800 H 0 Z',GR)
 s+=path('M 0 412 L 371 329 L 837 354 L 1200 301',stroke=W,sw=17)+path('M 0 434 L 373 352 L 838 376 L 1200 324',stroke=R,sw=16)
 s+=path('M 0 768 L 345 663 L 844 720 L 1200 569',stroke=N,sw=22)+path('M 0 740 L 345 634 L 841 690 L 1200 538',stroke=W,sw=12)
 s+=car('auto_f1',72,230,1050)
 s+=label(24,317,'DRS',N,A,31)+label(954,328,'S3 / 02',W,N,25)
 s+=label(422,245,'PIT 04',N,W,27)
 s+=txt(39,590,'08',97,W,700,True)+path('M 1066 478 L 1161 416 L 1167 457 L 1121 489 L 1158 507 L 1121 541 Z',A,N,5)
 s+=label(36,710,'APEX +0.12',N,W,28)+label(793,712,'VUELTA 07',W,N,32)
 s+=path('M 424 760 L 483 720 L 549 766 M 480 724 L 479 785 M 599 751 L 635 716 L 673 746 L 721 707',stroke=A,sw=8)
 return s

def target_ev():
 s=rect(0,0,1200,800,'#EDF4ED')
 s+=path('M 0 118 H 152 V 24 H 300 V 322 H 0 Z','#9EBBBD',N,6)+rect(342,69,245,281,W,0,N,6)+path('M 637 321 V 111 L 760 38 L 891 118 V 340 Z','#B1C4DD',N,6)+rect(964,88,236,278,H,0,N,6)
 s+=rect(32,163,93,86,H,0,N,5)+rect(191,55,67,179,M,0,N,5)+label(363,95,'CIUDAD E',W,N,25)+rect(373,190,168,101,G,0,N,5)+txt(460,232,'ENERGÍA',24,N,600,anchor='middle')+txt(460,273,'100%',38,N,700,True,anchor='middle')
 s+=path('M 673 154 L 755 110 L 755 271 H 673 Z',W,N,5)+rect(797,171,55,129,M,0,N,5)+path('M 991 132 H 1167 V 183 H 991 Z',W,N,5)+txt(1077,168,'NODO 4',25,N,700,anchor='middle')
 s+=path('M 0 367 L 1200 387 V 800 H 0 Z','#AAB6BA')+path('M 0 367 L 1200 387',stroke=N,sw=7)+path('M 0 439 L 363 450 L 1200 659',stroke=W,sw=11)
 s+=rect(55,283,136,288,G,10,N,7)+rect(72,308,102,116,N,5,N,4)+txt(123,347,'CARGA',23,W,600,anchor='middle')+txt(123,391,'82%',42,A,700,True,anchor='middle')
 s+=path('M 192 353 C 301 346 265 539 345 549 L 370 524',stroke=N,sw=13)+path('M 358 518 L 385 508 L 400 532 L 372 546 Z',W,N,5)
 s+=car('auto_electrico',209,239,970)
 s+=path('M 1000 314 L 1110 271 L 1145 309 L 1120 343 L 1147 370 L 1089 389 L 1062 344 Z',W,N,5)+path('M 1091 304 L 1065 336 H 1097 L 1081 363',stroke=G,sw=7)
 s+=label(32,687,'500 km',W,N,44)+path('M 346 718 H 499 V 773 H 346 Z M 499 735 H 516 V 757 H 499',H,N,6)+path('M 365 730 H 389 V 761 H 365 Z M 404 730 H 430 V 761 H 404 Z M 445 730 H 475 V 761 H 445 Z',G,'none')
 s+=label(661,714,'RUTA LIMPIA',N,W,28)+path('M 1012 718 L 1055 679 H 1153 V 748 H 1080 L 1057 772 Z',G,N,5)+txt(1103,728,'E-04',28,N,700,anchor='middle')
 return s

def target_v8():
 s=rect(0,0,1200,800,'#E4EAF1')
 s+=path('M 22 139 V 24 H 296 M 924 21 H 1176 V 172 M 24 623 V 778 H 219 M 992 777 H 1176 V 631',stroke=M,sw=6)
 s+=txt(47,75,'V8 / 5.0 L',44,N,700,True)+txt(767,72,'DESPIECE 06',34,N,600)
 s+=label(286,107,'BANCADA',W,M,24)+path('M 353 159 L 353 195 L 416 254',stroke=M,sw=4)
 s+=label(509,107,'ADMISIÓN',N,W,24)+path('M 599 159 V 227',stroke=N,sw=4)
 s+=car('motor_v8',179,141,848)
 # Seis piezas aisladas y esquemáticas; llamadas legibles y diferentes.
 s+=path('M 44 206 L 140 183 L 173 228 L 78 253 Z',W,N,6)+path('M 78 253 V 291 L 173 267 V 228 M 86 267 L 155 248',H,N,6)+path('M 118 281 L 133 332 L 152 324 L 139 277',R,N,5)+circle(145,334,18,H,N,5)
 s+=label(24,111,'01 PISTÓN',W,N,23)+path('M 177 231 L 277 247 L 353 311',stroke=N,sw=4)
 s+=path('M 55 438 L 82 420 L 150 520 L 127 540 Z',W,N,6)+circle(68,429,23,H,N,5)+circle(139,531,29,H,N,5)+circle(139,531,12,N)
 s+=label(22,354,'02 BIELA',W,N,24)+path('M 171 490 L 255 490 L 330 450',stroke=N,sw=4)
 s+=path('M 48 655 L 73 631 L 105 659 L 137 621 L 165 644 L 132 681 L 162 709 L 138 733 L 107 704 L 76 739 L 48 715 L 79 681 Z',GR,N,6)
 s+=label(23,575,'03 CIGÜEÑAL',W,N,22)+path('M 187 668 L 323 668 L 467 549',stroke=N,sw=4)
 s+=label(941,106,'04 VÁLVULA',N,W,23)+path('M 1053 171 L 1053 254 M 1018 254 Q 1053 281 1088 254 Z',R,N,8)+path('M 1031 187 H 1075 M 1031 206 H 1075 M 1031 225 H 1075',stroke=N,sw=6)+path('M 1007 252 L 920 271 L 835 323',stroke=N,sw=4)
 s+=label(947,342,'05 BUJÍA',N,W,24)+path('M 1054 406 V 433 H 1034 V 464 H 1074 V 433 H 1054 M 1040 464 V 500 H 1068 V 464 M 1053 500 V 517 H 1070',W,N,7)+path('M 998 453 L 902 423',stroke=N,sw=4)
 s+=label(943,579,'06 CÁRTER',N,W,23)+path('M 999 659 H 1141 L 1118 721 H 1021 Z',GR,N,6)+path('M 1026 678 H 1112',stroke=W,sw=7)+circle(1103,706,7,N)+path('M 986 672 L 886 655 L 761 571',stroke=N,sw=4)
 s+=txt(341,742,'8 CILINDROS',35,N,700,True)+txt(689,751,'450 hp',49,R,700,True)
 return s
TARGET_BUILDERS=[target_sport,target_classic,target_f1,target_ev,target_v8]
TARGETS={}

def header(num,section,dark=False):
 c=W if dark else N
 return txt(MARGIN,64,'AUTOMUNDO AR',13,c,700,spacing=1.1)+txt(RIGHT,64,section.upper(),12,c,600,anchor='end',spacing=1)+line(MARGIN,80,RIGHT,80,c,1)+cuts(518,49,.38)
def footer(num,section,dark=False):
 c=W if dark else N
 return line(MARGIN,772,RIGHT,772,c,1)+txt(MARGIN,795,'NÚM. 1 / NOVIEMBRE 2026',10.8,c,500,spacing=.6)+txt(RIGHT-58,795,section.upper(),10.8,c,600,anchor='end')+txt(RIGHT,798,f'{num:02}',23,c,title=True,anchor='end')
def seal(x,y):
 return rect(x,y,155,43,N,2)+asset('logo','isotipo',x+2,y-2,45)+txt(x+49,y+18,'ESCANEA AQUÍ',12,W,700)+txt(x+49,y+33,'Modelo 3D en la app',10,W)
def target_on_page(name,y,x=TX):
 image=f'<svg x="{x}" y="{y}" width="{PRINT_W}" height="{PRINT_H}" viewBox="0 0 1200 800" overflow="hidden">{TARGETS[name]}</svg>'
 # El marco común queda fuera del target, igual que el sello AR.
 return image+rect(x-1.1,y-1.1,PRINT_W+2.2,PRINT_H+2.2,'none',0,N,1.1)
def page(s):
 # SVG usa 96 px por pulgada; el viewBox conserva 100 unidades por pulgada.
 return svg(PW,PH,rect(0,0,PW,PH,W)+s,physical=(1056,816))

def cover():
 s=rect(52,52,996,746,N)
 s+=path('M 310 333 L 1048 178 V 423 L 310 578 Z',B,'none')+path('M 310 520 L 1048 365 V 550 L 310 705 Z',M,'none')
 s+=txt(78,80,'NÚM. 1 · NOVIEMBRE 2026',12,W,600,spacing=1.5)+txt(1022,80,'EDICIÓN IMPRESA + AR',11,W,500,anchor='end')
 s+=asset('logo','logo_blanco',69,88,690)
 s+=txt(80,256,'La revista que sale de la página',30,W,title=True)
 s+=txt(80,353,'PAPEL.',78,W,title=True)+txt(80,428,'MOTOR.',78,W,title=True)+txt(80,503,'ACCIÓN.',78,A,title=True)
 # La portada tiene un eje tipográfico y un escenario ancho para cuatro autos.
 s+=car('auto_f1',750,129,275)
 s+=car('auto_deportivo',310,179,700)
 s+=car('auto_clasico',340,461,325)+car('auto_electrico',690,457,325)
 s+=cuts(237,552,.65)
 s+=line(80,626,1022,626,W,1)
 s+=txt(80,658,'Clásicos: así rodaban los 60',23,W,title=True)+txt(80,689,'Fórmula 1: 1000 hp en la pista',23,W,title=True)
 s+=txt(570,658,'El futuro es eléctrico',23,W,title=True)+txt(570,689,'Bajo el cofre: el V8 por dentro',23,W,title=True)
 s+=rect(80,710,942,62,W,3)+asset('logo','isotipo',89,712,58).replace('fill="#FFFFFF"',f'fill="{N}"')
 s+=txt(166,735,'REVISTA CON REALIDAD AUMENTADA',23,N,title=True)+txt(166,758,'Escanea las páginas con la app',19,N,500)
 s+=txt(550,790,'Universidad La Salle Bajío · Realidad Aumentada',12,W,500,anchor='middle')
 return page(s)

def phone(name,x,y,w=70,source=None):
 h=w*20/9
 data=base64.b64encode((source or ROOT/'Docs/Bocetos/png'/f'{name}.png').read_bytes()).decode()
 return rect(x-4,y-4,w+8,h+8,N,10)+f'<image x="{x}" y="{y}" width="{w}" height="{h}" xlink:href="data:image/png;base64,{data}"/>'+rect(x+w*.35,y+3,w*.3,3,N,2)

def app_previews():
 # Miniaturas propias de la revista; los bocetos de la entrega anterior se conservan.
 import generar as ui
 previews={}
 # Actualiza también los textos dentro de las miniaturas de la guía.
 source=ET.fromstring(ui.svg(1080,2400,ui.screen_menu()))
 replacements={'3/5':'3/10','Autos descubiertos':'Modelos descubiertos',
               '5 páginas. Un mundo por descubrir.':'10 páginas. Un mundo por descubrir.'}
 for node in source.iter():
  if node.tag.endswith('text') and node.text in replacements:node.text=replacements[node.text]
  if node.tag.endswith('rect') and node.get('y')=='1033' and node.get('fill')==A:node.set('width',str(968*3/10))
 previews['menu']=ET.tostring(source,encoding='unicode')
 source=ET.fromstring((ROOT/'Docs/Bocetos/pantallas/03-camara-buscando.svg').read_text())
 for parent in source.iter():
  for node in list(parent):
   if node.tag.endswith('circle') and node.get('cy')=='2242':parent.remove(node)
   elif node.tag.endswith('text') and node.text=='3 de 5 páginas descubiertas':node.text='3 de 10 páginas descubiertas'
 for i in range(10):
  ET.SubElement(source,'{http://www.w3.org/2000/svg}circle',{'cx':str(198+i*76),'cy':'2242','r':'18','fill':A if i<3 else GR})
 previews['03-camara-buscando']=ET.tostring(source,encoding='unicode')
 s=ui.rect(0,0,1080,2400,W)+ui.header('Galería 3D')+ui.title(56,362,'TU COLECCIÓN',94)
 s+=ui.text(56,437,'Diez modelos, diez páginas para explorar.',40,GR)
 s+=ui.text(56,523,'3/10 modelos descubiertos',38,M,600)+ui.progress(56,561,968,.3,B,H)
 for i,m in enumerate(META):
  x=56+(i%2)*500;y=610+(i//2)*328;unlocked=i<3
  drawing=ui.CARS[m['asset']]
  if not unlocked:drawing=re.sub(r'#[0-9a-fA-F]{6}','#8799B4',drawing)
  s+=ui.rect(x,y,468,308,H,32)+ui.text(x+22,y+40,f'{i+1:02}',32,GR,600)
  s+=ui.group('miniatura-'+m['nombre'],drawing,f'translate({x+45} {y+18}) scale(.315)')
  s+=ui.text(x+22,y+247,m['modelo_nombre'],40,M,700,True,True)
  s+=ui.text(x+22,y+283,('' if unlocked else 'Escanea ')+m['seccion'],32,GR,500)
  s+=ui.placed_icon('check' if unlocked else 'candado',x+390,y+15,48,M)
 s+=ui.text(56,2295,'Escanea nuevas páginas para descubrir.',36,GR)+ui.home_indicator()
 previews['06-galeria']=ui.svg(1080,2400,s)
 source=ET.fromstring((ROOT/'Docs/Bocetos/pantallas/08-examen.svg').read_text())
 for node in source.iter():
  if node.tag.endswith('text'):
   if node.text=='PREGUNTA 3 DE 8': node.text='PREGUNTA 3 DE 15'
   elif node.text=='3/8': node.text='3/15'
  elif node.tag.endswith('rect') and node.get('y')=='402' and node.get('fill')==B:
   node.set('width',str(968*3/15))
 previews['08-examen']=ET.tostring(source,encoding='unicode')
 s=ui.rect(0,0,1080,2400,W)+ui.header('Logros')+ui.title(56,357,'CADA HALLAZGO CUENTA',78)
 s+=ui.rect(56,424,968,310,M,40)+ui.text(96,496,'TUS PUNTOS',34,W,600)+ui.title(96,625,'120',120,W)+ui.cuts(805,492,.58)
 s+=ui.text(96,688,'Modelos descubiertos: 3/10',36,W,500)
 for i,(name,label_) in enumerate(ACHIEVEMENTS):
  x=56+(i%2)*496;y=790+(i//2)*356
  s+=ui.rect(x,y,472,324,H,32)+ui.placed_badge(name,x+146,y+20,180,name=='claxon')
  s+=ui.text(x+236,y+263,label_,46,M,700,True,True,anchor='middle')
  if name=='coleccionista':s+=ui.text(x+236,y+303,'Escanea las 10 páginas',32,GR,anchor='middle')
  if name=='curioso':s+=ui.text(x+236,y+303,'Lee las 10 fichas',32,GR,anchor='middle')
 s+=ui.title(56,1930,'CÓMO GANAR PUNTOS',56)
 for y,pts,label_ in [(2020,'+20','Página nueva'),(2100,'+10','Interacción nueva'),(2180,'+50','Aprobar con 12/15')]:
  s+=ui.text(56,y,pts,42,B,600)+ui.text(218,y,label_,40,T)
 previews['10-logros']=ui.svg(1080,2400,s+ui.home_indicator())
 for name,source in previews.items():
  (OUT/'app'/f'{name}.svg').write_text(source)
  (OUT/'app'/f'{name}.png').write_bytes(render(source))

def instructions():
 s=header(2,'Guía de uso')+txt(52,145,'DALE VIDA A LA REVISTA',63,N,title=True)
 s+=txt(54,179,'Escanea los diez marcadores de las páginas 4 a 13. Necesitas la app en Android y esta revista impresa.',16,GR)
 steps=[
 ('bienvenida','Instala y abre','Instala la app AutoMundo AR en tu celular, ábrela y escribe tu nombre: la app te saluda con él.'),
 ('menu','Escanea la revista','En el menú principal, toca «Escanear revista».'),
 ('03-camara-buscando','Encuadra la imagen','Apunta a una imagen con sello AR: página plana, buena luz y a 20–40 cm. No la tapes con los dedos.'),
 ('04-camara-modelo','Explora el modelo','Aparece el modelo 3D. R rota, Z hace zoom, C cambia el color y S enciende el sonido. Su botón especial activa la acción indicada en esta revista.'),
 ('coleccion','Suma puntos','Gana +20 por cada página nueva y +10 por cada interacción nueva. Desbloquea los 6 logros.'),
 ('08-examen','Haz el Examen AR','Responde 15 preguntas con la revista. Con 12/15 ganas el logro Piloto y +50 pts.'),
 ]
 # Tres columnas y dos filas: seis pasos con sus capturas y texto a la derecha.
 for i,(screen,title_,copy) in enumerate(steps):
  col=i%3;row=i//3;x=52+col*340;y=212+row*251
  s+=line(x,y+232,x+316,y+232,H,1.5)
  s+=circle(x+16,y+18,16,A)+txt(x+16,y+24,str(i+1),18,N,700,anchor='middle')
  s+=txt(x+44,y+25,title_,25,N,title=True)
  if screen=='coleccion':
   s+=phone('06-galeria',x+4,y+64,50,source=OUT/'app/06-galeria.png')+phone('10-logros',x+66,y+64,50,source=OUT/'app/10-logros.png')
   s+=txt(x+29,y+193,'GALERÍA',10,GR,600,anchor='middle')+txt(x+91,y+193,'LOGROS',10,GR,600,anchor='middle')
   s+=block(x+134,y+65,copy,182,14.5,T,leading=19,max_lines=8)
  else:
   preview=OUT/'app'/f'{screen}.png'
   s+=phone(screen,x+4,y+51,76,source=preview if preview.exists() else None)
   s+=block(x+102,y+65,copy,214,14.5,T,leading=19,max_lines=8)
 s+=rect(52,716,996,40,H,3)+asset('iconos','ic_info',62,724,24).replace('#FFFFFF',N)
 s+=txt(100,741,'SI NO APARECE EL MODELO',18,N,title=True)
 s+=txt(335,741,'Busca más luz, evita reflejos, aleja o acerca el teléfono y deja la imagen completa a la vista.',14,N)
 s+=footer(2,'Empieza aquí')
 return page(s)

EDITOR='AutoMundo AR nace de una idea sencilla: una revista también puede ser una puerta de entrada al mundo de los autos. En estas páginas reunimos deportivos, clásicos, monoplazas, eléctricos y un motor V8 para descubrir qué hace especial a cada uno.\nCada página temática esconde un modelo 3D. Para encontrarlo, abre la app en tu celular, elige «Escanear revista» y apunta a la ilustración señalada. El papel se convierte en escenario: puedes girar el modelo, acercarte, cambiar su color y probar su acción especial.\nLee a tu ritmo, compara las fichas y vuelve a mirar lo que te dé curiosidad. Cada descubrimiento suma puntos y te acerca a nuevas insignias. Al final, el Examen AR te invita a poner a prueba lo aprendido con la revista en la mano. Bienvenido: aquí empieza el recorrido.'

def intro():
 s=header(3,'Carta del editor + sumario')+txt(52,148,'EL PAPEL ES SOLO EL PUNTO DE PARTIDA.',62,N,title=True)
 s+=rect(52,175,6,20,A)+txt(76,190,'BIENVENIDO A AUTOMUNDO AR',13,N,700,spacing=1.1)
 # Carta corrida en dos columnas y sumario en la tercera.
 rows=wrap(EDITOR,316,16);split=math.ceil(len(rows)/2)
 for col,lines in enumerate([rows[:split],rows[split:]]):
  s+=''.join(txt(52+col*340,238+i*23,row,16,T) for i,row in enumerate(lines))
 s+=line(52,477,708,477,H,1.5)+txt(52,511,'TU RECORRIDO TIENE PREMIO',25,N,title=True)
 for i,(badge_name,title_) in enumerate(ACHIEVEMENTS):
  x=65+i*109;y=537
  suffix='_gris' if badge_name=='claxon' else ''
  s+=asset('insignias','ins_'+badge_name+suffix,x,y,80)+txt(x+40,y+103,title_,12.5,N,600,anchor='middle')
 s+=txt(52,695,'Universidad La Salle Bajío · Realidad Aumentada · 2026',14,GR)
 s+=txt(52,726,'EL EQUIPO EDITORIAL',20,N,title=True)+line(52,735,708,735,N,1)
 s+=txt(52,756,'Fidel Reynoso · Pablo Luna · Carlos Reynoso',14,T)
 s+=txt(732,190,'EN ESTE NÚMERO',29,N,title=True)
 for i,m in enumerate(META):
  y=214+i*96
  s+=rect(732,y,316,92,H,2)+car(m['asset'],734,y+24,112)
  s+=txt(746,y+24,m['seccion'].upper(),21,N,title=True)+txt(1034,y+29,f"{m['pagina']:02}",29,N,title=True,anchor='end')
  short=['La curva perfecta','La memoria del cromo','Una vuelta al límite','Energía en movimiento','Seis piezas, un motor'][i]
  s+=block(862,y+51,short,172,14,GR,leading=18,max_lines=2)
  s+=txt(862,y+82,'ILUSTRACIÓN + MODELO 3D',9,N,600)
 s+=rect(732,707,316,49,N,2)+txt(746,725,'10 PÁGINAS. 10 DESCUBRIMIENTOS.',20,W,title=True)+block(746,740,'Coleccionista: Escanea las 10 páginas. Curioso: Lee la ficha de los 10 modelos.',288,11.5,W,leading=13,max_lines=2)
 s+=footer(3,'La Salle Bajío · RA · 2026')
 return page(s)

def app_box(m,x,y,w=244,h=191):
 s=rect(x,y,w,h,N,2)+txt(x+16,y+24,'EN LA APP',12,A,700,spacing=1.2)+txt(x+16,y+51,m['modelo_nombre'],26,W,title=True)
 for i,d in enumerate(m['datos']): s+=txt(x+16,y+78+i*24,d,16,W,600)
 s+=line(x+16,y+140,x+w-16,y+140,L,1)+txt(x+16,y+164,'ACCIÓN',9,H,600,spacing=.8)+txt(x+69,y+165,m['accion'],15,A,600)
 return s

def pdf_from_pages(pngs,path_,width_pt=792,height_pt=612):
 doc=fitz.open()
 for png in pngs:
  pg=doc.new_page(width=width_pt,height=height_pt)
  pg.insert_image(pg.rect,filename=str(png))
  # Texto editorial accesible y seleccionable, sin alterar la composición SVG.
  pg.insert_font(fontname='Barlow',fontfile=str(FONT/'Barlow-Regular.ttf'))
  pg.insert_font(fontname='Display',fontfile=str(FONT/'BarlowCondensed-BoldItalic.ttf'))
  tree=ET.fromstring((OUT/'paginas'/f'{Path(png).stem}.svg').read_text())
  for node in tree.findall('{http://www.w3.org/2000/svg}text'):
   text=''.join(node.itertext())
   if not text: continue
   x=float(node.get('x','0'))*width_pt/PW;y=float(node.get('y','0'))*height_pt/PH
   size=float(node.get('font-size','14'))*width_pt/PW
   fontname='Display' if node.get('font-family')=='Barlow Condensed' else 'Barlow'
   fontfile=FONT/('BarlowCondensed-BoldItalic.ttf' if fontname=='Display' else 'Barlow-Regular.ttf')
   length=fitz.Font(fontfile=str(fontfile)).text_length(text,fontsize=size)
   anchor=node.get('text-anchor','start')
   if anchor=='end':x-=length
   elif anchor=='middle':x-=length/2
   pg.insert_text((x,y),text,fontname=fontname,fontsize=size,render_mode=3)

 doc.set_metadata({'title':'AutoMundo AR · Revista Núm. 1 · 10 experiencias AR','author':'Fidel Reynoso · Pablo Luna · Carlos Reynoso','subject':'Universidad La Salle Bajío · Realidad Aumentada · Noviembre 2026','keywords':'AutoMundo AR, revista, targets, Vuforia'})
 doc.subset_fonts();doc.save(path_,garbage=4,deflate=True);doc.close()

def export_targets():
 for m,build in zip(META,TARGET_BUILDERS):
  s=build()
  TARGETS[m['nombre']]=s
  source=svg(1200,800,s)
  (OUT/'targets'/f"{m['nombre']}.svg").write_text(source)
  im=Image.open(io.BytesIO(render(source,1800))).convert('RGB')
  im.save(OUT/'targets'/f"{m['nombre']}.jpg",quality=92,subsampling=0,dpi=(254,254))
  assert (OUT/'targets'/f"{m['nombre']}.jpg").stat().st_size<2_000_000

def write_target_manifest():
 (OUT/'targets/targets.json').write_text(json.dumps([{k:m[k] for k in ('nombre','modelo','pagina','ancho_m','activo')} for m in META],ensure_ascii=False,indent=2)+'\n')

def load_targets():
 for m in META:
  TARGETS[m['nombre']]=inner(OUT/'targets'/f"{m['nombre']}.svg")

def print_sheets():
 # Carta horizontal. Todas las anotaciones y el sello quedan fuera del target.
 doc=fitz.open()
 for m in META:
  source=svg(1200,800,TARGETS[m['nombre']]);image_png=render(source,round(18/2.54*300))
  p=doc.new_page(width=792,height=612)
  width=18/2.54*72;height=width*2/3;x=(792-width)/2;y=140
  p.insert_image(fitz.Rect(x,y,x+width,y+height),stream=image_png,keep_proportion=False)
  p.draw_rect(fitz.Rect(x-.8,y-.8,x+width+.8,y+height+.8),color=(7/255,27/255,63/255),width=.8)
  p.insert_font(fontname='Barlow',fontfile=str(FONT/'Barlow-Regular.ttf'))
  p.insert_font(fontname='Display',fontfile=str(FONT/'BarlowCondensed-BoldItalic.ttf'))
  p.insert_text((x,70),'AUTOMUNDO AR / TARGET DE PRUEBA',fontname='Display',fontsize=22,color=(7/255,27/255,63/255))
  p.insert_text((x,96),f"{m['seccion']} / modelo: {m['modelo']} / revista: pág. {m['pagina']}",fontname='Barlow',fontsize=12)
  p.insert_text((x,y+height+26),'Ancho de la imagen: 18 cm (0.18 m).',fontname='Barlow',fontsize=12)
  p.insert_text((x,y+height+46),'Imprimir al 100 %, sin ajustar a página. Recortar solo por fuera del marco.',fontname='Barlow',fontsize=10)
  stamp=render(svg(155,43,seal(0,0)),465)
  p.insert_image(fitz.Rect(x+width-111.6,492,x+width,522.96),stream=stamp)
  p.draw_line((x,552),(x+72/2.54*5,552),width=.8)
  p.draw_line((x,548),(x,556),width=.8);p.draw_line((x+72/2.54*5,548),(x+72/2.54*5,556),width=.8)
  p.insert_text((x,574),'Comprobación con regla: esta línea mide 5 cm.',fontname='Barlow',fontsize=10)
 doc.subset_fonts();doc.save(OUT/'targets/hoja_targets.pdf',garbage=4,deflate=True);doc.close()

# El contenido editorial y el LEEME se registran en entrega4.aplicar().

def main():
 ap=argparse.ArgumentParser()
 ap.add_argument('--solo-revista',action='store_true',help='Actualizar páginas, PDF y hoja de pruebas sin regenerar JPG/SVG de targets ni diagnósticos.')
 args=ap.parse_args()
 for d in ['paginas','png','app']:(OUT/d).mkdir(parents=True,exist_ok=True)
 if args.solo_revista: load_targets()
 else:
  for d in ['targets','targets/revision']:(OUT/d).mkdir(parents=True,exist_ok=True)
  export_targets()
 write_target_manifest()
 app_previews()
 pages=[('01-portada',cover()),('02-instrucciones',instructions()),('03-introduccion',intro())]
 names=['04-deportivos','05-clasicos','06-carreras','07-el-futuro','08-bajo-el-cofre','09-llantas','10-frenos','11-suspension','12-transmision','13-turbo']
 pages += [(name,theme(m,i)) for i,(name,m) in enumerate(zip(names,META))]
 pages += [(name,build()) for name,build in EXTRA_PAGES]
 pngs=[]
 for name,source in pages:
  (OUT/'paginas'/f'{name}.svg').write_text(source)
  p=OUT/'png'/f'{name}.png'
  Image.open(io.BytesIO(render(source,3300))).save(p,dpi=(300,300))
  pngs.append(p);print(f'Página lista: {name}',flush=True)
 pdf_from_pages(pngs,OUT/'AutoMundoAR_Revista.pdf')
 readme()
 print_sheets()
 if not args.solo_revista:
  from revisar_targets import revisar
  revisar()
 assert (OUT/'AutoMundoAR_Revista.pdf').stat().st_size<25_000_000
 print(f"Revista: {(OUT/'AutoMundoAR_Revista.pdf').stat().st_size/1e6:.2f} MB",flush=True)

from entrega4 import aplicar
aplicar(globals())

if __name__=='__main__':main()
