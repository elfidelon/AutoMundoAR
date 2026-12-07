"""Contenido editorial de diez experiencias AR. Conserva los diez targets de Unity."""
from pathlib import Path
import json
import math

EXTRAS = [
    dict(nombre='llantas', modelo='llantas', pagina=9, seccion='Llantas', titulo='TODO EMPIEZA EN EL CONTACTO', modelo_nombre='Llanta y rin', datos=['18 pulgadas', '225 mm de ancho', 'Perfil 45'], accion='Girar llanta', asset='llanta', pie='06 / Corte didáctico: rin, costado y banda de rodadura.', kicker='EL AUTO SE ENCUENTRA CON EL PISO'),
    dict(nombre='frenos', modelo='frenos', pagina=10, seccion='Frenos', titulo='LA POTENCIA DE DETENERSE', modelo_nombre='Freno de disco', datos=['Disco', 'Pinza', 'Pastillas'], accion='Ver el frenado', asset='freno_disco', pie='07 / Disco, pinza y circuito: la energía se transforma en calor.', kicker='CONTROL ANTES QUE VELOCIDAD'),
    dict(nombre='suspension', modelo='suspension', pagina=11, seccion='Suspensión', titulo='AGARRE EN CADA DESNIVEL', modelo_nombre='Suspensión', datos=['Resorte', 'Amortiguador', 'Brazo de control'], accion='Comprimir resorte', asset='suspension', pie='08 / Conjunto esquemático de resorte, amortiguador y rueda.', kicker='EL EQUILIBRIO TAMBIÉN SE DISEÑA'),
    dict(nombre='transmision', modelo='transmision', pagina=12, seccion='Transmisión', titulo='DEL MOTOR A LAS RUEDAS', modelo_nombre='Caja de cambios', datos=['Entrada', 'Engranajes', 'Salida'], accion='Cambiar marcha', asset='transmision', pie='09 / Ruta de la fuerza: entrada, relación de cambio y salida.', kicker='CADA MARCHA CAMBIA LA RELACIÓN'),
    dict(nombre='turbo', modelo='turbo', pagina=13, seccion='Turbo', titulo='MÁS AIRE, OTRA RESPUESTA', modelo_nombre='Turbocompresor', datos=['Turbina', 'Compresor', 'Intercooler'], accion='Seguir el aire', asset='turbo', pie='10 / Dos circuitos separados: gases de escape y aire de admisión.', kicker='RESPIRAR TAMBIÉN ES RENDIR'),
]

