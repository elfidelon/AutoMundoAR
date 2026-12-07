#!/usr/bin/env python3
"""AutoMundo AR · arte vectorial original. Ejecutar desde cualquier directorio.
Requiere resvg_py, Pillow y PyMuPDF. No usa red ni arte raster de origen.
"""
from pathlib import Path
import math, re, json, html, io, argparse
import resvg_py
from PIL import Image, ImageDraw
ROOT=Path(__file__).resolve().parents[1]
ART=ROOT/'Arte'; BOC=ROOT/'Docs/Bocetos'; FONT=ART/'fuentes'
N='#071B3F'; M='#0B2A5E'; B='#1F4E9C'; L='#3B6DB8'; H='#E8EEF8'; W='#FFFFFF'; A='#F5C211'; R='#D8352A'; G='#1FA971'; T='#10203F'; GR='#5B6B88'
def path(d,fill='none',stroke=N,sw=10,extra=''):
    return f'<path d="{d}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}" stroke-linecap="round" stroke-linejoin="round" {extra}/>'
def rect(x,y,w,h,fill,rx=0,stroke='none',sw=0): return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{rx}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}"/>'
def circle(x,y,r,fill,stroke='none',sw=0): return f'<circle cx="{x}" cy="{y}" r="{r}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}"/>'
def text(x,y,s,size=40,fill=T,weight=400,cond=False,italic=False,anchor='start',extra=''):
    return f'<text x="{x}" y="{y}" font-family="Barlow Condensed" font-size="{size}" font-weight="{weight}" font-style="{"italic" if italic else "normal"}" fill="{fill}" text-anchor="{anchor}" {extra}>{html.escape(str(s))}</text>' if cond else f'<text x="{x}" y="{y}" font-family="Barlow" font-size="{size}" font-weight="{weight}" fill="{fill}" text-anchor="{anchor}" {extra}>{html.escape(str(s))}</text>'
def lines(x,y,ss,size=40,fill=T,leading=54,weight=400): return ''.join(text(x,y+i*leading,s,size,fill,weight) for i,s in enumerate(ss))
def group(id,s,transform=''): return f'<g id="{id}" transform="{transform}">{s}</g>'
def unique_ids(s):
    seen={}
    def replace(m):
        key=m.group(1);seen[key]=seen.get(key,0)+1
        return f'id="{key}"' if seen[key]==1 else f'id="{key}-{seen[key]}"'
    return re.sub(r'id="([^"]+)"',replace,s)
def svg(w,h,s):
    s=unique_ids(s)
    return f'<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="{w}" height="{h}" viewBox="0 0 {w} {h}">{s}</svg>'
def render(s): return resvg_py.svg_to_bytes(svg_string=s,font_dirs=[str(FONT)],skip_system_fonts=True)
def save_asset(cat,name,w,h,s):
    for ext,base in [('svg',ART/'svg'),('png',ART/'png')]:
        p=base/cat/f'{name}.{ext}'; p.parent.mkdir(parents=True,exist_ok=True)
        p.write_text(svg(w,h,s)) if ext=='svg' else p.write_bytes(render(svg(w,h,s)))
def white(s): return re.sub(r'#[0-9a-fA-F]{6}',W,s)
def cuts(x,y,scale=1,color=A):
    return group('cortes', ''.join(path(f'M {i*84+46} 0 H {i*84+100} L {i*84+54} 132 H {i*84} Z',color,'none') for i in range(3)),f'translate({x} {y}) scale({scale})')
def wheel(x,y,r=91):
    s=circle(x,y,r,N)+circle(x,y,r*.72,H,N,10)+circle(x,y,r*.49,N)
    for angle in range(0,360,72):
        s+=path(f'M {x-9} {y+8} L {x-18} {y-r*.61} L {x+10} {y-r*.61} L {x+15} {y-4} Z',H,'none',extra=f'transform="rotate({angle} {x} {y})"')
    return s+circle(x,y,17,H,N,6)
def cars():
    sport=path('M 92 438 L 113 369 L 181 346 L 297 329 Q 374 236 473 261 L 592 263 Q 658 278 759 328 L 1004 352 Q 1078 368 1105 414 L 1117 471 L 1069 500 L 146 500 L 85 475 Z',R)
    sport+=path('M 318 329 Q 395 278 478 282 L 567 284 L 687 329 Z',N)+path('M 490 284 L 486 330 M 582 292 L 677 329',H,N,7)
    sport+=path('M 125 377 L 286 356 L 721 353 L 983 375 L 1036 395 L 734 375 L 284 378 Z',H,'none')
    sport+=path('M 512 351 L 509 438 L 647 454 L 705 376 M 543 376 H 581',stroke=N,sw=7)
    sport+=path('M 709 400 L 786 391 L 754 445 L 688 445 Z',N)+path('M 1009 392 L 1087 408 L 1074 431 L 1019 421 Z',H)+path('M 103 405 L 148 397 L 140 430 H 95',A)
    sport+=path('M 148 487 H 1057 L 1035 510 H 161 Z',N)+wheel(281,486)+wheel(925,486)
    classic=path('M 91 380 L 123 350 L 297 337 L 380 240 L 634 240 L 758 333 L 1047 346 L 1101 376 L 1103 470 L 1054 491 H 136 L 91 461 Z','#8AB9DB')
    classic+=path('M 326 337 L 402 263 H 500 V 337 Z',N)+path('M 520 263 H 619 L 710 337 H 520 Z',N)
    classic+=path('M 376 241 H 638 L 650 255 H 383 Z',H,'none')+path('M 111 365 H 1077 M 120 446 H 1075',H,N,8)
    classic+=path('M 506 351 V 444 M 537 371 H 576',stroke=N,sw=7)+circle(1070,393,21,H,N,6)+rect(96,373,26,35,R,4,N,6)
    classic+=rect(76,453,1050,29,H,8,N,8)+wheel(272,484,87)+wheel(920,484,87)
    classic+=path('M 378 342 L 439 340',H,N,8)+path('M 712 342 L 770 342',H,N,8)
    ev=path('M 92 409 L 130 357 L 264 331 L 370 239 Q 400 218 455 218 H 640 Q 678 220 710 254 L 788 330 L 1020 363 L 1098 411 L 1111 465 L 1060 495 H 142 L 91 469 Z',W)
    ev+=path('M 300 333 L 396 250 H 462 L 466 333 Z',N)+path('M 490 248 H 632 Q 656 249 677 272 L 733 333 H 490 Z',N)
    ev+=path('M 145 381 H 303 L 728 359 L 1001 389',stroke=H,sw=14)+path('M 480 352 L 478 450 M 752 351 L 765 450 M 509 372 H 551 M 676 372 H 716',stroke=N,sw=6)
    ev+=path('M 156 467 H 1042 L 1023 495 H 160 Z',G)+path('M 1012 385 L 1083 413 L 1065 428 L 1019 414 Z',G)+path('M 107 403 L 166 386',stroke=R,sw=12)
    ev+=circle(209,386,17,G)+wheel(282,486)+wheel(922,486)
    # F1: wheelbase, open cockpit, rear wing at left, tapered nose/front wing at right.
    f1=path('M 148 283 H 185 V 419 H 148 Z',A)+path('M 95 266 H 275 V 295 H 95 Z',A)+path('M 104 307 H 270 V 328 H 104 Z',N)
    f1+=path('M 184 443 L 258 380 L 390 369 L 438 304 L 527 298 L 582 363 L 694 386 L 961 422 L 1052 457 L 1011 487 H 217 Z',A)
    f1+=path('M 388 369 L 434 316 H 504 L 550 365 Z',N)+path('M 545 368 Q 540 313 590 314 Q 642 314 653 376',stroke=N,sw=17)
    f1+=path('M 278 415 H 519 L 647 451 L 526 481 H 255 Z',N)+path('M 569 390 L 709 411 L 695 454 L 604 442 Z',A)
    f1+=path('M 736 440 L 977 445 L 958 466 H 746 Z',H,'none')+path('M 947 456 H 1130 V 484 H 947 Z',A)
    f1+=path('M 760 446 L 884 404 M 758 459 L 891 486 M 277 430 L 216 390',stroke=H,sw=10)
    f1+=circle(241,466,88,N)+circle(924,466,88,N)
    f1+=circle(241,466,69,'none',GR,5)+circle(924,466,69,'none',GR,5)
    f1+=circle(241,466,42,H,N,7)+circle(924,466,42,H,N,7)+circle(241,466,20,N)+circle(924,466,20,N)
    f1+=text(339,456,'08',53,W,700,True,True)
    # Vista frontal: bancadas a 90°, cuatro escapes por lado y transmisión central.
    v8=path('M 392 364 H 808 L 774 540 H 426 Z',GR)
    v8+=path('M 470 534 H 730 L 754 586 L 718 614 H 482 L 446 586 Z',H)
    v8+=path('M 480 583 H 720',stroke=GR,sw=8)+circle(703,598,7,N)
    for mirror in [False,True]:
        bank=''
        for i in range(4):
            x=326+i*43; y=224+i*46; outer=214+i*29
            d=f'M {x} {y} C {x-72} {y+20} {outer-15} {y+64} {outer} {y+108} L {outer+52} 486'
            bank+=path(d,stroke=N,sw=30)+path(d,stroke=H,sw=16)
        bank+=path('M 265 486 H 359 L 380 527 H 313 Z',GR)
        bank+=path('M 286 182 L 386 130 L 575 334 L 481 406 Z',H)
        bank+=path('M 310 168 L 387 128 L 554 310 Q 564 323 550 336 L 491 378 Z',R)
        bank+=path('M 342 179 L 495 345 M 366 164 L 521 332',stroke='#A72720',sw=7)
        for x,y in [(329,179),(391,158),(489,350),(536,320)]:bank+=circle(x,y,5,H)
        bank+=circle(394,236,19,N,H,5)
        v8+=group('bancada-derecha' if mirror else 'bancada-izquierda',bank,'translate(1200 0) scale(-1 1)' if mirror else '')
    v8+=path('M 530 312 L 556 220 H 644 L 670 312 L 632 366 H 568 Z',H)
    v8+=path('M 571 243 L 553 307 M 600 240 V 314 M 629 243 L 647 307',stroke=GR,sw=9)
    v8+=rect(566,160,68,70,GR,10,N,8)
    v8+=f'<ellipse cx="600" cy="161" rx="108" ry="34" fill="{H}" stroke="{N}" stroke-width="10"/>'
    v8+=path('M 500 160 V 188 Q 600 228 700 188 V 160',H,N,8)
    v8+=f'<ellipse cx="600" cy="155" rx="108" ry="31" fill="{R}" stroke="{N}" stroke-width="10"/>'+circle(600,154,8,H)
    # Banda continua alrededor de las poleas, delante del bloque y debajo de la V.
    v8+=path('M 475 385 L 573 326 Q 600 310 627 326 L 725 385 Q 741 406 724 431 L 649 523 Q 600 562 551 523 L 476 431 Q 459 406 475 385 Z',N,N,8)
    v8+=path('M 493 398 L 589 343 Q 600 336 611 343 L 707 398 Q 717 407 706 420 L 635 506 Q 600 537 565 506 L 494 420 Q 483 407 493 398 Z',GR,'none')
    for x,y,r in [(500,406,32),(700,406,32),(600,351,30),(600,480,61)]:
        v8+=circle(x,y,r,H,N,9)+circle(x,y,r*.57,GR,N,5)+circle(x,y,8,N)
    for a in range(0,360,90):
        v8+=path('M 600 447 V 458',stroke=N,sw=8,extra=f'transform="rotate({a} 600 480)"')
    tire=circle(600,350,265,N)+circle(600,350,216,GR,N,10)+circle(600,350,177,H,N,10)+circle(600,350,145,N)
    for a in range(0,360,72):
        tire+=path('M 582 372 L 552 199 L 605 175 L 630 327 Z',H,N,10,extra=f'transform="rotate({a} 600 350)"')
    tire+=circle(600,350,49,H,N,10)
    for a in range(0,360,72):
        x=600+31*math.cos(math.radians(a)); y=350+31*math.sin(math.radians(a)); tire+=circle(x,y,6,N)
    for a in range(0,360,15): tire+=path('M 583 102 L 611 92',stroke=H,sw=5,extra=f'transform="rotate({a} 600 350)"')
    return dict(auto_deportivo=sport,auto_clasico=classic,auto_f1=f1,auto_electrico=ev,motor_v8=v8,llanta=tire)
