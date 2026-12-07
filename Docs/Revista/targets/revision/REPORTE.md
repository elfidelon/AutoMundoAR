# Revisión local de targets

Gris a 1024 × 683 px, rejilla 6 × 4. ORB: nfeatures=8000, fastThreshold=10,
edgeThreshold=16, ocho niveles, scaleFactor=1.2. Se cuentan todos los keypoints
de la pirámide: no son esquinas únicas ni estrellas de Vuforia.
Celda pobre: menos de 12 puntos. Celda vacía: 0 puntos. Coordenadas F1–F4 / C1–C6.

Zonas lisas: bloques de 64 px con desviación estándar <10 y densidad de bordes
Canny <1 %. Se agrupan bloques contiguos y se reporta la mayor región (área
aproximada y caja). Esto también detecta fondos intencionalmente planos.

| Target | Puntos ORB | Mín./celda | Pobres | Vacías | Zona lisa mayor |
|---|---:|---:|---:|---:|---:|
| deportivo | 5380 | 16 | 0 | 0 | 10.54 % |
| clasico | 6403 | 56 | 0 | 0 | 2.34 % |
| f1 | 7085 | 18 | 0 | 0 | 8.78 % |
| electrico | 6290 | 53 | 0 | 0 | 2.93 % |
| v8 | 8000 | 110 | 0 | 0 | 7.61 % |
| llantas | 5460 | 39 | 0 | 0 | 5.27 % |
| frenos | 5511 | 18 | 0 | 0 | 9.37 % |
| suspension | 6208 | 24 | 0 | 0 | 5.86 % |
| transmision | 7894 | 40 | 0 | 0 | 7.03 % |
| turbo | 7229 | 18 | 0 | 0 | 12.88 % |
| secreto | 8000 | 121 | 0 | 0 | 1.17 % |

La caja violeta en las láminas marca la mayor región lisa detectada.
El marco exterior, los sellos y los folios quedan fuera del análisis y del target.
Pendiente: prueba de reconocimiento y seguimiento con iPhone y hojas impresas.
ORB es un diagnóstico local; no sustituye la calificación de Vuforia ni la prueba física.

## deportivo

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 136 | 472 | 116 | 245 | 404 | 320 |
| F2 | 156 | 16 | 49 | 38 | 120 | 297 |
| F3 | 74 | 217 | 147 | 226 | 196 | 169 |
| F4 | 402 | 438 | 217 | 189 | 645 | 91 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 3; mayor: 10.54 %, caja [64, 192, 832, 384].

![Gris y puntos ORB](deportivo-gris-orb.png)

## clasico

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 425 | 59 | 380 | 267 | 168 | 456 |
| F2 | 276 | 141 | 97 | 106 | 69 | 56 |
| F3 | 500 | 538 | 122 | 178 | 78 | 246 |
| F4 | 372 | 208 | 586 | 280 | 568 | 227 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 6; mayor: 2.34 %, caja [256, 0, 512, 64].

![Gris y puntos ORB](clasico-gris-orb.png)

## f1

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 505 | 475 | 527 | 480 | 747 | 355 |
| F2 | 302 | 26 | 302 | 18 | 210 | 160 |
| F3 | 421 | 221 | 210 | 62 | 66 | 114 |
| F4 | 360 | 464 | 109 | 164 | 741 | 46 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 1; mayor: 8.78 %, caja [192, 320, 896, 512].

![Gris y puntos ORB](f1-gris-orb.png)

## electrico

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 53 | 130 | 259 | 183 | 122 | 239 |
| F2 | 688 | 104 | 513 | 78 | 53 | 399 |
| F3 | 105 | 290 | 207 | 132 | 183 | 167 |
| F4 | 443 | 185 | 549 | 293 | 549 | 366 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 2; mayor: 2.93 %, caja [704, 0, 1024, 64].

![Gris y puntos ORB](electrico-gris-orb.png)

## v8

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 605 | 284 | 255 | 214 | 605 | 256 |
| F2 | 543 | 110 | 577 | 586 | 284 | 304 |
| F3 | 487 | 212 | 360 | 392 | 288 | 292 |
| F4 | 332 | 179 | 278 | 241 | 113 | 203 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 6; mayor: 7.61 %, caja [192, 512, 640, 683].

![Gris y puntos ORB](v8-gris-orb.png)

## llantas

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 650 | 138 | 263 | 205 | 403 | 123 |
| F2 | 167 | 92 | 281 | 84 | 393 | 39 |
| F3 | 227 | 151 | 270 | 64 | 298 | 97 |
| F4 | 341 | 248 | 377 | 98 | 360 | 91 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 8; mayor: 5.27 %, caja [256, 640, 832, 683].

![Gris y puntos ORB](llantas-gris-orb.png)

## frenos

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 690 | 117 | 21 | 24 | 22 | 158 |
| F2 | 19 | 453 | 426 | 190 | 118 | 141 |
| F3 | 225 | 223 | 309 | 296 | 696 | 36 |
| F4 | 367 | 394 | 99 | 18 | 427 | 42 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 6; mayor: 9.37 %, caja [0, 192, 256, 576].

![Gris y puntos ORB](frenos-gris-orb.png)

## suspension

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 585 | 199 | 49 | 24 | 246 | 163 |
| F2 | 397 | 73 | 621 | 187 | 557 | 155 |
| F3 | 380 | 240 | 382 | 339 | 237 | 66 |
| F4 | 430 | 367 | 32 | 29 | 413 | 37 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 10; mayor: 5.86 %, caja [320, 576, 640, 683].

![Gris y puntos ORB](suspension-gris-orb.png)

## transmision

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 764 | 227 | 236 | 291 | 269 | 223 |
| F2 | 130 | 457 | 286 | 412 | 496 | 97 |
| F3 | 85 | 754 | 305 | 557 | 953 | 128 |
| F4 | 313 | 325 | 40 | 144 | 315 | 87 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 7; mayor: 7.03 %, caja [320, 576, 704, 683].

![Gris y puntos ORB](transmision-gris-orb.png)

## turbo

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 781 | 167 | 408 | 243 | 18 | 45 |
| F2 | 44 | 437 | 72 | 86 | 626 | 131 |
| F3 | 36 | 730 | 152 | 164 | 450 | 245 |
| F4 | 433 | 483 | 320 | 357 | 666 | 135 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 6; mayor: 12.88 %, caja [256, 0, 768, 320].

![Gris y puntos ORB](turbo-gris-orb.png)

## secreto

| | C1 | C2 | C3 | C4 | C5 | C6 |
|---|---:|---:|---:|---:|---:|---:|
| F1 | 471 | 490 | 353 | 364 | 924 | 410 |
| F2 | 491 | 233 | 462 | 303 | 457 | 396 |
| F3 | 407 | 137 | 244 | 262 | 361 | 147 |
| F4 | 133 | 217 | 121 | 130 | 270 | 217 |

Celdas pobres: ninguna.
Regiones lisas de al menos dos bloques: 2; mayor: 1.17 %, caja [448, 448, 512, 576].

![Gris y puntos ORB](secreto-gris-orb.png)