CONTENIDO = {
    'deportivo': (
        'Una carrocería baja y una buena relación entre peso y potencia cambian la forma de tomar una curva.',
        'Un deportivo combina motor, frenos y chasis. Su altura baja ayuda a limitar el balanceo; las llantas transmiten al piso las fuerzas de aceleración, frenado y giro. La potencia por sí sola no define su desempeño.',
        'En la ficha del proyecto, este auto entrega 450 hp y acelera de 0 a 100 km/h en 3.8 s. Compara ese tiempo con el clásico.',
        'Acelerar de 0 a 100 km/h mide tiempo; la velocidad máxima mide otra capacidad.'),
    'clasico': (
        'Cromo, faros redondos y líneas largas cuentan una época a través del diseño del automóvil.',
        'El clásico de esta revista se inspira en los años 60. Sus molduras cromadas, faros circulares y proporciones largas muestran un lenguaje distinto al de los autos actuales. Observarlo también es leer historia del diseño.',
        'Su ficha didáctica indica 180 hp y 9.5 s de 0 a 100 km/h. En la app, prueba el claxon: una secuencia guarda una sorpresa.',
        'Restaurar conserva rasgos de época; modificar busca cambiar el vehículo.'),
    'f1': (
        'El monoplaza convierte el aire en parte del agarre: cada superficie tiene una función.',
        'Alerones y piso generan carga aerodinámica para ayudar a mantener las llantas contra la pista. Esa carga cambia con la velocidad. La forma del auto busca equilibrar agarre, resistencia al aire y refrigeración.',
        'El monoplaza ilustrado usa una ficha de referencia de 1000 hp y 350 km/h. Son valores del proyecto, no de un equipo real.',
        'Más carga aerodinámica suele traer también más resistencia al avance.'),
    'electrico': (
        'Una batería alimenta al motor y cambia el recorrido de la energía dentro del vehículo.',
        'En un eléctrico, la batería almacena energía y el motor la convierte en movimiento. Colocar el paquete en el piso ayuda a bajar el centro de gravedad. La autonomía depende de la carga, el clima y la forma de conducir.',
        'La ficha del proyecto propone 500 km por carga y 300 hp. No son una garantía de autonomía ni datos de una marca.',
        'La frenada regenerativa recupera parte de la energía del movimiento.'),
    'v8': (
        'Ocho cilindros, dos bancadas y un cigüeñal: piezas que trabajan como un mismo sistema.',
        'V8 describe ocho cilindros distribuidos en dos bancadas. El pistón sube y baja; la biela transmite su movimiento al cigüeñal. Las válvulas permiten el paso de gases y la bujía inicia la combustión con una chispa.',
        'En el diagrama localiza pistón, biela, cigüeñal, válvula, bujía y cárter. Este último contiene el aceite en el esquema.',
        'La cilindrada suma el volumen que desplazan los pistones; no es la potencia.'),
    'llantas': (
        'La banda de rodadura, el costado y el rin cumplen funciones distintas en cada vuelta.',
        'La llanta soporta cargas y transmite fuerzas entre el auto y el pavimento. La banda de rodadura toca el suelo; el costado permite deformación y el rin sostiene el conjunto. La presión cambia su comportamiento.',
        'En la medida didáctica 225/45 R18, 225 expresa el ancho en mm; 45 es la relación porcentual entre altura y ancho.',
        'R18 indica construcción radial y un rin de 18 pulgadas de diámetro.'),
    'frenos': (
        'Frenar transforma energía de movimiento en calor mediante el contacto entre piezas.',
        'Al frenar, la presión del circuito mueve la pinza y las pastillas presionan el disco. La fricción reduce el giro de la rueda. El sistema debe disipar el calor para mantener una respuesta consistente.',
        'El ABS modula la presión para reducir el bloqueo de las ruedas. No sustituye la adherencia disponible entre llanta y piso.',
        'Un disco ventilado tiene canales internos que favorecen la salida de calor.'),
    'suspension': (
        'Mantener contacto con el pavimento exige controlar cómo sube y baja cada rueda.',
        'La suspensión conecta ruedas y carrocería. El resorte soporta la carga y almacena energía al comprimirse; el amortiguador controla las oscilaciones. Los brazos guían el movimiento y ayudan a mantener la geometría.',
        'Una suspensión muy rígida no siempre ofrece más agarre: también debe permitir que la rueda siga las irregularidades del piso.',
        'El resorte y el amortiguador trabajan juntos, pero hacen tareas diferentes.'),
    'transmision': (
        'La caja adapta la velocidad de giro y el par que llegan desde el motor hasta las ruedas.',
        'Los engranajes relacionan el giro de entrada con el de salida. Una marcha corta facilita multiplicar el par en las ruedas; una larga permite recorrer más distancia por vuelta del motor. La relación define ese intercambio.',
        'El embrague permite separar motor y caja en una transmisión manual. Después, el diferencial reparte el giro entre ruedas.',
        'La caja modifica par y velocidad de giro; no crea energía adicional.'),
    'turbo': (
        'Los gases de escape impulsan una turbina conectada al compresor por un eje.',
        'El turbo aprovecha energía de los gases de escape para comprimir el aire de admisión. Ambos circuitos permanecen separados. El intercooler reduce la temperatura del aire comprimido antes de que llegue al motor.',
        'La respuesta depende del conjunto motor y turbo. El retraso entre pedir aceleración y recibir presión se conoce como turbo lag.',
        'El aire puede calentarse al comprimirse; por eso importa su enfriamiento.'),
}