CARS=cars()

def gear(x,y,r,teeth,fill,phase=0):
    """Engrane frontal: paso uniforme y dientes planos, todo con contorno de 10 px."""
    points=[]
    for tooth in range(teeth):
        for offset,ratio in [(-.5,.86),(-.32,.86),(-.21,1.08),(.21,1.08),(.32,.86)]:
            a=math.radians(phase+(tooth+offset)*360/teeth)
            points.append(f'{x+r*ratio*math.cos(a):.3f} {y+r*ratio*math.sin(a):.3f}')
    return path('M '+' L '.join(points)+' Z',fill)

def mechanical_cars():
    """Galería del encargo 7. Mismo lienzo, paleta y trazo que llanta."""
    # Disco ventilado: canales entre sus dos caras, ranuras, dos pastillas y pinza.
    brake=circle(566,350,250,GR,N,10)+circle(566,350,230,H,N,10)
    for a in range(0,360,15):
        brake+=path('M 558 110 L 579 111',stroke=N,extra=f'transform="rotate({a} 566 350)"')
    brake+=circle(566,350,213,H,N,10)
    for a in range(0,360,45):
        brake+=path('M 614 172 L 654 201 M 619 215 L 639 228',stroke=GR,extra=f'transform="rotate({a} 566 350)"')
    brake+=circle(566,350,111,B,N,10)+circle(566,350,62,H,N,10)
    for a in range(0,360,72):
        x=566+86*math.cos(math.radians(a));y=350+86*math.sin(math.radians(a))
        brake+=circle(x,y,12,N)
    brake+=circle(566,350,30,N)
    brake+=path('M 754 206 L 797 229 L 827 294 L 818 426 L 781 479 L 741 459 L 756 394 L 759 286 Z',B)
    brake+=path('M 718 221 L 750 211 L 770 258 L 764 320 L 734 320 Z',N)
    brake+=path('M 733 380 L 763 380 L 761 439 L 741 471 L 713 452 Z',N)
    brake+=path('M 760 184 L 823 204 L 857 264 L 852 422 L 816 493 L 756 507 L 719 478 L 736 430 L 782 415 L 790 281 L 741 265 L 720 218 Z',A)
    brake+=path('M 815 247 L 828 276 L 823 413 L 802 455',stroke=H)
    brake+=circle(785,231,10,N)+circle(779,470,10,N)
    brake+=path('M 820 195 V 151 Q 820 133 802 133 H 750',stroke=N)

    # Amortiguador dentro del resorte; brazo triangular y sus tres articulaciones.
    suspension=path('M 346 507 L 583 463 L 854 547 L 815 590 L 592 544 L 385 583 Z',B)
    suspension+=path('M 430 527 L 583 502 L 717 546 L 590 521 Z',H)
    for x,y,r in [(361,547,43),(832,563,39),(592,501,35)]:
        suspension+=circle(x,y,r,H,N,10)+circle(x,y,r*.40,N)
    suspension+=rect(588,123,32,215,H,10,N,10)+rect(565,300,78,208,B,22,N,10)
    suspension+=path('M 585 326 V 459',stroke=L)
    suspension+=rect(568,485,73,45,GR,12,N,10)+circle(604,515,21,H,N,10)
    # El tramo posterior azul pasa detrás del vástago y los tramos ámbar por delante.
    for y in range(180,421,60):
        suspension+=path(f'M 493 {y} C 493 {y-31} 715 {y-31} 715 {y}',stroke=N,sw=30)
        suspension+=path(f'M 493 {y} C 493 {y-31} 715 {y-31} 715 {y}',stroke=B)
    for y in range(180,421,60):
        d=f'M 493 {y} C 493 {y+22} 715 {y+38} 715 {y+60}'
        suspension+=path(d,stroke=N,sw=30)+path(d,stroke=A)
    suspension+=rect(474,127,260,32,H,14,N,10)+rect(481,470,246,30,H,12,N,10)
    suspension+=rect(542,96,124,31,B,12,N,10)
    suspension+=circle(563,111,6,H)+circle(645,111,6,H)

    # Tres relaciones acopladas con el mismo paso; ejes y chavetas visibles.
    transmission=''
    centers=[(389,390,145,15,A,0),(623,330,97,10,H,18),(827,383,116,12,B,0)]
    for x,y,r,teeth,col,phase in centers:
        transmission+=path(f'M {x-43} {y-14} L {x-112} {y-83} Q {x-126} {y-97} {x-112} {y-112} Q {x-97} {y-126} {x-83} {y-112} L {x-14} {y-43} Z',GR)
        transmission+=gear(x,y,r,teeth,col,phase)
        transmission+=circle(x,y,r*.67,H,N,10)
        for a in range(0,360,120):
            px=x+r*.46*math.cos(math.radians(a+30));py=y+r*.46*math.sin(math.radians(a+30))
            transmission+=circle(px,py,r*.14,N)
        transmission+=circle(x,y,r*.30,GR,N,10)
        transmission+=path(f'M {x-16} {y-16} L {x+50} {y+50} L {x+76} {y+24} L {x+16} {y-36} Z',H)
        transmission+=circle(x+63,y+37,19,B,N,10)
        transmission+=path(f'M {x+57} {y+31} l 12 12',stroke=H)

    # Dos caracoles unidos por un eje: turbina atrás y compresor en primer plano.
    turbo=path('M 698 223 V 114 H 807 V 266 Z',B)
    turbo+=rect(687,99,132,35,H,8,N,10)
    turbo+=path('M 824 237 C 931 251 978 361 935 452 C 910 505 858 532 798 520 L 726 494 L 746 397 L 819 407 C 850 408 868 383 860 355 C 854 332 826 323 803 333 L 757 351 L 723 271 Z',B)
    turbo+=circle(830,383,95,H,N,10)+circle(830,383,70,N)
    for a in range(0,360,60):
        turbo+=path('M 830 383 Q 845 343 879 348 L 860 386 Z',A,N,10,extra=f'transform="rotate({a} 830 383)"')
    turbo+=circle(830,383,23,H,N,10)
    turbo+=rect(638,326,111,111,GR,20,N,10)+path('M 663 343 V 418 M 692 343 V 418',stroke=H)
    turbo+=path('M 387 232 V 132 H 511 V 238 C 637 218 740 311 735 423 C 730 535 632 605 522 583 C 413 562 348 471 369 373 C 382 315 426 279 485 277 C 549 275 601 318 601 372 C 601 417 570 447 535 443 L 503 417 L 472 466 C 538 518 621 477 631 411 C 644 329 580 271 509 275 L 441 287 Z',H)
    turbo+=rect(374,112,150,35,H,8,N,10)
    turbo+=path('M 413 203 V 160 M 441 204 V 160',stroke=GR)
    # Límite interior del caracol y boca circular del compresor.
    turbo+=path('M 622 291 C 689 336 706 436 645 495 C 608 532 554 545 506 526',stroke=B)
    turbo+=circle(524,401,120,B,N,10)+circle(524,401,94,N)
    for a in range(0,360,60):
        turbo+=path('M 524 401 Q 507 348 549 320 L 562 363 Z',H,N,10,extra=f'transform="rotate({a} 524 401)"')
    turbo+=circle(524,401,29,A,N,10)
    for x,y in [(402,303),(657,342),(670,470),(453,536)]:turbo+=circle(x,y,9,N)
    return dict(freno_disco=brake,suspension=suspension,transmision=transmission,turbo=turbo)

