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
SECRET_HINTS={
 'claxon':'Hay un secreto escondido en los clásicos.',
 'copa':'La última página también se mira de cerca.',
 'oro':'Una vuelta sin errores brilla en dorado.',
}
ACHIEVEMENTS=[('primera','Primera vuelta'),('coleccionista','Coleccionista'),('curioso','Curioso'),('mecanico','Mecánico'),('piloto','Piloto')]+[(name,'Logro secreto') for name in SECRET_HINTS]
SECRET_META={'nombre':'secreto','modelo':'copa','pagina':18,'ancho_m':0.18,'seccion':'Contraportada','activo':True}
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

def target_metadata():
 # El secreto no cuenta entre los diez temas ni para Coleccionista / Curioso.
 return [*META,SECRET_META]

def target_secret():
 """Meta original: formas grandes reconocibles y detalle irregular por toda la imagen."""
 s=rect(0,0,TW,TH,'#C4D5E7')
 # Tribuna con tres niveles y público: siluetas y vacíos de alturas variadas.
 s+=path('M 0 48 L 384 23 L 452 283 L 0 333 Z',W,N,7)
 for y,end in [(104,397),(188,420),(272,442)]:
  s+=path(f'M 0 {y+28} L {end} {y-7} L {end+7} {y+23} L 0 {y+61} Z',M,N,5)
 for x,y,shirt in [(31,76,R),(94,67,M),(166,62,N),(240,48,R),(328,51,M),
                    (49,164,N),(125,158,R),(208,142,M),(290,140,N),(367,139,R),
                    (23,249,M),(104,238,N),(180,229,R),(268,218,M),(350,211,N),(404,216,R)]:
  s+=circle(x,y,11,N)+path(f'M {x-15} {y+16} L {x-23} {y+37} H {x+24} L {x+13} {y+15} Z',shirt,N,3)
 s+=path('M 0 347 L 1200 321 V 800 H 0 Z','#8D9DAF',N,7)
 # Barrera, escalera y letreros de la pista.
 s+=path('M 0 409 L 1200 380 V 461 L 0 492 Z',H,N,6)
 for x,y in [(26,420),(116,418),(215,414),(324,412),(884,400),(982,399),(1097,396)]:
  s+=path(f'M {x} {y} l 31 -1 l 24 42 l -31 1 Z',M,'none')
 s+=path('M 19 356 H 123 V 333 H 206 V 309 H 297',stroke=N,sw=8)
 s+=label(28,327,'BOX 03',W,N,23)+label(841,473,'PODIO / 01',N,W,23)
 # Tablero de tiempos asimétrico, con indicadores y una curva de telemetría.
 s+=rect(845,27,326,203,N,4,N,7)+txt(865,64,'ÚLTIMA VUELTA',26,W,700)
 s+=txt(864,128,'01:18.036',51,A,700,True)+txt(866,163,'P1',24,W,700)+txt(973,163,'+00.000',25,W,600)
 s+=path('M 865 207 L 899 189 L 930 202 L 963 181 L 1004 195 L 1041 182 L 1089 191 L 1148 176',stroke=H,sw=5)
 # Banderola a cuadros en perspectiva: el contorno rompe la repetición.
 s+=path('M 856 275 L 843 448',stroke=N,sw=12)
 flag='M 861 254 L 1172 267 L 1150 352 L 853 333 Z'
 s+=path(flag,W,N,6)
 s+='<defs><clipPath id="bandera-meta"><path d="'+flag+'"/></clipPath></defs><g clip-path="url(#bandera-meta)">'
 for row in range(3):
  for col in range(10):
   if (row+col)%2==0:s+=rect(851+col*33,249+row*34,33,34,N)
 s+='</g>'+path(flag,stroke=N,sw=6)
 # Podio de tres alturas y caras biseladas.
 s+=path('M 184 574 L 390 551 L 454 577 L 454 708 L 184 729 Z',H,N,7)
 s+=path('M 759 595 L 959 573 L 1038 603 V 727 L 759 731 Z',B,N,7)
 s+=path('M 402 478 L 683 453 L 783 491 V 731 H 402 Z',A,N,8)
 s+=path('M 402 478 L 683 453 L 783 491 L 493 518 Z',W,N,6)+path('M 493 518 V 731 M 783 491 L 493 518',stroke=N,sw=6)
 s+=txt(316,675,'2',99,N,700,True,anchor='middle')+txt(628,668,'1',139,N,700,True,anchor='middle')+txt(918,691,'3',83,W,700,True,anchor='middle')
 s+=path('M 217 698 L 257 693 M 359 692 L 409 687 M 820 701 L 861 700 M 971 700 L 1009 699',stroke=N,sw=5)
 # Copa de campeón: asas, cáliz, laurel y placa.
 s+=path('M 508 227 H 446 V 274 Q 446 340 534 344 M 688 227 H 749 V 274 Q 749 340 661 344',stroke=N,sw=19)
 s+=path('M 508 227 H 446 V 274 Q 446 340 534 344 M 688 227 H 749 V 274 Q 749 340 661 344',stroke=A,sw=9)
 s+=path('M 494 195 H 704 L 691 301 Q 685 360 614 380 V 416 H 670 V 448 H 527 V 416 H 583 V 380 Q 512 360 507 301 Z',A,N,9)
 s+=path('M 494 195 H 704 V 218 H 494 Z',W,N,6)
 s+=path('M 553 246 L 566 280 L 602 282 L 574 305 L 583 342 L 553 321 L 522 342 L 532 305 L 505 282 L 541 280 Z',W,N,4)
 s+=path('M 632 248 L 654 270 L 628 297 L 649 309 L 624 333',stroke=N,sw=7)
 s+=rect(537,448,126,27,N,2)+txt(600,468,'AUTOMUNDO',17,W,700,anchor='middle')
 # Confeti y cintas: posiciones fijas, formas y ángulos distintos.
 for x,y,angle,c in [(439,57,18,R),(549,34,-23,N),(705,49,35,A),(785,119,-17,R),
                      (471,144,-31,B),(764,211,24,W),(801,341,-26,R),(1158,421,36,A),
                      (57,542,-20,A),(137,615,28,R),(1098,577,-31,W),(1144,672,17,N),
                      (61,738,32,W),(1070,740,-17,R),(360,390,26,A),(737,108,-36,W)]:
  s+=g(rect(-6,-16,12,32,c,1,N,2),x,y,extra=f'rotate({angle})')
 for d,c in [('M 569 85 l 20 17 l -13 19 l 24 12',R),('M 84 287 l 26 5 l 6 -23',A),
             ('M 1085 519 l 28 9 l -11 25 l 26 10',N),('M 71 673 l 22 -15 l 19 17',W)]:s+=path(d,stroke=c,sw=7)
 # Línea de meta oblicua y rótulos: puntos útiles en las esquinas inferiores.
 s+=path('M 0 758 L 1200 729 V 800 H 0 Z',W,N,7)
 for i in range(15):
  x=i*84;y=758-x*29/1200
  s+=path(f'M {x} {y:.2f} l 42 -1 v 23 l -42 1 Z',N,'none')
  s+=path(f'M {x+42} {y+22:.2f} l 42 -1 v 23 l -42 1 Z',N,'none')
 s+=label(27,45,'META / 18',N,A,28)+label(507,58,'LA ÚLTIMA CURVA',W,N,22)
 s+=label(28,489,'VUELTA 18',W,N,28)+label(947,648,'A / M',N,A,27)
 return s