def dibujar_target(r, nombre):
    rect, path, circle, txt, line, label = [r[n] for n in ('rect', 'path', 'circle', 'txt', 'line', 'label')]
    N, M, B, H, W, A, R, GR = [r[n] for n in ('N', 'M', 'B', 'H', 'W', 'A', 'R', 'GR')]
    fondos = {'llantas':'#E4EBDF', 'frenos':'#F1E5DF', 'suspension':'#DFE8F1', 'transmision':'#E9E4EE', 'turbo':'#E0ECED'}
    s = rect(0,0,1200,800,fondos[nombre])
    s += path('M 24 145 V 24 H 267 M 947 24 H 1176 V 196 M 24 634 V 776 H 209 M 984 776 H 1176 V 657',stroke=N,sw=6)
    if nombre == 'llantas':
        s += txt(50,84,'CONTACTO / 06',38,N,700,True)
        s += circle(537,397,251,N)+circle(537,397,194,GR,N,8)+circle(537,397,149,W,N,8)
        for a in [8,80,152,224,296]:
            pts=[]
            for rad,off in [(43,-15),(136,-11),(136,9),(43,15)]:
                t=math.radians(a+off);pts.append((537+rad*math.cos(t),397+rad*math.sin(t)))
            s += path('M '+' L '.join(f'{x:.1f} {y:.1f}' for x,y in pts)+' Z',M,N,5)
        s += circle(537,397,42,A,N,7)
        s += path('M 909 195 L 1037 228 L 1084 338 L 1066 538 L 969 602 L 887 544 L 865 339 Z',GR,N,9)
        for x,y in [(911,255),(958,288),(933,358),(986,407),(922,475),(975,522)]:
            s += path(f'M {x} {y} l 31 12 l -6 35 l -31 -12 Z',N,W,3)
        s += label(39,174,'01 COSTADO',W,N,24)+path('M 247 213 L 320 260',stroke=N,sw=6)
        s += label(24,525,'02 RIN',N,W,26)+path('M 208 549 L 396 455',stroke=N,sw=5)
        s += label(812,99,'03 BANDA',W,M,26)+path('M 957 160 L 978 229',stroke=N,sw=5)
        s += label(52,695,'225 / 45 R18',W,N,36)+label(800,690,'HUELLA / A',N,W,29)
        s += path('M 314 706 H 728 M 314 691 V 721 M 728 691 V 721',stroke=N,sw=6)
        s += txt(534,749,'ANCHO NOMINAL',24,N,600,anchor='middle')
    elif nombre == 'frenos':
        s += txt(50,84,'FRENADO / 07',38,N,700,True)
        s += circle(477,396,236,GR,N,9)+circle(477,396,172,H,N,7)+circle(477,396,83,N)+circle(477,396,37,A,N,6)
        for x,y in [(379,258),(492,228),(598,298),(632,440),(535,553),(367,511),(309,385)]:
            s += circle(x,y,13,W,N,3)
        s += path('M 613 205 L 699 226 L 739 322 L 725 480 L 639 542 L 591 491 L 616 429 L 632 325 L 590 271 Z',R,N,9)
        s += path('M 676 235 V 143 H 923 V 253',stroke=N,sw=13)+rect(858,253,186,106,W,8,N,8)
        s += rect(875,270,152,33,A,0,N,4)+path('M 1044 309 H 1120 V 449 L 1058 497',stroke=M,sw=11)
        s += label(39,162,'01 DISCO',W,N,25)+path('M 212 200 L 301 252',stroke=N,sw=5)
        s += label(800,400,'02 PINZA',W,M,25)+path('M 802 425 L 714 400',stroke=N,sw=5)
        s += label(798,550,'03 PASTILLAS',N,W,23)+path('M 803 568 L 690 498',stroke=N,sw=5)
        s += label(40,699,'MOVIMIENTO A CALOR',W,N,30)+label(835,690,'CIRCUITO / B',N,W,26)
        s += path('M 500 667 L 550 624 L 601 667 M 550 624 V 724',stroke=R,sw=12)
    elif nombre == 'suspension':
        s += txt(50,84,'SUSPENSIÓN / 08',38,N,700,True)
        s += path('M 221 158 L 743 118 L 1007 228 L 985 284 L 730 190 L 232 222 Z',M,N,9)
        s += path('M 564 201 V 539',stroke=N,sw=57)+path('M 564 201 V 539',stroke=W,sw=30)
        s += path('M 482 242 L 642 270 L 482 307 L 642 344 L 482 381 L 642 418 L 482 455 L 642 492',stroke=N,sw=25)
        s += path('M 482 242 L 642 270 L 482 307 L 642 344 L 482 381 L 642 418 L 482 455 L 642 492',stroke=A,sw=14)
        s += path('M 337 530 L 564 571 L 813 458 L 853 512 L 568 641 L 322 596 Z',GR,N,8)
        s += circle(832,525,148,N)+circle(832,525,106,H,N,8)+circle(832,525,44,M,N,5)
        s += path('M 728 525 H 936 M 832 421 V 629',stroke=N,sw=14)
        s += label(43,271,'01 RESORTE',W,N,25)+path('M 277 302 L 474 338',stroke=N,sw=5)
        s += label(49,430,'02 AMORTIGUADOR',N,W,22)+path('M 354 455 L 550 450',stroke=N,sw=5)
        s += label(835,322,'CARROCERÍA',W,M,23)+path('M 947 313 L 967 260',stroke=N,sw=5)
        s += label(39,697,'CARGA + OSCILACIÓN',W,N,29)+label(802,701,'BRAZO / C',N,W,28)
        s += path('M 1043 425 V 631 M 1016 458 L 1043 425 L 1070 458 M 1016 598 L 1043 631 L 1070 598',stroke=R,sw=9)
    elif nombre == 'transmision':
        s += txt(50,84,'TRANSMISIÓN / 09',38,N,700,True)
        s += path('M 150 245 L 356 171 L 876 219 L 1040 362 L 1017 596 L 341 640 L 131 519 Z',W,N,9)
        s += path('M 35 351 H 1165 M 35 531 H 1120',stroke=M,sw=31)
        def engrane(x,y,rad,col,teeth):
            pts=[]
            for k in range(teeth*4):
                a=k/(teeth*4)*math.tau; rr=rad if k%4 in (1,2) else rad*.82
                pts.append((x+rr*math.cos(a),y+rr*math.sin(a)))
            q=path('M '+' L '.join(f'{xx:.2f} {yy:.2f}' for xx,yy in pts)+' Z',col,N,7)
            return q+circle(x,y,rad*.30,W,N,6)+circle(x,y,rad*.11,N)
        s += engrane(346,351,121,A,11)+engrane(346,531,64,GR,8)
        s += engrane(649,351,76,GR,9)+engrane(649,531,111,R,13)
        s += engrane(912,351,99,B,12)+engrane(912,531,79,A,10)
        s += label(40,166,'ENTRADA',W,N,27)+label(894,101,'RELACIÓN 03',N,W,27)
        s += path('M 31 407 H 120 L 94 384 M 120 407 L 94 430 M 1086 588 H 1167 L 1143 564 M 1167 588 L 1143 611',stroke=R,sw=10)
        s += label(41,700,'PAR × VELOCIDAD',W,N,32)+label(862,696,'SALIDA / D',N,W,29)
    else:
        s += txt(50,84,'TURBO / 10',38,N,700,True)
        s += path('M 47 239 H 213 Q 299 239 299 319 V 399',stroke=N,sw=66)+path('M 47 239 H 213 Q 299 239 299 319 V 399',stroke=R,sw=47)
        s += path('M 870 406 V 237 Q 870 166 978 166 H 1143',stroke=N,sw=62)+path('M 870 406 V 237 Q 870 166 978 166 H 1143',stroke=B,sw=43)
        s += circle(321,407,152,R,N,9)+circle(867,407,152,B,N,9)
        s += path('M 321 407 H 867',stroke=N,sw=29)
        for x,col in [(321,R),(867,B)]:
            s += circle(x,407,110,W,N,7)
            for a in [0,72,144,216,288]:
                t=math.radians(a);u=math.radians(a+36)
                s += path(f'M {x} 407 L {x+98*math.cos(t):.1f} {407+98*math.sin(t):.1f} L {x+65*math.cos(u):.1f} {407+65*math.sin(u):.1f} Z',col,N,3)
            s += circle(x,407,26,A,N,5)
        s += rect(495,557,221,114,H,9,N,8)
        for xx in [527,560,593,626,659,692]:s += line(xx,575,xx,652,N,5)
        s += path('M 867 562 V 614 H 716 M 495 614 H 394 V 708',stroke=N,sw=20)+path('M 867 562 V 614 H 716 M 495 614 H 394 V 708',stroke=B,sw=10)
        s += label(46,115,'ESCAPE CALIENTE',W,N,24)+label(904,230,'AIRE FRÍO',N,W,25)
        s += txt(187,602,'TURBINA',30,N,700,True)+txt(868,637,'COMPRESOR',30,N,700,True,anchor='middle')
        s += label(40,710,'CIRCUITOS SEPARADOS',W,N,26)+label(815,710,'EJE / E',N,W,28)
        s += txt(605,703,'INTERCOOLER',24,N,600,anchor='middle')
    # Llamadas editoriales en regiones amplias: esquinas útiles sin ruido repetido.
    extras={
        'llantas':[(410,91,'225 / 45',29),(639,140,'RADIAL',25),(1044,92,'R18',27),(1051,746,'6 / A',25)],
        'frenos':[(1013,82,'ABS',29),(38,440,'CALOR',26)],
        'suspension':[(845,71,'EJE / 08',28),(1046,372,'90 mm',23),(1052,151,'S08',26)],
        'transmision':[(414,85,'GIRO 01',28),(625,145,'SALIDA 02',26)],
        'turbo':[(419,98,'EJE COMÚN',28),(636,158,'AIRE / 02',25),(1029,560,'ADMISIÓN',20),(1053,674,'T / 03',23)]
    }
    for x,y,text,size in extras[nombre]:s+=txt(x,y,text,size,N,700)
    return s