MECHANICAL_CARS=mechanical_cars()
CARS.update(MECHANICAL_CARS)
ICONS={
'nueva':'M 28 111 V 17 H 73 L 100 44 V 66 M 73 17 V 44 H 100 M 47 64 H 65 M 47 84 H 58 M 88 80 V 112 M 72 96 H 104',
'continuar':'M 43 22 L 103 64 L 43 106 Z',
'salir':'M 59 18 H 23 V 110 H 59 M 59 64 H 111 M 91 42 L 113 64 L 91 86',
'musica':'M 49 88 V 30 L 102 18 V 76 M 49 47 L 102 35 M 49 88 C 49 109 19 116 19 98 C 19 84 37 79 49 88 M 102 76 C 102 97 72 104 72 86 C 72 72 90 67 102 76',
'efectos':'M 18 22 H 69 V 106 H 18 Z M 34 42 H 53 M 85 48 Q 98 64 85 80 M 101 34 Q 123 64 101 94',
'huevo':'M 64 15 C 47 15 25 52 25 79 C 25 123 103 123 103 79 C 103 52 81 15 64 15 Z',
'configuracion':'M 53 14 H 75 L 79 29 L 90 35 L 105 31 L 116 50 L 105 61 V 73 L 116 84 L 105 103 L 90 99 L 79 105 L 75 118 H 53 L 49 105 L 38 99 L 23 103 L 12 84 L 23 73 V 61 L 12 50 L 23 31 L 38 35 L 49 29 Z M 83 66 A 19 19 0 1 1 45 66 A 19 19 0 1 1 83 66',
'creditos':'M 20 48 H 108 V 111 H 20 Z M 20 48 L 15 26 L 101 10 L 106 32 Z M 39 22 L 54 42 M 69 16 L 84 36 M 36 69 H 40 M 55 69 H 91 M 36 90 H 40 M 55 90 H 80',
'usuario':'M 84 36 A 20 20 0 1 1 44 36 A 20 20 0 1 1 84 36 M 24 111 V 98 Q 24 72 64 72 Q 104 72 104 98 V 111 Z',
'regresar':'M 76 29 L 41 64 L 76 99 M 43 64 H 105',
'cerrar':'M 33 33 L 95 95 M 95 33 L 33 95',
'escanear':'M 43 20 H 20 V 43 M 85 20 H 108 V 43 M 108 85 V 108 H 85 M 43 108 H 20 V 85 M 35 64 H 93',
'galeria':'M 22 24 H 106 V 104 H 22 Z M 22 80 L 46 54 L 66 74 L 82 61 L 106 86 M 82 44 H 83',
'examen':'M 39 25 H 25 V 111 H 103 V 25 H 89 M 45 17 H 83 V 38 H 45 Z M 43 66 L 52 75 L 72 55 M 43 93 H 84',
'logros':'M 36 20 H 92 V 53 Q 92 83 64 87 Q 36 83 36 53 Z M 36 31 H 18 V 48 Q 18 67 39 67 M 92 31 H 110 V 48 Q 110 67 89 67 M 64 88 V 108 M 43 110 H 85',
'rotar':'M 99 42 A 43 43 0 1 0 106 78 M 100 18 V 45 H 74',
'zoom':'M 86 86 L 111 111 M 49 37 V 69 M 33 53 H 65',
'color':'M 64 15 C 46 42 27 56 27 77 A 37 37 0 0 0 101 77 C 101 56 82 42 64 15 Z M 47 79 Q 47 93 61 94',
'sonido':'M 17 48 H 38 L 66 23 V 105 L 38 80 H 17 Z M 83 43 Q 103 64 83 85 M 96 26 Q 128 64 96 102',
'sonido_off':'M 17 48 H 38 L 66 23 V 105 L 38 80 H 17 Z M 86 49 L 113 79 M 113 49 L 86 79',
'info':'M 64 58 V 90 M 64 37 H 64',
'candado':'M 37 55 V 37 A 27 27 0 0 1 91 37 V 55 M 27 55 H 101 V 110 H 27 Z M 64 78 V 89',
'check':'M 25 65 L 50 90 L 104 35',
'equis':'M 32 32 L 96 96 M 96 32 L 32 96',
'estrella':'M 64 13 L 79 46 L 115 50 L 88 75 L 95 111 L 64 93 L 33 111 L 40 75 L 13 50 L 49 46 Z',
'flecha':'M 22 64 H 104 M 73 31 L 106 64 L 73 97',
'camara':'M 17 37 H 40 L 49 23 H 79 L 88 37 H 111 V 102 H 17 Z',
'reiniciar':'M 27 43 A 43 43 0 1 1 21 82 M 27 18 V 46 H 54',
'puertas':'M 30 109 V 21 H 95 V 109 Z M 43 34 H 82 V 66 H 43 Z M 75 83 H 84',
'claxon':'M 20 50 H 50 L 87 28 V 99 L 50 77 H 20 Z M 38 77 L 46 109 H 63 L 56 81 M 106 40 L 116 32 M 107 64 H 121 M 106 88 L 116 96',
'arrancar':'M 52 22 L 103 64 L 52 106 Z',
'bateria':'M 17 36 H 104 V 98 H 17 Z M 104 53 H 116 V 80 H 104 M 68 47 L 48 70 H 71 L 55 88',
'desarmar':'M 26 109 L 16 99 L 64 51 Q 54 25 78 16 L 76 35 L 91 44 L 108 34 Q 111 61 84 65 Z M 91 78 L 110 89 V 110 L 91 121 L 72 110 V 89 Z',
'llanta':'M 64 42 V 86 M 43 52 L 84 76 M 44 77 L 84 52',
'frenar':'M 80 20 L 104 30 L 113 53 V 83 L 99 105 L 79 105 L 74 88 L 89 78 V 49 L 75 41 Z M 40 30 L 48 38 M 27 59 H 38 M 40 88 L 48 80',
'resorte':'M 37 35 H 91 M 39 94 H 89 M 43 44 C 25 50 103 53 85 61 C 25 65 103 70 85 78 C 25 82 103 86 85 87 M 64 9 V 27 M 54 18 L 64 28 L 74 18 M 64 119 V 102 M 54 111 L 64 101 L 74 111',
'marcha':'M 53 14 H 75 L 79 28 L 90 35 L 104 31 L 115 50 L 105 61 V 73 L 115 84 L 104 103 L 90 99 L 79 106 L 75 118 H 53 L 49 106 L 38 99 L 24 103 L 13 84 L 23 73 V 61 L 13 50 L 24 31 L 38 35 L 49 28 Z',
'aire':'M 103 39 C 82 7 34 15 21 49 C 4 94 52 122 85 101 C 117 81 99 45 74 48 C 53 51 48 75 65 83 M 82 23 L 104 40 L 111 15'
}
def icon(name,color=W):
    s=path(ICONS[name],stroke=color,sw=10)
    if name in ['zoom']: s=circle(53,53,35,'none',color,10)+s
    if name=='info': s=circle(64,64,49,'none',color,10)+s
    if name=='camara': s+=circle(64,69,21,'none',color,10)
    if name=='llanta': s=circle(64,64,49,'none',color,10)+circle(64,64,27,'none',color,10)+s
    if name=='frenar': s=circle(58,64,44,'none',color,10)+circle(58,64,15,'none',color,10)+s
    if name=='marcha': s+=circle(64,66,22,'none',color,10)
    if name=='desarmar': s+=circle(91,100,8,'none',color,6)
    if name=='efectos': s+=circle(43.5,77,13,'none',color,8)
    if name=='huevo': s+=circle(50,49,6,color)+circle(76,73,9,color)+circle(47,91,7,color)
    return s
BADGES=('primera','coleccionista','curioso','mecanico','piloto','claxon','copa','oro')
def badge(kind,muted=False):
    gold='#9AAAC1' if muted else A; navy=GR if muted else N
    s=path('M 256 28 L 439 99 V 263 Q 431 383 256 477 Q 81 383 73 263 V 99 Z',gold,navy,16)
    s+=path('M 256 63 L 405 121 V 260 Q 395 353 256 438 Q 117 353 107 260 V 121 Z','none',navy,6)
    if kind=='coleccionista':
        s+=path('M 150 185 L 250 206 L 250 331 L 150 310 Z',H,navy,12)+path('M 250 206 L 360 185 V 310 L 250 331 Z',H,navy,12)+group('simbolo',icon('check',navy),'translate(202 201) scale(.8)')
    elif kind=='mecanico':
        s+=path('M 178 342 L 158 321 L 272 207 Q 247 149 303 135 L 296 177 L 325 197 L 365 176 Q 367 236 310 243 L 205 353 Z',navy,navy,8)+circle(186,325,10,gold)
    elif kind=='piloto':
        for i in range(4):
            for j in range(3): s+=rect(155+i*48,155+j*45,48,45,navy if (i+j)%2==0 else H)
        s+=path('M 154 147 V 354',stroke=navy,sw=12)
    elif kind=='primera':
        s+=path('M 179 193 L 238 146 H 278 V 310 H 323 V 350 H 191 V 310 H 234 V 201 L 197 226 Z',navy,'none')
    elif kind=='curioso':
        s+=path('M 279 270 L 335 326',stroke=navy,sw=28)
        s+=circle(234,225,65,H,navy,16)
        s+=path('M 200 225 A 34 34 0 0 1 234 191',stroke=navy,sw=10)
    elif kind=='claxon':
        s+=group('simbolo',icon('claxon',navy),'translate(132 140) scale(1.85)')
    elif kind=='copa':
        # Asas abiertas, cáliz y pedestal: legible incluso en miniatura.
        s+=path('M 189 165 H 144 V 204 Q 144 253 205 257 M 323 165 H 368 V 204 Q 368 253 307 257',stroke=navy,sw=16)
        s+=path('M 184 139 H 328 L 317 228 Q 313 270 268 284 V 319 H 310 V 346 H 202 V 319 H 244 V 284 Q 199 270 195 228 Z',navy,navy,8)
        s+=path('M 211 163 H 301 L 295 211 Q 291 239 267 250',stroke=H,sw=12)
    elif kind=='oro':
        # Una gota de pintura y un destello; distinta de copa y bandera.
        s+=path('M 238 132 C 215 172 165 220 165 266 A 79 79 0 0 0 323 266 C 323 222 267 166 238 132 Z',navy,navy,8)
        s+=path('M 194 266 Q 192 301 225 313',stroke=H,sw=13)
        s+=path('M 335 147 L 346 177 L 377 188 L 346 199 L 335 230 L 324 199 L 294 188 L 324 177 Z',H,navy,7)
    else:
        raise ValueError(f'Insignia desconocida: {kind}')
    s+=circle(256,392,12,navy)
    return s
def logo(color=W):
    return text(26,215,'AUTOMUNDO',225,color,700,True,True)+text(1175,215,'AR',118,color,700,True,True)+cuts(1180,40,.48)
def iso():
    return path('M 119 407 L 229 93 H 309 L 415 407 H 329 L 308 337 H 223 L 199 407 Z',W,'none')+path('M 245 273 L 266 193 L 287 273 Z',N,'none')+cuts(317,94,.39)
def save_badges(names):
    for name in names:
        save_asset('insignias','ins_'+name,512,512,badge(name))
        save_asset('insignias','ins_'+name+'_gris',512,512,badge(name,True))