def export_secret_target():
 source=target_secret();TARGETS['secreto']=source
 source=svg(TW,TH,source)
 (OUT/'targets/secreto.svg').write_text(source)
 im=Image.open(io.BytesIO(render(source,TW))).convert('RGB')
 im.save(OUT/'targets/secreto.jpg',quality=92,subsampling=0,dpi=(254,254))

def header(num,section,dark=False):
 c=W if dark else N
 return txt(MARGIN,64,'AUTOMUNDO AR',13,c,700,spacing=1.1)+txt(RIGHT,64,section.upper(),12,c,600,anchor='end',spacing=1)+line(MARGIN,80,RIGHT,80,c,1)+cuts(518,49,.38)
def footer(num,section,dark=False):
 c=W if dark else N
 return line(MARGIN,772,RIGHT,772,c,1)+txt(MARGIN,795,'NÚM. 1 / DICIEMBRE 2026',10.8,c,500,spacing=.6)+txt(RIGHT-58,795,section.upper(),10.8,c,600,anchor='end')+txt(RIGHT,798,f'{num:02}',23,c,title=True,anchor='end')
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
 s+=txt(78,80,'NÚM. 1 · DICIEMBRE 2026',12,W,600,spacing=1.5)+txt(1022,80,'EDICIÓN IMPRESA + AR',11,W,500,anchor='end')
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
 # Miniaturas vectoriales de la guía, con el menú de la entrega final.
 import generar as ui
 previews={}
 previews['menu']=ui.svg(1080,2400,ui.screen_menu())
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
  x=56+(i%2)*496;y=790+(i//2)*274
  s+=ui.rect(x,y,472,254,H,32)+ui.placed_badge(name,x+161,y+12,150,name in SECRET_HINTS)
  s+=ui.text(x+236,y+209,label_,44,M,700,True,True,anchor='middle')
  if name=='coleccionista':s+=ui.text(x+236,y+242,'Escanea las 10 páginas',32,GR,anchor='middle')
  if name=='curioso':s+=ui.text(x+236,y+242,'Lee las 10 fichas',32,GR,anchor='middle')
 s+=ui.title(56,1930,'CÓMO GANAR PUNTOS',56)
 for y,pts,label_ in [(2020,'+20','Página nueva'),(2100,'+10','Interacción nueva'),(2180,'+50','Aprobar con 12/15')]:
  s+=ui.text(56,y,pts,42,B,600)+ui.text(218,y,label_,40,T)
 previews['10-logros']=ui.svg(1080,2400,s+ui.home_indicator())
 for name,source in previews.items():
  (OUT/'app'/f'{name}.svg').write_text(source)
  (OUT/'app'/f'{name}.png').write_bytes(render(source))

def instructions():
 s=header(2,'Guía de uso')+txt(52,145,'DALE VIDA A LA REVISTA',63,N,title=True)
 s+=txt(54,179,'Necesitas AutoMundo AR en tu iPhone y esta revista impresa. Los diez marcadores están en las páginas 4 a 13.',16,GR)
 s+=txt(74,216,'MENÚ PRINCIPAL',19,N,title=True)
 s+=phone('menu',74,234,218,source=OUT/'app/menu.png')
 s+=txt(183,747,'Boceto de la app · iPhone vertical',12,GR,anchor='middle')
 x=356;w=692
 for y,n,title_ in [(223,'01','LA APP TE CONOCE'),(307,'02','ELIGE CÓMO SEGUIR'),(443,'03','DENTRO DE LA REVISTA'),(541,'04','APUNTA Y EXPLORA')]:
  s+=circle(x+14,y-8,14,A)+txt(x+14,y-3,n,13,N,700,anchor='middle')+txt(x+38,y,title_,25,N,title=True)
 s+=block(x,252,'La primera vez, escribe tu nombre. La app lo guarda y te saluda con él.',w,16,T,leading=21,max_lines=2)
 s+=block(x,337,'Iniciar nueva experiencia borra todo lo guardado y empieza de cero. Continuar sigue donde te quedaste.',w,16,T,leading=21,max_lines=2)
 s+=block(x,391,'También tienes Logros, Configuración, Créditos y Salir en el menú principal.',w,16,T,leading=21,max_lines=2)
 s+=block(x,473,'Elige Escanear revista, Galería 3D, Examen o Cómo usar. Entra desde Iniciar nueva experiencia o Continuar.',w,16,T,leading=21,max_lines=2)
 s+=block(x,571,'Apunta a una página con sello AR. Usa Rotar, Zoom, Color, Sonido, la acción de cada modelo y la ficha (i). Todo se hace con botones, sin gestos.',w,16,T,leading=21,max_lines=3)
 s+=block(x,622,'La revista esconde 3 secretos (easter eggs). Las pistas están en sus páginas.',w,15,N,500,leading=19,max_lines=1)
 s+=rect(x,649,w,105,H,3)+asset('iconos','ic_configuracion',x+14,665,28).replace('#FFFFFF',N)
 s+=txt(x+53,686,'CONFIGURACIÓN, SIEMPRE A MANO',21,N,title=True)
 s+=block(x+16,712,'El engrane de arriba a la derecha abre Configuración en cualquier pantalla: volumen de música, volumen de efectos y música encendida o apagada.',w-32,15,T,leading=18,max_lines=3)
 s+=footer(2,'Empieza aquí')
 return page(s)

EDITOR='AutoMundo AR nace de una idea sencilla: una revista también puede ser una puerta de entrada al mundo de los autos. En estas páginas reunimos deportivos, clásicos, monoplazas, eléctricos y un motor V8 para descubrir qué hace especial a cada uno.\nCada página temática esconde un modelo 3D. Para encontrarlo, abre la revista en la app desde «Continuar» o «Iniciar nueva experiencia» y elige «Escanear revista» y apunta a la ilustración señalada. El papel se convierte en escenario: puedes girar el modelo, acercarte, cambiar su color y probar su acción especial.\nLee a tu ritmo, compara las fichas y vuelve a mirar lo que te dé curiosidad. Cada descubrimiento suma puntos y te acerca a nuevas insignias. Al final, el Examen AR te invita a poner a prueba lo aprendido con la revista en la mano. Bienvenido: aquí empieza el recorrido.'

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
 s+=txt(52,756,'Fidel Reynoso · Juan Pablo Luna · Carlos Reynoso',14,T)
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

def evaluation():
 s=header(14,'Evaluación')+txt(52,145,'PON A PRUEBA LO QUE LEÍSTE',61,N,title=True)
 s+=txt(54,179,'Primero lee, después explora y al final comprueba lo aprendido.',16,GR)
 s+=txt(52,216,'15 PREGUNTAS · 3 FORMAS DE RESPONDER',24,N,title=True)
 s+=block(52,247,'El examen de la app recorre las diez secciones: opción múltiple, toca la pieza y escanea la página.',472,15,T,leading=20,max_lines=3)
 s+=block(52,306,'Cada respuesta se marca en verde o rojo, con una explicación. Al final verás correctas, incorrectas, porcentaje y un mensaje.',472,15,T,leading=20,max_lines=3)
 s+=rect(52,367,472,29,N,2)+txt(64,387,'ACIERTOS / PORCENTAJE',11.5,W,600)+txt(260,387,'MENSAJE EN LA APP',11.5,W,600)
 results=[('15 de 15 · 100 %','¡Vuelta perfecta!'),('12 a 14 · 80 a 93 %','¡A toda máquina!'),('9 a 11 · 60 a 73 %','Te faltó poco'),('5 a 8 · 33 a 53 %','Sigue practicando'),('0 a 4 · 0 a 27 %','Vuelve a la revista')]
 y=396
 for i,(score,message) in enumerate(results):
  height=49 if i==0 else 29
  s+=rect(52,y,472,height,'#FFF5CF' if i==0 else H if i%2==0 else PALE)
  s+=txt(64,y+20,score,14,T,500)+txt(260,y+20,message,15,N,600)
  if i==0:
   s+=rect(52,y,4,height,A)+txt(64,y+40,SECRET_HINTS['oro'],13.7,N,500)
  y+=height
 s+=rect(52,569,472,46,A,2)+txt(66,589,'12 DE 15 O MÁS: APROBADO',19,N,title=True)+txt(66,607,'Ganas el logro Piloto y +50 pts, también con 15/15.',14,N,500)
 s+=txt(562,216,'REPASO RÁPIDO',24,N,title=True)
 review=[
  ('Deportivos','Potencia, frenos y chasis trabajan juntos.'),
  ('Clásicos','El diseño conserva rasgos de una época.'),
  ('Carreras','Alerones y piso generan carga aerodinámica.'),
  ('El futuro','La batería almacena energía para el motor.'),
  ('Bajo el cofre','El cigüeñal recibe el movimiento de los pistones.'),
  ('Llantas','La banda transmite fuerzas al pavimento.'),
  ('Frenos','La fricción transforma movimiento en calor.'),
  ('Suspensión','El amortiguador controla las oscilaciones.'),
  ('Transmisión','La caja adapta el par y la velocidad de giro.'),
  ('Turbo','Turbina y compresor comparten un eje.')]
 for i,(section,idea) in enumerate(review):
  y=246+i*36
  s+=txt(562,y+6,f'{i+4:02}',24,B,title=True)+txt(602,y,section.upper(),12.5,N,700)+txt(602,y+18,idea,14,T)
 s+=line(52,628,1048,628,H,1.5)+txt(52,656,'CINCO PREGUNTAS PARA RESOLVER EN PAPEL',23,N,title=True)
 practice=[
  'Además del motor, ¿qué otros dos sistemas ayudan al desempeño de un deportivo?',
  'En la medida 225/45 R18, ¿qué indica el número 225?',
  '¿Qué función cumple el ABS durante el frenado?',
  '¿Qué tarea cumplen los brazos de la suspensión?',
  '¿Para qué sirve el intercooler?']
 for i,question in enumerate(practice):
  y=681+i*17
  s+=txt(52,y,f'{i+1:02}',13,B,700)+txt(80,y,question,14,T)+line(870,y+1,1048,y+1,H,.8)
 s+=txt(52,763,'Respuestas: 1. Frenos y chasis.  2. Ancho en mm.  3. Reduce el bloqueo.  4. Guían el movimiento de las ruedas.  5. Enfría el aire de admisión.',10.7,GR)
 return page(s+footer(14,'Aprende y vuelve a intentar'))

def progress_page():
 s=header(15,'Logros y progreso')+txt(52,145,'TU BITÁCORA',63,N,title=True)
 s+=txt(54,179,'Marca tus descubrimientos en papel y consulta tus puntos y logros en la app.',16,GR)
 for i,(pts,label_) in enumerate([('+20','Por página nueva'),('+10','Por interacción nueva'),('+50','Al aprobar el examen')]):
  x=52+i*340
  s+=rect(x,207,316,83,H,3)+txt(x+18,266,pts,49,N,title=True)+txt(x+119,253,label_,16,N,500)
 s+=txt(52,332,'DIEZ PÁGINAS POR DESCUBRIR',25,N,title=True)
 s+=txt(440,328,'OCHO LOGROS PARA TU COLECCIÓN',25,N,title=True)
 s+=txt(440,348,'Cinco a la vista y tres secretos.',13,GR)
 s+=txt(52,358,'PÁG. / SECCIÓN',11,GR,600)+txt(397,358,'ESCANEADA',10.5,GR,600,anchor='end')
 for i,m in enumerate(META):
  y=372+i*33
  s+=txt(52,y+22,f"{m['pagina']:02}",24,B,title=True)+txt(96,y+21,m['seccion'],16,T,500)
  s+=rect(371,y+5,20,20,'none',2,B,1.4)+line(52,y+31,397,y+31,H,.8)
 conditions=[
  'Escanea tu primera página.',
  'Escanea las 10 páginas.',
  'Lee la ficha de los 10 modelos.',
  'Desarma el motor V8.',
  'Aprueba el examen con 12 de 15.']
 for i,((badge_name,label_),condition) in enumerate(zip(ACHIEVEMENTS[:5],conditions)):
  y=358+i*44
  s+=rect(440,y,608,41,H if i%2==0 else PALE,2)
  s+=asset('insignias','ins_'+badge_name,447,y+1,40)
  s+=txt(500,y+18,label_,18,N,title=True)+txt(500,y+35,condition,13,T)
  s+=rect(1018,y+12,17,17,'none',2,B,1.4)
 s+=txt(440,599,'SECRETOS DEL TALLER',22,N,title=True)+cuts(994,581,.45)
 for i,(name,hint) in enumerate(SECRET_HINTS.items()):
  y=610+i*46
  s+=rect(440,y,608,43,H,2)+asset('insignias','ins_'+name+'_gris',447,y+1,42)
  s+=txt(500,y+18,'Logro secreto',18,N,title=True)+txt(500,y+36,hint,13.7,T)
  s+=rect(1018,y+13,17,17,'none',2,B,1.4)
 s+=txt(52,718,'Cada casilla cuenta una nueva vuelta.',14,GR)
 s+=txt(52,763,'La app guarda en tu teléfono nombre, volumen, páginas, examen y logros; «Iniciar nueva experiencia» lo borra todo.',12.6,T)
 return page(s+footer(15,'Guarda tus descubrimientos'))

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

 credits=json.loads((ROOT/'Docs/creditos.json').read_text())
 doc.set_metadata({'title':'AutoMundo AR · Revista Núm. 1 · 18 páginas · 3 secretos','author':' · '.join(member['nombre'] for member in credits['equipo']),'subject':credits['proyecto']+' · '+credits['escuela'],'keywords':'AutoMundo AR, revista, iPhone, 11 targets, 3 easter eggs, Vuforia'})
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
 (OUT/'targets/targets.json').write_text(json.dumps([{k:m[k] for k in ('nombre','modelo','pagina','ancho_m','activo')} for m in target_metadata()],ensure_ascii=False,indent=2)+'\n')

def load_targets():
 for m in target_metadata():
  TARGETS[m['nombre']]=inner(OUT/'targets'/f"{m['nombre']}.svg")

def print_sheets():
 # Carta horizontal. Todas las anotaciones y el sello quedan fuera del target.
 doc=fitz.open()
 for m in target_metadata():
  source=svg(1200,800,TARGETS[m['nombre']]);image_png=render(source,round(18/2.54*300))
  p=doc.new_page(width=792,height=612)
  width=18/2.54*72;height=width*2/3;x=(792-width)/2;y=140
  p.insert_image(fitz.Rect(x,y,x+width,y+height),stream=image_png,keep_proportion=False)
  p.draw_rect(fitz.Rect(x-.8,y-.8,x+width+.8,y+height+.8),color=(7/255,27/255,63/255),width=.8)
  p.insert_font(fontname='Barlow',fontfile=str(FONT/'Barlow-Regular.ttf'))
  p.insert_font(fontname='Display',fontfile=str(FONT/'BarlowCondensed-BoldItalic.ttf'))
  sheet_title='Target secreto · contraportada' if m['nombre']=='secreto' else 'AUTOMUNDO AR / TARGET DE PRUEBA'
  p.insert_text((x,70),sheet_title,fontname='Display',fontsize=22,color=(7/255,27/255,63/255))
  p.insert_text((x,96),f"{m['seccion']} / modelo: {m['modelo']} / revista: pág. {m['pagina']}",fontname='Barlow',fontsize=12)
  p.insert_text((x,y+height+26),'Ancho de la imagen: 18 cm (0.18 m).',fontname='Barlow',fontsize=12)
  p.insert_text((x,y+height+46),'Imprimir al 100 %, sin ajustar a página. Recortar solo por fuera del marco.',fontname='Barlow',fontsize=10)
  if m['nombre']!='secreto':
   stamp=render(svg(155,43,seal(0,0)),465)
   p.insert_image(fitz.Rect(x+width-111.6,492,x+width,522.96),stream=stamp)
  p.draw_line((x,552),(x+72/2.54*5,552),width=.8)
  p.draw_line((x,548),(x,556),width=.8);p.draw_line((x+72/2.54*5,548),(x+72/2.54*5,556),width=.8)
  p.insert_text((x,574),'Comprobación con regla: esta línea mide 5 cm.',fontname='Barlow',fontsize=10)
 doc.subset_fonts();doc.save(OUT/'targets/hoja_targets.pdf',garbage=4,deflate=True);doc.close()

# El contenido editorial y el LEEME se registran en entrega4.aplicar().

def main():
 ap=argparse.ArgumentParser()
 ap.add_argument('--solo-revista',action='store_true',help='Actualizar páginas, PDF y bocetos de la guía sin escribir en targets/.')
 args=ap.parse_args()
 for d in ['paginas','png','app']:(OUT/d).mkdir(parents=True,exist_ok=True)
 if args.solo_revista: load_targets()
 else:
  for d in ['targets','targets/revision']:(OUT/d).mkdir(parents=True,exist_ok=True)
  export_targets()
 if not args.solo_revista: write_target_manifest()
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
 # Retira únicamente las tres salidas anteriores que cambiaron de número.
 for obsolete in ('14-glosario','15-creditos','16-contraportada'):
  for folder,ext in [('paginas','svg'),('png','png')]:
   (OUT/folder/f'{obsolete}.{ext}').unlink(missing_ok=True)
 readme()
 if not args.solo_revista:
  print_sheets()
  from revisar_targets import revisar
  revisar()
 assert (OUT/'AutoMundoAR_Revista.pdf').stat().st_size<25_000_000
 print(f"Revista: {(OUT/'AutoMundoAR_Revista.pdf').stat().st_size/1e6:.2f} MB",flush=True)

from entrega4 import aplicar
aplicar(globals())

if __name__=='__main__':main()