def aplicar(r):
    """Extiende el generador existente sin modificar las imágenes ya importadas."""
    for m in r['META']:
        m['activo'] = True
    for m in EXTRAS:
        m.update(ancho_m=.18, activo=True)
    r['META'].extend(EXTRAS)
    r['TARGET_BUILDERS'].extend([lambda n=m['nombre']: dibujar_target(r,n) for m in EXTRAS])
    rect, path, circle, txt, block, line, page, header, footer = [r[n] for n in ('rect','path','circle','txt','block','line','page','header','footer')]
    N, M, B, H, W, A, GR, T = [r[n] for n in ('N','M','B','H','W','A','GR','T')]

    def headline(copy,size=66):
        # Ajusta títulos largos al ancho editorial, incluyendo el margen de cursiva.
        while len(r['wrap'](copy,r['CONTENT_W']-8,size,700,True))>1:
            size-=1
        return txt(52,146,copy,size,N,title=True)

    def seal(x,y):
        return rect(x,y,155,43,N,2)+r['asset']('logo','isotipo',x+2,y-2,45)+txt(x+49,y+18,'ESCANEA AQUÍ',11,W,700)+txt(x+49,y+33,'Modelo 3D en la app',8.5,W)
    r['seal'] = seal

    def theme(m,index):
        name=m['nombre'];lead,body,second,curious=CONTENIDO[name]
        image_right=index in [1,2,5,7,9]
        ix=r['RIGHT']-r['PRINT_W'] if image_right else 52
        cx=52 if image_right else 52+r['PRINT_W']+30
        cw=r['CONTENT_W']-r['PRINT_W']-30
        s=header(m['pagina'],m['seccion'])+headline(m['titulo'])
        s+=txt(54,183,lead,15.2,GR)+r['target_on_page'](name,207,ix)
        s+=block(ix,207+r['PRINT_H']+23,m['pie'],r['PRINT_W']-178,11.8,GR,500,leading=15,max_lines=2)
        s+=seal(ix+r['PRINT_W']-155,708)
        if name=='clasico':s+=txt(ix,748,'Pista: este claxon guarda un secreto.',13,GR,500)
        s+=block(cx,221,m['kicker'],cw,12.5,N,700,leading=16,max_lines=2)
        s+=block(cx,260,body,cw,14.5,T,leading=19,max_lines=7)
        s+=block(cx,408,second,cw,14.5,T,leading=19,max_lines=4)
        s+=rect(cx,499,cw,100,H,2)+rect(cx,499,4,100,A)+txt(cx+14,520,'DATO CURIOSO',12,N,700,spacing=.8)
        s+=block(cx+14,543,curious,cw-28,13.6,T,leading=17.5,max_lines=3)
        s+=rect(cx,614,cw,139,N,2)+txt(cx+14,634,'EN LA APP',11,A,700,spacing=.6)
        s+=txt(cx+14,659,m['modelo_nombre'],24,W,title=True)
        for j,d in enumerate(m['datos']):s+=txt(cx+14,679+j*19,d,15,W,500)
        s+=line(cx+14,727,cx+cw-14,727,B,1)+txt(cx+14,745,m['accion'],14,A,600)
        s+=footer(m['pagina'],m['seccion'])
        return page(s)
    r['theme']=theme

    original_cover=r['cover']
    def cover():
        return original_cover().replace('EDICIÓN IMPRESA + AR','10 EXPERIENCIAS AR · EDICIÓN IMPRESA').replace('Escanea las páginas con la app','Diez páginas, diez experiencias AR con la app')
    r['cover']=cover

    def intro():
        s=header(3,'Carta del editor + sumario')+headline('DIEZ FORMAS DE MIRAR UN AUTO.',62)
        s+=rect(52,175,6,20,A)+txt(76,190,'BIENVENIDO A AUTOMUNDO AR',13,N,700,spacing=1.1)
        editor=('Un auto reúne muchas historias: diseño, energía y piezas que trabajan juntas. Este número recorre diez temas para entender esas conexiones, del deportivo al turbo.\n'
                'La revista combina lectura, diagramas e interacción. Las diez páginas temáticas, de la 4 a la 13, tienen un marcador AR con su propio modelo 3D y una acción para explorar en la app.\n'
                'Escanea, compara las fichas y pon a prueba lo aprendido en el examen. Descubre también las piezas del auto: la llanta se encuentra en la página 9, Llantas.\n'
                'Las cifras de las fichas pertenecen a vehículos didácticos del proyecto. No describen un modelo comercial ni una temporada de competición.')
        rows=r['wrap'](editor,316,16);split=math.ceil(len(rows)/2)
        for col,lines_ in enumerate([rows[:split],rows[split:]]):
            s+=''.join(txt(52+col*340,238+j*23,row,16,T) for j,row in enumerate(lines_))
        s+=line(52,495,708,495,H,1.5)+txt(52,527,'TU RECORRIDO TIENE PREMIO',25,N,title=True)
        for i,(badge_name,title_) in enumerate(r['ACHIEVEMENTS']):
            x=55+i*82;y=557;secret=badge_name in r['SECRET_HINTS']
            s+=r['asset']('insignias','ins_'+badge_name+('_gris' if secret else ''),x,y,70)
            s+=txt(x+35,y+90,'Secreto' if secret else title_,11.5,N,600,anchor='middle')
        s+=txt(52,677,'Coleccionista: Escanea las 10 páginas.',14,T)
        s+=txt(392,677,'Curioso: Lee la ficha de los 10 modelos.',14,T)
        s+=txt(52,700,'Universidad La Salle Bajío · Realidad Aumentada · 2026',14,GR)
        s+=txt(52,730,'EL EQUIPO EDITORIAL',20,N,title=True)+line(52,739,708,739,N,1)
        s+=txt(52,758,' · '.join(member['nombre'] for member in json.loads((r['ROOT']/'Docs/creditos.json').read_text())['equipo']),14,T)
        s+=txt(732,190,'EN ESTE NÚMERO',29,N,title=True)
        for i,m in enumerate(r['META']):
            y=209+i*40
            s+=rect(732,y,316,37,H,2)+txt(746,y+18,m['seccion'].upper(),18,N,title=True)+txt(1034,y+27,f"{m['pagina']:02}",25,N,title=True,anchor='end')
            s+=txt(746,y+31,'MARCADOR AR · MODELO 3D EN LA APP',8.5,GR,600)
        for i,(label_,num) in enumerate([('Evaluación',14),('Logros y progreso',15),('Glosario',16),('Créditos',17)]):
            y=621+i*34
            s+=line(732,y+29,1048,y+29,H,1)+txt(746,y+22,label_,18,N,title=True)+txt(1034,y+22,f'{num:02}',23,N,title=True,anchor='end')
        s+=footer(3,'La Salle Bajío · RA · 2026')
        return page(s)
    r['intro']=intro

    def glosario():
        s=header(16,'Glosario')+txt(52,147,'ENTIENDE LO QUE ESTÁS VIENDO.',61,N,title=True)
        terms=[('POTENCIA','Rapidez con que se realiza trabajo. En las fichas se expresa en hp; no equivale por sí sola a la aceleración del auto.'),('PAR MOTOR','Efecto de giro producido por el motor. La transmisión adapta el par y la velocidad de giro que llegan a las ruedas.'),('CARGA AERODINÁMICA','Fuerza del aire que ayuda a mantener el auto contra la pista. Depende del diseño y de las condiciones de marcha.'),('CILINDRADA','Volumen total que desplazan los pistones del motor. Se suele expresar en litros o centímetros cúbicos.'),('AUTONOMÍA','Distancia que puede recorrer el vehículo con la energía disponible. Cambia con el uso y las condiciones.'),('REALIDAD AUMENTADA','Contenido digital colocado sobre la imagen del mundo real. El marcador ayuda a ubicar la representación en la página.'),('MARCADOR O IMAGE TARGET','Imagen que reconoce la aplicación. Debe conservar su forma y proporción para que el seguimiento sea consistente.'),('SEGUIMIENTO','Proceso que actualiza la posición del contenido cuando se mueve la cámara o la página. Buena luz y una hoja plana ayudan.')]
        for i,(title,copy) in enumerate(terms):
            col=i%2;row=i//2;x=52+col*510;y=210+row*126
            s+=rect(x,y,486,111,H,2)+rect(x,y,4,111,A)+txt(x+18,y+28,title,22,N,title=True)+block(x+18,y+56,copy,450,15,T,leading=19,max_lines=3)
        s+=rect(52,720,996,36,N,2)+txt(66,744,'EASTER EGG',19,A,title=True)
        s+=txt(177,743,'Easter egg: sorpresa escondida en un videojuego o una app; aquí hay tres.',15,W)
        return page(s+footer(16,'Guarda estas palabras'))

    def creditos():
        # Fuente única compartida con Unity: se relee en cada generación.
        data=json.loads((r['ROOT']/'Docs/creditos.json').read_text())
        s=header(17,'Créditos')+txt(52,145,'DETRÁS DE CADA PÁGINA.',63,N,title=True)
        s+=block(52,177,data['proyecto'],996,15,T,leading=19,max_lines=1)
        s+=block(52,198,data['escuela'],996,13,GR,leading=17,max_lines=1)
        s+=txt(52,226,'EQUIPO Y RESPONSABILIDADES',19,N,title=True)
        team=data['equipo'];cw=(996-24*(len(team)-1))/len(team)
        for i,member in enumerate(team):
            x=52+i*(cw+24)
            s+=txt(x,250,member['nombre'],19,N,600)
            s+=block(x,272,member['responsabilidad'],cw,13.5,T,leading=17,max_lines=3)
        s+=txt(52,327,'LOS ONCE MODELOS 3D',21,N,title=True)
        columns=[(52,164,'PÁG. / SECCIÓN'),(216,294,'MODELO'),(510,192,'AUTOR'),(702,172,'FUENTE'),(874,174,'LICENCIA')]
        s+=rect(52,341,996,28,N,2)
        for x,w,label_ in columns:s+=txt(x+9,360,label_,11.5,W,600)
        page_numbers={m['seccion']:m['pagina'] for m in r['META']}
        page_numbers['Contraportada (secreto)']=18
        y=369
        for i,model in enumerate(data['modelos']):
            section=str(model['pagina'])
            section=f"{page_numbers[section]:02} · {section}" if section in page_numbers else section
            values=[section,model['modelo'],model['autor'],model['fuente'],model['licencia']]
            row_lines=max(len(r['wrap'](value,w-18,11.8)) for (_,w,_),value in zip(columns,values))
            height=max(21,row_lines*14+6)
            if y+height>623:raise ValueError('La tabla de créditos requiere más espacio; revisa Docs/creditos.json.')
            s+=rect(52,y,996,height,H if i%2==0 else r['PALE'])
            for (x,w,_),value in zip(columns,values):
                s+=block(x+9,y+15,value,w-18,11.8,T,leading=14,max_lines=2)
            y+=height
        # Tres columnas con altura medida: ningún crédito se recorta ni se resume.
        groups=[[("MÚSICA",'musica'),("EFECTOS DE SONIDO",'efectos')],[("IMÁGENES",'imagenes'),("TIPOGRAFÍAS",'tipografias')],[("RECURSOS EXTERNOS",'recursos')]]
        top=max(618,y+19)
        for col,sections in enumerate(groups):
            x=52+col*340;size=13.0;leading=16
            def required_height():
                return sum(21+len(r['wrap'](' '.join(data[key]),316,size))*leading+12 for _,key in sections)-12-leading
            while required_height()>755-top and size>11.8:
                size=round(size-.2,1);leading=size+2.6
            if required_height()>755-top:raise ValueError('Los recursos de créditos no caben: revisa Docs/creditos.json.')
            yy=top
            for title_,key in sections:
                s+=txt(x,yy,title_,17,N,title=True)
                copy=' '.join(data[key]);rows=r['wrap'](copy,316,size)
                s+=block(x,yy+21,copy,316,size,T,leading=leading)
                yy+=21+len(rows)*leading+12
        return page(s+footer(17,'Equipo AutoMundo AR'))

    def cierre():
        s=rect(52,52,996,746,N)+r['asset']('logo','logo_blanco',75,61,490)
        s+=txt(r['TX'],204,'AHORA MIRA',63,W,title=True)+txt(r['TX'],267,'MÁS DE CERCA.',63,A,title=True)
        s+=r['target_on_page']('secreto',281)
        s+=txt(r['TX'],780,'Pssst… esta página también tiene algo.',13.5,H)
        s+=txt(1022,780,'18',19,H,title=True,anchor='end')
        return page(s)
    r['EXTRA_PAGES']=[('14-evaluacion',r['evaluation']),('15-logros-progreso',r['progress_page']),('16-glosario',glosario),('17-creditos',creditos),('18-contraportada',cierre)]

    def export_targets():
        for m,build in zip(r['META'],r['TARGET_BUILDERS']):
            sv=r['OUT']/'targets'/f"{m['nombre']}.svg";jpg=sv.with_suffix('.jpg')
            if m['activo']:
                if not sv.exists() or not jpg.exists():raise FileNotFoundError('Se requieren los targets originales: '+m['nombre'])
                r['TARGETS'][m['nombre']]=r['inner'](sv)
                continue
            source=build();r['TARGETS'][m['nombre']]=source
            sv.write_text(r['svg'](1200,800,source))
            r['Image'].open(r['io'].BytesIO(r['render'](r['svg'](1200,800,source),1800))).convert('RGB').save(jpg,quality=92,subsampling=0,dpi=(254,254))
        r['export_secret_target']()
    r['export_targets']=export_targets

    def readme():
        rows='\n'.join(f"| {m['nombre']}.jpg | {m['pagina']} | 0.18 m | {'Secreto · modelo copa' if m['nombre']=='secreto' else 'Tema AR'} |" for m in r['target_metadata']())
        (r['OUT']/'LEEME.md').write_text('''# AutoMundo AR · Diez temas y tres secretos

Revista completa: 18 páginas Carta horizontal, diez temas con contenido editorial,
evaluación, logros y progreso, glosario, créditos y contraportada. Los diez temas tienen AR activa, cada uno con
su modelo 3D y su acción. La app es para iPhone. Cifras didácticas del proyecto.
Regenerar: `.tools/venv/bin/python Arte/revista.py`.
Actualizar páginas sin tocar targets: `.tools/venv/bin/python Arte/revista.py --solo-revista`.
La generación conserva sin reescribir los JPG y SVG de los diez marcadores originales.
Regenera únicamente el nuevo target secreto; su JPG mide 1200 × 800 px, RGB,
JPEG calidad 92 sin submuestreo. Los JPG antiguos mantienen sus 1800 × 1200 px.
Los créditos se leen de `Docs/creditos.json` en cada ejecución.

Orden: 1 Portada · 2 Guía de uso · 3 Introducción + índice · 4–13 Secciones AR ·
14 Evaluación · 15 Logros y progreso · 16 Glosario · 17 Créditos · 18 Contraportada.

Imprimir al 100 %, tamaño real, sin ajustar: Carta horizontal 27.94 × 21.59 cm.
Las imágenes de marcador miden 18 × 12 cm. Ancho en Vuforia: 0.18 m.
PDF y PNG a 300 ppp; SVG editables. Márgenes de al menos 1.2 cm.
La contraportada lleva el target secreto completo a 18 × 12 cm, sin sello AR.
`targets/hoja_targets.pdf` reúne once hojas; la última es «Target secreto · contraportada».

| Imagen | Página | Ancho | Estado |
|---|---:|---:|---|
'''+rows+'''

Los diez marcadores corresponden a las páginas 4 a 13. Llantas es el marcador de
la página 9. Coleccionista: «Escanea las 10 páginas». Curioso: «Lee la ficha de los
10 modelos».

Hay ocho logros: Primera vuelta, Coleccionista, Curioso, Mecánico, Piloto y tres
secretos. Los secretos no aumentan el requisito de diez páginas o diez fichas.
La bitácora muestra sus insignias grises y las pistas exactas de la app:

| Secreto | Pista | Activación |
|---|---|---|
| Claxon secreto | Hay un secreto escondido en los clásicos. | 5 toques seguidos a «Tocar claxon», pág. 5; el auto despega. |
| Copa escondida | La última página también se mira de cerca. | Escanear la contraportada, pág. 18; aparece Copa AutoMundo y «Levantar la copa». |
| Pintura de oro | Una vuelta sin errores brilla en dorado. | 15 de 15 en el examen; desbloquea el sexto color dorado en todos los modelos. |

La guía anuncia tres easter eggs; Evaluación esconde la pista dorada junto a
«¡Vuelta perfecta!» y el glosario explica el término. Los once créditos de modelos
proceden de `Docs/creditos.json`, incluida la Copa AutoMundo.

Acciones de las páginas 9 a 13: Girar llanta, Ver el frenado, Comprimir resorte,
Cambiar marcha y Seguir el aire, respectivamente.

Comprobar identidad de los once JPG contra Unity desde la raíz:
`for id in deportivo clasico f1 electrico v8 llantas frenos suspension transmision turbo secreto; do cmp "Docs/Revista/targets/$id.jpg" "Assets/AutoMundo/ImageTargets/$id.jpg" || exit 1; done`.

Revisar el marcador: `.tools/venv/bin/python Arte/revisar_targets.py`.
Resultados: `targets/revision/REPORTE.md` y `conteos.json`, con láminas en gris y ORB.


La guía usa bocetos de UI: no son capturas de una build móvil. El reconocimiento
físico debe probarse con cámara y hojas impresas; ORB no equivale al rating de
Vuforia. La configuración actual usa Image Targets desde texturas en tiempo de
ejecución, sin base .dat/.xml. No hace falta inventar un rating de Target Manager.
''')
    r['readme']=readme