def assets():
    for name in ICONS: save_asset('iconos','ic_'+name,128,128,icon(name))
    for name,s in CARS.items():
        save_asset('autos',name,1200,700,s); save_asset('autos',name+'_silueta',1200,700,white(s))
    save_badges(BADGES)
    save_asset('logo','logo_blanco',1400,300,logo());save_asset('logo','logo_marino',1400,300,logo(M))
    save_asset('logo','isotipo',512,512,iso())
    bg=rect(0,0,1024,1024,N)+cuts(610,80,1.2,M)+cuts(-50,780,1.4,M)
    save_asset('logo','icono_app',1024,1024,bg+group('marca',iso(),'translate(-56 -13) scale(2.1)'))
    save_asset('logo','icono_frente',1024,1024,group('marca',iso(),'translate(-56 -13) scale(2.1)'))
    save_asset('logo','icono_fondo',1024,1024,bg)
    ui={
    'ui_r24':(96,96,rect(0,0,96,96,W,24),[24]*4),
    'ui_r40':(160,160,rect(0,0,160,160,W,40),[40]*4),
    'ui_r40_contorno':(160,160,rect(3,3,154,154,'none',37,W,6),[40]*4),
    'ui_pildora':(128,128,rect(0,0,128,128,W,64),[64]*4),
    'ui_circulo':(256,256,circle(128,128,128,W),None),
    'ui_anillo':(256,256,circle(128,128,121,'none',W,14),None),
    'ui_hoja':(160,160,path('M 0 160 V 56 Q 0 0 56 0 H 104 Q 160 0 160 56 V 160 Z',W,'none'),[56,0,56,56]),
    'ui_sombra':(192,192,'<defs><filter id="sombra" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="10"/></filter></defs>'+rect(24,24,144,144,'#000000',32).replace('/>',' opacity=".30" filter="url(#sombra)"/>'),[56]*4),
    'ui_degradado':(8,256,'<defs><linearGradient id="alfa" x1="0" y1="0" x2="0" y2="1"><stop stop-color="white" stop-opacity="0"/><stop offset="1" stop-color="white"/></linearGradient></defs>'+rect(0,0,8,256,'url(#alfa)'),None),
    'ui_visor':(720,720,path('M 142 16 H 40 Q 16 16 16 40 V 142 M 578 16 H 680 Q 704 16 704 40 V 142 M 704 578 V 680 Q 704 704 680 704 H 578 M 142 704 H 40 Q 16 704 16 680 V 578',stroke=W,sw=14),None),
    'ui_cortes':(300,160,cuts(13,14,1,W),None)}
    borders={}
    for name,(w,h,s,b) in ui.items():
        save_asset('ui',name,w,h,s)
        if b: borders[name]={'left':b[0],'bottom':b[1],'right':b[2],'top':b[3]}
    (ART/'png/ui/bordes.json').write_text(json.dumps({'orden':'Unity Sprite.border: left, bottom, right, top','sprites':borders},indent=2))
    contact(ART/'png/autos',ART/'revision-autos.png',3,400,270)
    contact(ART/'png/iconos',ART/'revision-iconos.png',5,180,190)
    print(f"PARTE A LISTA: {len(list((ART/'png').rglob('*.png')))} PNG en Arte/png/",flush=True)

def save_mechanical_assets():
    """Exportación aislada: no reescribe ningún sprite de entregas anteriores."""
    for name,s in MECHANICAL_CARS.items():
        save_asset('autos',name,1200,700,s)
        save_asset('autos',name+'_silueta',1200,700,white(s))
    for name in ('frenar','resorte','marcha','aire'):
        save_asset('iconos','ic_'+name,128,128,icon(name))
    print('Encargo 7: 4 ilustraciones, 4 siluetas y 4 íconos listos.',flush=True)
def contact(folder,out,cols,cw,ch):
    fs=[p for p in sorted(folder.glob('*.png')) if '_silueta' not in p.stem]
    im=Image.new('RGB',(cols*cw,math.ceil(len(fs)/cols)*ch),H); d=ImageDraw.Draw(im)
    for i,p in enumerate(fs):
        a=Image.open(p); a.thumbnail((cw-24,ch-42)); x=(i%cols)*cw+(cw-a.width)//2;y=(i//cols)*ch+8
        if folder.name=='iconos': d.rounded_rectangle((x-6,y-6,x+a.width+6,y+a.height+6),16,fill=M)
        im.paste(a,(x,y),a);d.text(((i%cols)*cw+12,(i//cols+1)*ch-26),p.stem,fill=N)
    im.save(out)


# ── Bocetos: componentes compartidos, texto editable y geometría original ──
def placed_icon(name,x,y,size=64,color=W): return group('icono-'+name,icon(name,color),f'translate({x} {y}) scale({size/128})')
def placed_car(name,x,y,w=1000,sil=False): return group('ilustracion-'+name,white(CARS[name]) if sil else CARS[name],f'translate({x} {y}) scale({w/1200})')
def placed_badge(name,x,y,size=240,muted=False): return group('insignia-'+name,badge(name,muted),f'translate({x} {y}) scale({size/512})')
def logop(x,y,w=700,color=W): return group('logotipo',logo(color),f'translate({x} {y}) scale({w/1400})')
def rule(y,x=56,w=968,color=H): return path(f'M {x} {y} H {x+w}',stroke=color,sw=2)
def points(n=120,dark=True):
    return group('puntos',rect(800,116,224,84,A,42)+placed_icon('estrella',817,136,43,N)+text(1010,172,f'{n} pts',34,N,600,anchor='end'))
def header(title,dark=False,n=120):
    c=W if dark else M
    return group('barra-superior',rect(56,106,104,104,M if dark else H,52)+placed_icon('regresar',76,126,64,c)+text(192,177,title,64,c,700,True,True)+points(n))
def home_indicator(dark=False,y=2352): return group('indicador-sistema',rect(386,y,308,10,W if dark else N,5))
def title(x,y,s,size=64,color=M): return text(x,y,s,size,color,700,True,True)
def button(y,label,ic=None,primary=False,secondary=False,x=56,w=968,h=176):
    fill=B if primary else H; color=W if primary else M
    s=rect(x,y,w,h,fill,40,B if secondary else 'none',3 if secondary else 0)
    tx=x+48
    if ic: s+=placed_icon(ic,x+40,y+(h-64)/2,64,color);tx=x+136
    s+=text(tx,y+h/2+16,label,46,color,600)
    if not primary: s+=placed_icon('flecha',x+w-94,y+(h-54)/2,54,color)
    return group('boton-'+re.sub('[^a-z]','-',label.lower()),s)
def progress(x,y,w,f,color=A,bg=L): return rect(x,y,w,12,bg,6)+rect(x,y,w*f,12,color,6)
def controls(y=2020,selected=None):
    s=''
    for i,(ic,lbl,letter) in enumerate([('rotar','Rotar','R'),('zoom','Zoom','Z'),('color','Color','C'),('sonido','Sonido','S')]):
        x=136+i*270; sel=ic==selected
        s+=circle(x,y+74,74,A if sel else M,W if not sel else 'none',2)+placed_icon(ic,x-32,y+42,64,N if sel else W)
        s+=text(x,y+200,lbl,34,W,500,anchor='middle')+text(x,y+246,letter,32,A if sel else H,600,anchor='middle')
    return group('controles-modelo',s)
def camera_scene(model=False):
    s=rect(0,0,1080,2400,'#71849B')+path('M 0 470 L 1080 340 V 2100 L 0 2280 Z','#A6B5C6','none')
    s+=path('M 0 1630 L 1080 1490',stroke='#71849B',sw=8)
    book=path('M 0 32 Q 210 -13 430 25 Q 650 -10 882 35 V 613 Q 650 572 430 605 Q 210 568 0 610 Z',W,N,6)
    book+=path('M 430 25 V 605',stroke=GR,sw=4)
    book+=text(34,108,'AUTOMUNDO',68,M,700,True,True)+text(34,163,'POTENCIA EN PAPEL',32,M,600)
    book+=rect(34,200,352,247,M)+placed_car('auto_deportivo',29,219,366)
    book+=lines(34,495,['La ingeniería se mueve.','Descubre lo que hay debajo.'],25,T,37)
    book+=text(470,116,'BAJO EL COFRE',61,M,700,True,True)+placed_car('motor_v8',459,143,390)
    book+=rect(470,431,342,4,M)+lines(470,480,['8 cilindros en V','Toca, explora y aprende.'],27,T,38)+cuts(730,518,.23)
    s+=group('revista-abierta',book,'translate(86 784) rotate(-8 440 300)')
    if model: s+=placed_car('auto_deportivo',-34,700,1160)
    return group('camara-simulada-mesa-y-revista',s)
def camera_chrome(title_='Escanear AR'):
    return group('superposicion-camara',rect(0,0,1080,270,N).replace('/>',' opacity=".94"/>')+header(title_,True))
def camera_panel(y,h):
    return group('panel-camara',rect(0,y,1080,h,N).replace('/>',' opacity=".94"/>'))
def demo_chip():
    return group('simular-pagina-demo',rect(704,294,320,84,H,42)+text(864,349,'Simular página',34,M,600,anchor='middle'))
def info_pill(y=1470):
    return group('modelo-detectado',rect(56,y,968,136,W,40)+text(96,y+83,'Auto deportivo · 450 hp',46,M,600)+placed_icon('info',913,y+32,72,M))
def swatches(y=1600):
    s=rect(206,y,668,128,W,64)
    for i,c in enumerate([R,B,W,N,G]):
        x=282+i*128;s+=circle(x,y+64,39,c,N,3)
        if i==0:s+=circle(x,y+64,49,'none',A,6)+placed_icon('check',x-22,y+42,44,W)
    return group('muestras-color',s)
def screen_inicio():
    s=rect(0,0,1080,2400,M)+path('M 0 1250 L 1080 852 V 1500 L 0 1900 Z',N,'none')+cuts(690,312,1.4)
    s+=logop(70,710,940)+lines(80,1090,['La revista que sale','de la página.'],56,W,72,500)
    s+=placed_car('auto_deportivo',-50,1270,1180)+progress(80,2056,920,.68,A,L)+text(80,2130,'Preparando tu próxima vuelta…',34,H)
    s+=text(540,2270,'Universidad La Salle Bajío',34,W,500,anchor='middle')+home_indicator(True)
    return s
def screen_menu():
    s=rect(0,0,1080,2400,W)+rect(0,0,1080,970,M)+logop(56,116,670)
    s+=circle(970,170,54,L)+placed_icon('configuracion',934,134,72)
    s+=title(56,411,'¡HOLA, FIDEL!',106,W)+text(56,481,'Tu próxima vuelta empieza aquí.',40,H)
    s+=placed_car('auto_deportivo',230,429,820)+cuts(56,628,.55)
    s+=text(56,865,'Páginas descubiertas',40,W,500)+text(1024,865,'3/10',48,W,600,anchor='end')+progress(56,907,968,.3)
    s+=button(1034,'Iniciar nueva experiencia','nueva',True)
    s+=button(1242,'Continuar','continuar')
    for i,(label_,ic) in enumerate([('Logros','logros'),('Configuración','configuracion'),('Créditos','creditos'),('Salir','salir')]):
        x=56+(i%2)*500;y=1482+(i//2)*348
        s+=rect(x,y,468,316,H,40)+placed_icon(ic,x+190,y+46,88,B)
        s+=text(x+234,y+228,label_,46,M,600,anchor='middle')
    s+=text(540,2250,'10 páginas. Un mundo por descubrir.',36,GR,anchor='middle')+home_indicator()
    return s
def screen_camera(found=False,color=False):
    s=camera_scene(found)+camera_chrome()+demo_chip()
    if not found:
        s+=group('visor',path('M 294 574 H 206 Q 180 574 180 600 V 688 M 786 574 H 874 Q 900 574 900 600 V 688 M 900 1160 V 1248 Q 900 1274 874 1274 H 786 M 294 1274 H 206 Q 180 1274 180 1248 V 1160',stroke=W,sw=14))
        s+=camera_panel(1840,560)+placed_icon('escanear',476,1864,128,W)
        s+=lines(540,2050,['Apunta a una página','de la revista'],52,W,64,600).replace('text-anchor="start"','text-anchor="middle"')
        s+=text(540,2180,'Busca buena luz y mantén el celular quieto.',34,H,anchor='middle')
        for i in range(5): s+=circle(388+i*76,2242,18,A if i<3 else GR)
        s+=text(540,2310,'3 de 5 páginas descubiertas',34,W,anchor='middle')
    else:
        s+=group('aviso-descubrimiento',rect(56,410,968,128,A,40)+placed_icon('check',84,444,56,N)+lines(168,459,['+20 pts · Auto deportivo','descubierto'],34,N,44,600))
        s+=camera_panel(1810,590)+info_pill(1650)
        if color: s+=swatches(1506)
        s+=button(1842,'Abrir puertas','puertas',True,h=176)+controls(2030,'color' if color else None)
    return s+home_indicator(True)
def screen_ficha():
    s=camera_scene(True)+camera_chrome()+rect(0,270,1080,2130,N).replace('/>',' opacity=".35"/>')
    sheet=path('M 0 2400 V 1264 Q 0 1208 56 1208 H 1024 Q 1080 1208 1080 1264 V 2400 Z',W,'none')
    sheet+=rect(460,1236,160,10,GR,5)+text(56,1346,'PORTADA · MODELO 01',34,GR,600)+title(56,1440,'AUTO DEPORTIVO',82)
    sheet+=placed_icon('cerrar',930,1280,64,M)
    for x,num,label in [(56,'450','hp'),(390,'3.8','s · 0–100'),(730,'310','km/h')]:
        sheet+=title(x,1588,num,92)+text(x,1652,label,34,GR,500)
    sheet+=rule(1710)+lines(56,1810,['Motor potente y carrocería baja','para pegarse al piso.'],44,T,60)
    sheet+=text(56,1990,'PRUÉBALO EN AR',34,GR,600)+text(56,2056,'Arrastra el modelo para verlo de cada ángulo.',38,T)
    sheet+=button(2180,'Volver al modelo','regresar',True,h=152)+home_indicator()
    return s+group('hoja-informacion',sheet)
def screen_gallery():
    s=rect(0,0,1080,2400,W)+header('Galería 3D')+title(56,362,'TU COLECCIÓN',94)+text(56,437,'Descubre la revista, pieza por pieza.',40,GR)
    s+=text(56,523,'3/5 autos descubiertos',38,M,600)+progress(56,561,968,.6,B,H)
    names=['auto_deportivo','auto_clasico','auto_f1','auto_electrico','motor_v8','llanta']
    labels=['Auto deportivo','Auto clásico','Fórmula 1','Auto eléctrico','Motor V8','Llanta con rin']
    pages=['Portada','Clásicos','Carreras','Escanea El futuro','Escanea Bajo el cofre','Consigue Coleccionista']
    for i,(name,label,page) in enumerate(zip(names,labels,pages)):
        x=56+(i%2)*500;y=632+(i//2)*514;unlocked=i<3
        c=rect(x,y,468,478,H,40)+text(x+28,y+58,f'{i+1:02}',34,GR,600)
        car=CARS[name] if unlocked else re.sub(r'#[0-9a-fA-F]{6}','#8799B4',CARS[name])
        c+=group('miniatura-'+name,car,f'translate({x-10} {y+60}) scale(.407)')
        c+=text(x+28,y+355,label,48,M,700,True,True)+text(x+28,y+420,page,32,GR,500)
        c+=placed_icon('check' if unlocked else 'candado',x+378,y+22,54,M)
        s+=group('tarjeta-'+name,c)
    s+=text(56,2264,'Escanea nuevas páginas para desbloquear.',36,GR)+home_indicator()
    return s
def screen_viewer():
    s=rect(0,0,1080,2400,N)+header('Visor 3D',True)+text(56,372,'PORTADA / 01',34,H,500)+title(56,478,'AUTO DEPORTIVO',100,W)
    s+=path('M 0 1250 H 1080 V 1610 L 0 1890 Z',M,'none')+f'<ellipse cx="540" cy="1298" rx="460" ry="75" fill="{N}"/>'
    s+=placed_car('auto_deportivo',-70,720,1230)+placed_icon('rotar',492,1410,96,H)+lines(540,1590,['Arrastra para girar','Pellizca para zoom'],40,H,58).replace('text-anchor="start"','text-anchor="middle"')
    s+=text(56,1845,'450 hp',52,W,600)+placed_icon('info',952,1787,72,W)+rule(1925,color=L)+controls(2020)+home_indicator(True)
    return s
def ar_exam():
    s=rect(56,480,968,740,'#A6B5C6',40)+path('M 96 1050 L 900 941 L 995 1164 L 148 1184 Z',W,'none')+placed_car('motor_v8',90,610,900)
    s+=rect(88,512,282,66,N,33)+circle(124,545,10,G)+text(150,558,'MODELO AR',32,W,600)
    s+=rect(88,1104,904,80,N,40)+text(540,1158,'Página: Bajo el cofre',34,W,500,anchor='middle')
    return group('ventana-ar',s)
def screen_exam(answer=False):
    s=rect(0,0,1080,2400,W)+header('Examen AR')+title(56,360,'PREGUNTA 3 DE 8',72)+text(1024,360,'3/8',40,GR,600,anchor='end')+progress(56,402,968,3/8,B,H)+ar_exam()
    s+=text(56,1315,'TOCA LA PIEZA',34,GR,600)+lines(56,1410,['Toca el pistón','del motor'],64,M,76,600)
    for i,(letter,label) in enumerate([('A','Biela'),('B','Pistón'),('C','Válvula')]):
        y=1606+i*184; ok=answer and i==1; col=G if ok else H; ink=W if ok else M
        s+=rect(56,y,968,152,col,40)+circle(132,y+76,40,W if ok else M)+text(132,y+90,letter,40,G if ok else W,600,anchor='middle')+text(212,y+93,label,46,ink,600)
        if ok:s+=placed_icon('check',916,y+44,64,W)
    if answer:
        s+=lines(56,2220,['¡Correcto! El pistón sube','y baja en el cilindro.'],36,T,48,500)
        s+=group('boton-siguiente',rect(724,2182,300,112,B,56)+text(874,2252,'Siguiente',40,W,600,anchor='middle'))
    else:s+=text(56,2240,'Observa el modelo y elige una respuesta.',36,GR)
    return s+home_indicator()
def screen_result(passed=True):
    s=rect(0,0,1080,2400,M)+header('Resultado',True,170 if passed else 120)
    s+=title(540,441,'¡A TODA MÁQUINA!' if passed else 'UNA VUELTA MÁS',90,W).replace('text-anchor="start"','text-anchor="middle"')
    s+=text(540,835,'7/8' if passed else '5/8',360,W,700,True,True,anchor='middle')+text(540,925,'respuestas correctas',40,H,anchor='middle')
    s+=placed_badge('piloto',326,1020,428,not passed)
    if passed:
        s+=title(540,1530,'INSIGNIA PILOTO',80,W).replace('text-anchor="start"','text-anchor="middle"')+rect(342,1604,396,104,A,52)+text(540,1676,'+50 pts',60,N,600,anchor='middle')
        s+=text(540,1810,'Ya conoces lo que mueve al mundo.',40,W,anchor='middle')+button(1920,'Ver logros','logros',True)+button(2128,'Volver al menú','regresar',h=152)
    else:
        s+=title(540,1530,'TE FALTÓ POCO',80,W).replace('text-anchor="start"','text-anchor="middle"')+lines(540,1640,['Necesitas 7/8 para ganar Piloto.','Explora los modelos y vuelve a intentarlo.'],40,W,60).replace('text-anchor="start"','text-anchor="middle"')
        s+=button(1920,'Repetir examen','reiniciar',True)+button(2128,'Volver al menú','regresar',h=152)
    return s+home_indicator(True)
def screen_achievements():
    s=rect(0,0,1080,2400,W)+header('Logros')+title(56,357,'CADA HALLAZGO CUENTA',78)
    s+=rect(56,424,968,390,M,40)+text(96,496,'TUS PUNTOS',34,W,600)+title(96,645,'120',144,W)+cuts(805,492,.58)
    s+=text(96,732,'Autos descubiertos',36,W,500)+text(984,732,'3/5',40,W,600,anchor='end')+progress(96,764,888,.6)
    for i,(name,label,desc,desc2) in enumerate([('coleccionista','Coleccionista','Escanea los 5 targets.','Te faltan 2 páginas.'),('mecanico','Mecánico','Desarma el motor V8.','Completado'),('piloto','Piloto','Aprueba el examen con 7/8.','Tu siguiente reto.')]):
        y=884+i*310;muted=i!=1
        s+=placed_badge(name,56,y,234,muted)+text(330,y+75,label,58,M,700,True,True)+text(330,y+137,desc,36,T)+text(330,y+192,desc2,34,GR if muted else M,500)
        s+=placed_icon('candado' if muted else 'check',948,y+49,56,GR if muted else G)+rule(y+272)
    s+=title(56,1915,'CÓMO GANAR PUNTOS',56)
    for y,pts,label in [(2010,'+20','Target nuevo'),(2090,'+10','Interacción nueva'),(2170,'+50','Aprobar el examen')]:
        s+=text(56,y,pts,42,B,600)+text(218,y,label,40,T)
    return s+home_indicator()
SCREENS={
'01-inicio':('Inicio',screen_inicio), '02-menu':('Menú principal',screen_menu),
'03-camara-buscando':('Cámara · buscando',lambda:screen_camera()),'04-camara-modelo':('Cámara · modelo',lambda:screen_camera(True)),
'05-ficha':('Ficha de información',screen_ficha),'06-galeria':('Galería 3D',screen_gallery),'07-visor':('Visor del modelo',screen_viewer),
'08-examen':('Examen AR',lambda:screen_exam()),'09-resultado':('Resultado · aprobado',lambda:screen_result()),'10-logros':('Logros',screen_achievements),
'04b-color':('Color abierto',lambda:screen_camera(True,True)),'08b-respuesta':('Respuesta correcta',lambda:screen_exam(True)),'09b-reprobado':('Resultado · reprobado',lambda:screen_result(False))}
NOTES={
'01-inicio':'Carga de 2 s y transición automática al menú.',
'02-menu':'Las cuatro rutas están a un toque; el progreso se conserva.',
'03-camara-buscando':'Encuadrar una página activa el modelo. «Simular página» es solo de demostración para el avance: permite recorrer el flujo sin imprimir.',
'04-camara-modelo':'Tocar el modelo o el botón abre las puertas; (i) abre la ficha. «Simular página» es solo de demostración para el avance: permite recorrer el flujo sin imprimir.',
'05-ficha':'Hoja sobre la cámara. Cerrar o volver conserva el modelo detectado.',
'06-galeria':'Tocar un auto descubierto abre su visor; los bloqueados indican la página.',
'07-visor':'Arrastrar gira; pellizcar amplía. Color y sonido actúan sobre el modelo; (i) abre su ficha.',
'08-examen':'Modelo AR visible durante la respuesta. Pregunta del documento: «Toca el pistón del motor».',
'09-resultado':'Con 7/8 o más: Piloto y +50 puntos, una sola vez.',
'10-logros':'Consultar progreso y requisitos. Atrás vuelve al menú.',
'04b-color':'Elegir muestra cambia la pintura; tocar Color cierra la tira.',
'08b-respuesta':'Marca y texto confirman el acierto; Siguiente continúa el examen.',
'09b-reprobado':'Menos de 7 aciertos: repetir inicia de nuevo las ocho preguntas.'}
def screens():
    (BOC/'pantallas').mkdir(parents=True,exist_ok=True);(BOC/'png').mkdir(exist_ok=True)
    for name,(label,fn) in SCREENS.items():
        body=group('pantalla-'+name,fn());s=svg(1080,2400,f'<title>{label} · AutoMundo AR</title>'+body)
        (BOC/'pantallas'/f'{name}.svg').write_text(s);(BOC/'png'/f'{name}.png').write_bytes(render(s))
    contact(BOC/'png',BOC/'revision-pantallas.png',5,270,640)
    print('13 pantallas SVG/PNG listas.',flush=True)

def board(name,w,h,s):
    v=svg(w,h,s);(BOC/f'{name}.svg').write_text(v);(BOC/'png'/f'{name}.png').write_bytes(render(v))
def board_heading(title_,subtitle,w=2400):
    return rect(0,0,w,190,M)+title(64,105,title_,76,W)+text(64,162,subtitle,30,H)
def thumbnail(name,x,y,w=190):
    # Incluye geometría vectorial real: no incrusta PNG ni enlaza archivos externos.
    s=SCREENS[name][1](); s=namespace_ids(s,name)
    return group('miniatura-'+name,s,f'translate({x} {y}) scale({w/1080})')
def namespace_ids(s,prefix):
    ids=set(re.findall(r'id="([^"]+)"',s))
    for id_ in ids: s=s.replace(f'id="{id_}"',f'id="{prefix}-{id_}"').replace(f'url(#{id_})',f'url(#{prefix}-{id_})')
    return s
def flow():
    s=rect(0,0,2400,2580,W)+board_heading('DE LA REVISTA AL DESCUBRIMIENTO','Flujo de navegación · cuatro rutas desde el menú · atrás siempre recupera la vista anterior')
    positions={'01-inicio':(70,980),'02-menu':(405,980),'03-camara-buscando':(855,270),'04-camara-modelo':(1305,270),'05-ficha':(1755,270),'06-galeria':(855,850),'07-visor':(1305,850),'08-examen':(855,1430),'09-resultado':(1305,1430),'10-logros':(855,2010)}
    s+='<defs><marker id="flecha-flujo" markerWidth="12" markerHeight="12" refX="10" refY="5" orient="auto"><path d="M 0 0 L 10 5 L 0 10 Z" fill="#1F4E9C"/></marker></defs>'
    def arrow(d,label,x,y):return path(d,stroke=B,sw=5,extra='marker-end="url(#flecha-flujo)"')+text(x,y,label,27,B,500)
    s+=arrow('M 275 1200 H 380','2 s',298,1178)
    for yy,lbl in [(490,'Escanear'),(1070,'Galería'),(1650,'Examen'),(2230,'Logros')]:
        s+=arrow(f'M 610 1200 H 700 V {yy} H 830',lbl,716,yy-20)
    for row,lbl in [(490,'Detecta target'),(1070,'Auto disponible'),(1650,'8 respuestas')]:s+=arrow(f'M 1060 {row} H 1280',lbl,1090,row-24)
    s+=arrow('M 1510 490 H 1730','Información',1538,466)
    s+=arrow('M 1510 1650 H 1600 V 2230 H 1080','Ver logros',1625,2110)
    for name,(x,y) in positions.items():
        s+=text(x,y-27,SCREENS[name][0],32,M,600)+thumbnail(name,x,y,200)
    for name,x,y in [('04b-color',2110,270),('08b-respuesta',1755,1430),('09b-reprobado',2110,1430)]:
        s+=text(x,y-27,SCREENS[name][0],30,M,600)+thumbnail(name,x,y,180)
    s+=arrow('M 1405 730 V 766 H 2200 V 700','Color',1830,808)
    s+=text(1755,1322,'Estados alternos de Examen / Resultado',30,GR,500)
    s+=lines(1280,2350,['Volver: botón superior y gesto de Android.','La ficha se cierra sobre la misma cámara.','Aprobado: 7/8; reprobado: repetir examen.'],32,T,48)
    board('flujo-navegacion',2400,2580,s)
def visual_system():
    s=rect(0,0,2400,1800,W)+board_heading('UN LENGUAJE DE AUTOMOVILISMO','Sistema visual · Barlow + Barlow Condensed · plano, preciso y legible')
    s+=title(64,295,'COLOR CON FUNCIÓN',52)
    palette=[('Marino',M,'Fondos'),('Nocturno',N,'Profundidad'),('Azul',B,'Acción'),('Azul claro',L,'Apoyo'),('Hielo',H,'Superficies'),('Ámbar',A,'Recompensas'),('Rojo',R,'Error / auto'),('Verde',G,'Acierto')]
    for i,(name,c,role) in enumerate(palette):
        x=64+i*290;s+=rect(x,340,264,128,c,16)+text(x,516,name,34,M,600)+text(x,558,c,30,GR)+text(x,600,role,30,GR)
    s+=rule(653,64,2260)+title(64,745,'BARLOW CONDENSED',68)+title(64,832,'TÍTULOS QUE ACELERAN',88)+text(64,910,'Bold Italic · display 132 / título 64 / tarjeta 52',34,GR)
    s+=text(1280,750,'Barlow',64,M,600)+lines(1280,823,['Regular · Medium · SemiBold','Botón 46 · cuerpo 40 · etiqueta 34','Mínimo 32 px sobre un lienzo 1080 × 2400'],36,T,54)
    s+=rule(994,64,2260)+title(64,1080,'MISMA MANO, MISMO TRAZO',52)
    for i,name in enumerate(['regresar','escanear','galeria','examen','logros','rotar','zoom','color','sonido','puertas','bateria','llanta']):
        x=64+i*190;s+=circle(x+58,1182,58,M)+placed_icon(name,x+20,1144,76,W)+text(x+58,1280,name,27,M,anchor='middle')
    s+=group('muestra-botones',button(1380,'Escanear revista','escanear',True,x=64,w=830)+button(1380,'Galería 3D','galeria',secondary=True,x=960,w=830,h=176))
    s+=cuts(1990,1400,.8)+lines(64,1648,['Rejilla 8 px · margen 56 · tarjeta / botón R40 · secundario H152 · principal H176 · circular Ø148','Iconos 128 × 128, trazo 10 px, extremos redondos · blancos para teñir · ámbar siempre con texto marino'],34,T,55)
    board('sistema-visual',2400,1800,s)
def adaptive_screen(h):
    dy=(h-2400)*.72
    s=rect(0,0,1080,h,'#71849B')+group('escena-centro-flexible',camera_scene(True),f'translate(0 {dy})')+camera_chrome()
    s+=camera_panel(h-590,590)+info_pill(h-750)+button(h-558,'Abrir puertas','puertas',True)+controls(h-370)+home_indicator(True,h-48)
    s+=group('area-segura',rect(0,0,1080,96,R).replace('/>',' opacity=".22"/>')+rect(0,h-48,1080,48,R).replace('/>',' opacity=".22"/>')+path(f'M 0 96 H 1080 M 0 {h-48} H 1080',stroke=R,sw=5,extra='stroke-dasharray="18 12"'))
    return s
def adaptation():
    s=rect(0,0,2400,1800,W)+board_heading('LA MISMA VISTA, TRES ALTURAS','Adaptación Android vertical · contenido anclado, modelo centrado y safe area reservada')
    for i,(ratio,h) in enumerate([('16:9',1920),('20:9',2400),('21:9',2520)]):
        x=100+i*680;scale=.40
        s+=title(x,292,ratio,64)+text(x,340,f'1080 × {h}',32,GR)
        # Un viewport real recorta exclusivamente la escena de cámara.
        s+=f'<svg x="{x}" y="390" width="432" height="{h*scale}" viewBox="0 0 1080 {h}">{namespace_ids(adaptive_screen(h),ratio.replace(":","-"))}</svg>'
        s+=path(f'M {x+440} 428 H {x+485}',stroke=R,sw=3)+text(x+445,407,'96',25,R)
        s+=text(x,1450,'Safe area: 96 arriba / 48 abajo',29,R,500)
    s+=lines(100,1560,['Arriba: barra y puntos anclados al borde seguro. Abajo: acción contextual, R/Z/C/S y sistema.','Centro: mesa y revista se desplazan con el espacio disponible; el modelo conserva su proporción.','Referencia: Canvas Scaler 1080 × 2400, Match 0.5. Aplicar Screen.safeArea antes de colocar controles.'],34,T,58)
    board('adaptacion',2400,1800,s)
def presentation(export_pdf=True):
    css='''@font-face{font-family:Barlow;src:url('../../Arte/fuentes/Barlow-Regular.ttf')}@font-face{font-family:Barlow;src:url('../../Arte/fuentes/Barlow-SemiBold.ttf');font-weight:600}@font-face{font-family:Condensed;src:url('../../Arte/fuentes/BarlowCondensed-BoldItalic.ttf');font-weight:700;font-style:italic}*{box-sizing:border-box}body{margin:0;background:#d7dfeb;color:#10203f;font-family:Barlow,sans-serif}@page{size:letter landscape;margin:0}.page{width:11in;height:8.5in;padding:.35in .48in;background:white;break-after:page;position:relative;overflow:hidden}.page:last-child{break-after:auto}h1,h2,h3{font-family:Condensed,Barlow,sans-serif;font-style:italic;color:#0B2A5E;margin:0}h1{font-size:66px;line-height:1}h2{font-size:34px}h3{font-size:23px}p{margin:8px 0;font-size:14px;line-height:1.35}.deck{font-size:17px;color:#5b6b88}.foot{position:absolute;bottom:.2in;left:.48in;right:.48in;display:flex;justify-content:space-between;border-top:1px solid #b3c1d6;padding-top:8px;font-size:11px;color:#5b6b88}.cover{background:#0b2a5e;color:white}.cover h1{color:white}.cover .logo{width:75%;margin-top:50px}.cover .car{width:67%;position:absolute;right:-20px;top:265px}.cover .meta{position:absolute;bottom:70px;left:46px}.cover .meta p{font-size:17px}.cover .deck{color:#e8eef8;font-size:22px;width:390px;margin-top:28px}.board{display:block;margin:18px auto 0;max-width:100%;height:620px;object-fit:contain}.system .board,.adapt .board{height:590px}.screens{display:grid;grid-template-columns:repeat(3,1fr);gap:30px;margin-top:18px}.phone{height:495px;display:block;margin:auto;max-width:100%}.card h3{margin-top:12px}.card p{font-size:13px;max-width:265px}.aside{font-size:19px;padding:30px 18px;line-height:1.5;background:#e8eef8;color:#0b2a5e}.flow .board{height:650px}.tag{display:inline-block;background:#f5c211;color:#071b3f;padding:8px 14px;font-weight:600;margin-top:25px}@media screen{.page{margin:22px auto;box-shadow:0 3px 20px #071b3f22}}@media print{body{background:white}.page{margin:0;box-shadow:none}*{-webkit-print-color-adjust:exact;print-color-adjust:exact}}'''
    css+='''
    .cover .logo{width:650px;margin-top:16px}.cover h1{font-size:50px;margin-top:20px}
    .cover .deck{width:650px;font-size:28px;margin-top:18px}.cover .car{width:650px;top:290px;right:-12px}
    .cover .meta{bottom:54px}.cover .meta p{font-size:18px}
    .screen-detail{padding:.44in .48in}.screen-layout{display:grid;grid-template-columns:324px 1fr;gap:56px}
    .screen-detail .phone{height:720px;max-width:none;width:324px;margin:0}
    .screen-copy{padding-top:44px}.screen-copy h2{font-size:48px;line-height:1.08}
    .screen-copy p{font-size:20px;line-height:1.5;margin-top:24px}.screen-copy .reference{font-size:16px;color:#5b6b88}
    .route-grid{display:grid;grid-template-columns:1fr 1fr;gap:22px;margin-top:24px}
    .route{padding:22px 26px;background:#e8eef8;border-left:6px solid #1f4e9c}
    .route h3{font-size:29px}.route p{font-size:19px;line-height:1.45}
    .flow .intro{font-size:21px;margin-top:26px}.flow .flow-note{font-size:17px;margin-top:24px}
    '''
    pages=[]
    pages.append('<section class="page cover"><img class="logo" src="../../Arte/svg/logo/logo_blanco.svg"><h1>AutoMundo AR</h1><p class="deck">Primer avance: bocetos de interfaz</p><span class="tag">REALIDAD AUMENTADA</span><img class="car" src="../../Arte/svg/autos/auto_deportivo.svg"><div class="meta"><p><strong>Universidad La Salle Bajío</strong></p><p>Materia: Realidad Aumentada</p><p>Integrantes: Fidel Reynoso · Pablo Luna · Carlos Reynoso</p><p>9 de noviembre de 2026</p></div></section>')
    pages.append('<section class="page system"><h2>Sistema visual</h2><p class="deck">Identidad editorial aplicada a componentes reutilizables.</p><img class="board" src="sistema-visual.svg"></section>')
    # El mapa editable conserva sus medidas; esta versión tipográfica evita miniaturas ilegibles en Carta.
    pages.append('<section class="page flow"><h2>Mapa de navegación</h2><p class="intro">Inicio / Logo → Menú principal → cuatro rutas</p><div class="route-grid"><article class="route"><h3>01 · Escanear revista</h3><p>Cámara buscando → Modelo e interacción → Ficha de información</p><p>Color abre y cierra la tira de muestras.</p></article><article class="route"><h3>02 · Galería 3D</h3><p>Colección → Auto descubierto → Visor del modelo → Ficha</p><p>Los bloqueados indican qué página escanear.</p></article><article class="route"><h3>03 · Examen AR</h3><p>Pregunta con modelo AR → Respuesta → Resultado</p><p>7/8 o más: Piloto y +50 puntos. Menos: repetir examen.</p></article><article class="route"><h3>04 · Logros</h3><p>Puntos → Autos descubiertos → Insignias y requisitos</p><p>También se accede desde el resultado aprobado.</p></article></div><p class="flow-note">Regresar conserva la vista anterior. La ficha se cierra sobre el mismo modelo.<br>«Simular página» es solo de demostración para el avance: permite recorrer el flujo sin imprimir.</p></section>')
    for name in sorted(SCREENS):
        label=SCREENS[name][0]
        pages.append(f'<section class="page screen-detail"><div class="screen-layout"><img class="phone" src="pantallas/{name}.svg"><article class="screen-copy"><p class="reference">PANTALLA {name.split("-")[0]} · ANDROID VERTICAL</p><h2>{label}</h2><p>{NOTES[name]}</p><p class="reference">Lienzo original: 1080 × 2400 px.<br>SVG editable y PNG con los mismos nombres.<br>Ilustraciones vectoriales dibujadas por código.</p></article></div></section>')
    pages.append('<section class="page adapt"><h2>Adaptación y área segura</h2><p class="deck">Una composición estable entre 16:9 y 21:9. Las bandas rojas son guías, no UI.</p><img class="board" src="adaptacion.svg"></section>')
    for i in range(1,len(pages)):
        pages[i]=pages[i].replace('</section>',f'<footer class="foot"><span>AutoMundo AR · La Salle Bajío · Primer avance</span><span>{i+1:02} / {len(pages):02}</span></footer></section>')
    (BOC/'lamina.html').write_text('<!doctype html><html lang="es"><meta charset="utf-8"><title>AutoMundo AR · Bocetos digitales</title><style>'+css+'</style>'+''.join(pages)+'</html>')
    if not export_pdf:
        print('PDF omitido con --sin-pdf',flush=True)
        return
    print_pdf()
def print_pdf():
    """Carta horizontal determinista, sin depender de un navegador del sistema.

    Las pantallas conservan 1080 × 2400 y se colocan a 320 ppp.
    Títulos, notas y portada usan Barlow incrustada como texto de PDF.
    """
    import pymupdf as fitz
    pdf=fitz.open()
    fonts={key:FONT/file for key,file in [('body','Barlow-Regular.ttf'),('semi','Barlow-SemiBold.ttf'),('title','BarlowCondensed-BoldItalic.ttf')]}
    faces={key:fitz.Font(fontfile=str(file)) for key,file in fonts.items()}
    rgb=lambda c: tuple(int(c[i:i+2],16)/255 for i in (1,3,5))
    def page():
        p=pdf.new_page(width=792,height=612)
        for key,file in fonts.items():
            p.insert_font(fontname=key,fontfile=str(file))
        return p
    def copy(p,x,y,w,s,size=15,color=T,font='body',height=100):
        s=s.replace('→','>')  # Barlow no incluye la flecha Unicode.
        missing={c for c in s if not c.isspace() and not faces[font].has_glyph(ord(c))}
        if missing: raise ValueError(f'Glifos ausentes en PDF: {missing}')
        remaining=p.insert_textbox(fitz.Rect(x,y,x+w,y+height),s,fontname=font,fontsize=size,color=rgb(color),lineheight=1.35)
        if remaining<0: raise ValueError(f'Texto desbordado en PDF: {s}')
    def picture(p,file,box):p.insert_image(fitz.Rect(*box),filename=str(file),keep_proportion=True)
    p=page();p.draw_rect(p.rect,color=None,fill=rgb(M))
    picture(p,ART/'png/logo/logo_blanco.png',(35,38,585,156))
    copy(p,35,180,700,'AutoMundo AR',38,W,'title')
    copy(p,35,235,700,'Primer avance: bocetos de interfaz',23,W,'semi')
    p.draw_rect(fitz.Rect(35,280,267,310),color=None,fill=rgb(A))
    copy(p,46,285,220,'REALIDAD AUMENTADA',14,N,'semi',24)
    picture(p,ART/'png/autos/auto_deportivo.png',(300,230,810,527.5))
    copy(p,35,488,720,'Universidad La Salle Bajío',16,W,'semi',30)
    copy(p,35,513,720,'Materia: Realidad Aumentada\nIntegrantes: Fidel Reynoso · Pablo Luna · Carlos Reynoso\n9 de noviembre de 2026',14,W,height=82)
    p=page();copy(p,35,25,720,'Sistema visual',28,M,'title')
    copy(p,35,65,720,'Identidad editorial aplicada a componentes reutilizables.',13,GR)
    picture(p,BOC/'png/sistema-visual.png',(35,100,757,571))
    p=page();copy(p,35,25,720,'Mapa de navegación',28,M,'title')
    copy(p,35,77,720,'Inicio / Logo → Menú principal → cuatro rutas',17,M,'semi')
    routes=[('01 · Escanear revista','Cámara buscando → Modelo e interacción → Ficha de información.\nColor abre y cierra la tira de muestras.'),('02 · Galería 3D','Colección → Auto descubierto → Visor del modelo → Ficha.\nLos bloqueados indican qué página escanear.'),('03 · Examen AR','Pregunta con modelo AR → Respuesta → Resultado.\n7/8 o más: Piloto y +50 puntos. Menos: repetir examen.'),('04 · Logros','Puntos → Autos descubiertos → Insignias y requisitos.\nTambién se accede desde el resultado aprobado.')]
    for i,(label,desc) in enumerate(routes):
        x=35+(i%2)*372;y=124+(i//2)*172
        p.draw_rect(fitz.Rect(x,y,x+350,y+152),color=None,fill=rgb(H))
        p.draw_rect(fitz.Rect(x,y,x+5,y+152),color=None,fill=rgb(B))
        copy(p,x+20,y+14,310,label,23,M,'title',42)
        copy(p,x+20,y+53,310,desc,14,T,height=96)
    copy(p,35,484,720,'Regresar conserva la vista anterior. La ficha se cierra sobre el mismo modelo.\n«Simular página» es solo de demostración para el avance: permite recorrer el flujo sin imprimir.',14,T,height=80)
    for name in sorted(SCREENS):
        p=page();picture(p,BOC/'png'/f'{name}.png',(35,32,278,572))
        copy(p,320,78,430,f'PANTALLA {name.split("-")[0]} · ANDROID VERTICAL',12,GR,'semi')
        copy(p,320,119,430,SCREENS[name][0],36,M,'title',110)
        copy(p,320,244,422,NOTES[name],16,T,height=150)
        copy(p,320,433,422,'Lienzo original: 1080 × 2400 px.\nSVG editable y PNG con los mismos nombres.\nIlustraciones vectoriales dibujadas por código.',12,GR,height=100)
    p=page();copy(p,35,25,720,'Adaptación y área segura',28,M,'title')
    copy(p,35,65,720,'Entre 16:9 y 21:9. Las bandas rojas son guías, no UI.',13,GR)
    picture(p,BOC/'png/adaptacion.png',(35,100,757,571))
    for i in range(1,len(pdf)):
        p=pdf[i];p.draw_line((35,586),(757,586),color=rgb(H),width=1)
        copy(p,35,592,650,'AutoMundo AR · La Salle Bajío · Primer avance',9,GR,height=17)
        copy(p,710,592,50,f'{i+1:02} / {len(pdf):02}',9,GR,height=17)
    pdf.set_metadata({'title':'AutoMundo AR · Primer avance: bocetos de interfaz','author':'Fidel Reynoso · Pablo Luna · Carlos Reynoso','subject':'Universidad La Salle Bajío · Realidad Aumentada · 9 de noviembre de 2026'})
    pdf.subset_fonts();pdf.save(BOC/'AutoMundoAR_Bocetos.pdf',garbage=4,deflate=True);pdf.close()
    # Conserva el nombre del registro de la entrega anterior.
    (BOC/'chrome-exportacion.log').write_text('PDF exportado directamente con PyMuPDF. Carta horizontal, 17 páginas. No requiere Chrome.\n')
    print('PDF: generado (Carta horizontal, 17 páginas).',flush=True)
def docs():
    (ART/'LEEME.md').write_text('''# AutoMundo AR · arte para Unity

Regenerar todo: `.tools/venv/bin/python Arte/generar.py`
Sólo assets: agregar `--solo-assets`. Omitir PDF: `--sin-pdf`.
Sólo los tres íconos nuevos: `.tools/venv/bin/python Arte/generar.py --solo-assets --solo-iconos configuracion creditos usuario`.
Sólo el arte del encargo 7: `.tools/venv/bin/python Arte/generar.py --solo-encargo7`. Genera cuatro ilustraciones mecánicas, sus siluetas y cuatro íconos nuevos, sin reescribir los sprites anteriores. Vista de revisión: `revision-encargo7.png`.
Sólo los seis íconos del encargo 9: `.tools/venv/bin/python Arte/generar.py --solo-encargo9`. Exporta nueva, continuar, salir, musica, efectos y huevo, sin reescribir otros sprites.
Sólo las insignias del encargo 10: `.tools/venv/bin/python Arte/generar.py --solo-assets --solo-insignias copa oro`. Escudos de 512 × 512, transparentes, en color y gris. Vista de revisión: `revision-insignias-encargo10.png`.
Dependencias: Python 3.10+, resvg_py, Pillow, PyMuPDF. Fuentes Barlow incluidas bajo OFL.

- `png/`: 91 sprites con nombres estables; `svg/`: originales editables.
- Autos 1200 × 700, a la derecha; no recortar automáticamente el padding si se alternan con siluetas. Contorno 10 px. Pivote recomendado (0.5, 0.5).
- Importar como Sprite (2D and UI), sRGB, alpha is transparency, mip maps off para UI; Filter Mode Bilinear, Wrap Clamp. Usar compresión None al revisar y luego verificar compresión Android.
- Iconos y UI son blancos para teñir. Las siluetas conservan el mismo registro y alpha que su ilustración. Los fondos oscuros están sólo en previews, nunca en sprites transparentes.
- `png/ui/bordes.json`: Sprite Editor Border en orden left, bottom, right, top. Usar Image Type Sliced en rectángulos y hoja. Círculo, anillo, visor, cortes y degradado: Simple, preservar proporción salvo el degradado.
- `ui_sombra`: borde 56 incluye el margen de blur; usar como Image separada, tint blanco para conservar negro original. `ui_degradado`: blanco, alpha 0→1, teñir nocturno para oscurecer cámara.
- `ui_hoja`: bottom=0; sólo esquinas superiores. Píldora: radio de extremo 64; al estirar conservar su alto mínimo de 128.
- Logo horizontal 1400 × 300. App icon opaco 1024; adaptive foreground 1024 con marca dentro del 66% central, fondo separado marino.
- PPU de UI sugerido 100, consistente entre sprites. Canvas Scaler referencia 1080 × 2400, Match 0.5; safe area aplicada al contenedor de controles. No escalar la fuente por debajo de 32 px de referencia.
- Pantallas y cámara son bocetos estáticos, no targets Vuforia ni sustitutos de modelos 3D. El capítulo Bajo el cofre de la escena es ilustrativo.
''')
    (BOC/'LEEME.md').write_text('''# Bocetos digitales

Fuente de verdad: `../BRIEF_DISENO.md`. Documento consultado: `../proyecto.pdf`.
Generador único: `../../Arte/generar.py`. Arte manual en SVG, trazado por código.

13 pantallas en `pantallas/` y exportaciones idénticas en `png/`. Lienzo 1080 × 2400. Texto vivo Barlow / Barlow Condensed, grupos en español. Instalar fuentes de `Arte/fuentes` antes de abrir en Illustrator; Figma dispone de la familia.

`flujo-navegacion.svg`, `sistema-visual.svg`, `adaptacion.svg` son vectores autocontenidos. `lamina.html` imprime Carta horizontal con una sección por página. El generador exporta también `AutoMundoAR_Bocetos.pdf` directamente con PyMuPDF: 17 páginas Carta horizontal, una pantalla ampliada por página, fuentes Barlow incrustadas en portada y notas, pantallas a 320 ppp. El resultado se registra en `chrome-exportacion.log` (nombre conservado).

Cámara: barra superior nocturno al 94%; panel inferior 03 de 560 px y 04/04b de 590 px, nocturno al 94%. Pastilla del modelo 24 px arriba del panel; muestras 16 px arriba de la pastilla. «Simular página» es solo de demostración para el avance y permite recorrer el flujo sin imprimir.

Las bandas rojas sólo aparecen en adaptación para señalar safe area. Alturas base 1920/2400/2520: barra anclada arriba, controles al fondo, escena centrada sin deformar. En el dispositivo se usan los insets reales de Screen.safeArea.

La cámara, los modelos y las recompensas se representan estáticamente para revisar diseño. La AR real, giros, sonidos y lógica del examen son responsabilidad de la implementación Unity.
''')
def main():
    ap=argparse.ArgumentParser();ap.add_argument('--solo-assets',action='store_true');ap.add_argument('--sin-pdf',action='store_true')
    selection=ap.add_mutually_exclusive_group()
    selection.add_argument('--solo-encargo9',action='store_true',help='Sólo los seis íconos del menú y audio nuevos; conserva todos los sprites anteriores.')
    selection.add_argument('--solo-encargo7',action='store_true',help='Sólo las cuatro piezas de galería, sus siluetas y cuatro íconos nuevos; conserva el resto del arte.')
    selection.add_argument('--solo-iconos',nargs='+',choices=sorted(ICONS),help='Exportar únicamente los íconos indicados; usar con --solo-assets.')
    selection.add_argument('--solo-insignias',nargs='+',choices=BADGES,help='Exportar únicamente las insignias indicadas y sus versiones grises; usar con --solo-assets.')
    args=ap.parse_args()
    if args.solo_encargo9:
        names=('nueva','continuar','salir','musica','efectos','huevo')
        for name in names: save_asset('iconos','ic_'+name,128,128,icon(name))
        print('Íconos listos: '+', '.join(names),flush=True)
        return
    if args.solo_encargo7:
        save_mechanical_assets()
        return
    if args.solo_insignias:
        if not args.solo_assets: ap.error('--solo-insignias requiere --solo-assets')
        save_badges(args.solo_insignias)
        print('Insignias listas (color y gris): '+', '.join(args.solo_insignias),flush=True)
        return
    if args.solo_iconos:
        if not args.solo_assets: ap.error('--solo-iconos requiere --solo-assets')
        for name in args.solo_iconos: save_asset('iconos','ic_'+name,128,128,icon(name))
        print('Íconos listos: '+', '.join(args.solo_iconos),flush=True)
        return
    assets()
    if not args.solo_assets:
        screens();flow();visual_system();adaptation()
        presentation(not args.sin_pdf)
        docs()
if __name__=='__main__': main()
