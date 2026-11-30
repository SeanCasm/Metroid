# MetroidDX

Juego de acción y exploración 2D (estilo *metroidvania*) hecho en **Unity**, inspirado en la saga Metroid. Es un proyecto personal, sin fines comerciales, desarrollado de principio a fin por una sola persona.

**Jugar en el navegador:** https://seancasm.github.io/metroid-web/

**Descarga:** https://drive.google.com/drive/folders/1zdoY2r5iHIGQ1NiZXFXKP7kkeHJvoR3X?usp=drive_link

---

## El proyecto en números

| | |
|---|---|
| Tiempo de desarrollo | Noviembre 2021 → Septiembre 2024 (~3 años) + Parches menores en 2026 |
| Commits | 200+ |
| Scripts C# propios | 312 archivos, ~19.800 líneas de código |
| Salas / escenarios | 55 salas repartidas en 6 zonas |
| Enemigos en el juego | 53, incluyendo variantes y 3 jefes |
| Animaciones | 283 clips y 77 *Animator Controllers* |
| Prefabs | 320+ |
| Tiles | ~790 tiles en 7 paletas |
| Sonido | 10 pistas de música y 97 efectos de sonido |
| Escenas | Menú principal, 2 intros, juego, nave, final, reintento y créditos/estadísticas |

### Hecho a mano, sin IA

Todo el juego (código, diseño de niveles, comportamiento de enemigos, animaciones e integración de recursos) se hizo **a mano, sin herramientas de IA generativa**. El proyecto empezó en noviembre de 2021, antes de que esas herramientas existieran de forma masiva, y siguió igual hasta el final. Cada sistema se diseñó, se programó, se probó y muchas veces se rehízo a mano.

---

## Qué tiene el juego

### Jugador
- Controlador de plataformas hecho a medida: salto con altura variable, *wall jump*, carrera, *dash*, *moonwalk* y apuntado en 8 direcciones (incluye apuntar en diagonal sin moverse).
- Habilidades de movimiento: **Morphball**, **High Jump**, **Space Jump**, **Screw Attack**, **Speed Booster** con **Shinespark** (con estela fantasma) y **Crystal Flash**.
- Máquina de estados de animación propia (de pie, giro, salto espacial, morfosfera, disparo en el aire, etc.).
- **4 trajes** (Power, Varia, Gravity y DX), cada uno con su propia hoja de sprites que se intercambia en tiempo de ejecución, más una versión espejada para el lado izquierdo.
- Burbujas bajo el agua, sonidos de pasos y aterrizaje, animación de muerte y escudo de morfosfera.

### Armas y equipamiento
- **Rayos:** normal, Charge, Ice, Spazer, Ice Spazer y Plasma, cada uno con efectos de carga e impacto propios (configurados con *ScriptableObjects*).
- **Munición:** Misiles, Super Misiles, Bombas, Power Bombs y Sticky Bombs.
- **Hand Cannon**: arma secundaria con sistema de sobrecalentamiento y la mejora Aqua Piercer.
- **23 objetos coleccionables**: tanques de energía, reservas de energía, expansiones de munición, tarjeta de acceso roja y mejoras especiales.
- Sistema de *drops* con probabilidades por enemigo y recompensas al vencer jefes.

### Enemigos y jefes
- **Más de 35 IAs distintas**: piratas espaciales (normales, negros, de hielo y virtuales), Metroids, Skree, Rippers, Zebbos, Violas, Scizers, Cacatacs, torretas, plantas de esporas, enemigos que caminan por paredes, saltadores, enemigos acuáticos y muchos más.
- Proyectiles enemigos variados: bolas de fuego, rayos de hielo, gas venenoso, esporas, espinas, garras, fuego en el suelo y armas que roban munición.
- Efectos de estado: congelamiento, quemaduras, ralentización, aturdimiento, escudos e invulnerabilidad parcial.
- **Jefes:**
  - **Kraid** – esqueleto con brazos y pies animados por huesos (2D Animation / PSB) y varios ataques.
  - **Ridley** – cola construida por segmentos que se generan y siguen a la cabeza.
  - **PKS High Tier** – jefe mecánico que fabrica y lanza unidades PKS (4 variantes).

### Mundo
- **55 salas** organizadas en 6 zonas, con paletas de tiles distintas (superficie, lava, Maridia, zona submarina, Nepture, etc.).
- Bloques destructibles por tipo de arma (rayo, bomba, misil, super misil, power bomb, Screw Attack, Speed Booster, congelamiento) y bloques que se derrumban en secuencia.
- Puertas de distintos colores (normal, misil, super misil, power bomb, tarjeta), puertas de un solo sentido, teletransportes y ascensores magnéticos.
- Terreno con comportamiento propio: agua con salpicaduras, lava, enredaderas, pasto con espinas y tuberías para la morfosfera.
- Estaciones de guardado, de recarga de energía, de recarga de misiles y de mapa.

### Sistemas
- **Guardado y carga** de la partida: inventario, puertas abiertas, objetos recogidos, bloques destruidos y salas exploradas.
- **Mapa y minimapa** que se van descubriendo a medida que se explora, generados a partir de los tiles de cada sala.
- **Misiones / tareas** (destruir el núcleo, conseguir la tarjeta, misión final) con su propio menú de notas.
- **Dos dificultades** (normal y experto) con equipamiento inicial distinto.
- **Cinemáticas** hechas con Timeline: intro, llegada en la nave, final y créditos con estadísticas (tiempo de juego y porcentaje de objetos).
- **Menú de opciones** completo: audio (mezclador con canales de música y efectos), video (calidad baja/media/alta) y **reasignación de teclas**.
- Soporte para **teclado y mouse** y **gamepad** mediante el nuevo Input System.
- Menú de pausa, menú de objetos para activar o desactivar mejoras, mensajes de objeto obtenido con efecto de máquina de escribir y HUD con munición y energía.
- *Object pooling* para proyectiles, enemigos y efectos.

### Gráficos
- Universal Render Pipeline 2D con post-procesado y tres niveles de calidad.
- Shaders propios hechos con Shader Graph: disolución, hielo, daño, plasma, láser, escudo y *rage booster*.
- Cámaras con Cinemachine que cambian de límites entre salas y transiciones con fundido.
- Cielo animado, transiciones entre menús y efectos de partículas.

---

## Arquitectura y complejidad técnica

El juego no se apoya en plantillas ni en *assets* de gameplay comprados: cada sistema está programado desde cero y conectado con los demás.

- **Código organizado:** 28 *namespaces* (`MetroidDX.Player`, `MetroidDX.Game.Map`, `MetroidDX.Events`…) y 18 interfaces (`IFreezeable`, `IBurner`, `IPooleable`, `IResettable`, `IShield`, `ISlowable`…). Así cualquier enemigo, bloque o proyectil puede reaccionar a efectos como el congelamiento, las quemaduras o la ralentización sin depender de clases concretas.
- **Comunicación por eventos:** dos buses de eventos globales con 24 eventos (entrar por una puerta, recoger un objeto, actualizar munición o vida, cambiar de sala, Shinespark, terminales de mapa…). El HUD, el mapa, el audio y el guardado se actualizan sin conocerse entre sí.
- **Diseño basado en datos:** objetos, trajes, rayos, *drops*, efectos de carga e impacto, explosiones, misiones y equipamiento inicial son *ScriptableObjects*, editables sin tocar código.
- **Carga de salas por demanda:** las 55 salas se cargan y descargan de forma asíncrona con Addressables al cruzar las puertas, en lugar de tener todo el mundo cargado en memoria.
- **Mapa generado por código:** el mapa se construye celda por celda a partir de los datos de cada sala. Los tiles de puertas se generan píxel a píxel según su color y su lado, se marcan objetos, estaciones y ascensores, y se distingue cada zona por color. Todo se guarda junto con la partida.
- **Controlador del jugador:** el `PlayerController` (unas 960 líneas), el `JumpController` y el sistema de Shinespark trabajan juntos con la física 2D, la máquina de estados de animación, los ajustes de colisionador (de pie, agachado, morfosfera) y el cambio de traje en tiempo real.
- **Jefes con comportamiento propio:** Kraid se anima con huesos y eventos de animación en brazos y pies, Ridley tiene una cola articulada que se genera por segmentos e interpola su movimiento, y el PKS High Tier fabrica unidades enemigas en pleno combate.
- **Rendimiento:** *object pooling* para proyectiles, enemigos y efectos; *sprite atlases*; y tres perfiles de calidad configurables.
- **Más de 115 corrutinas** coordinan cinemáticas, transiciones, ataques de jefes, recargas en estaciones y efectos temporales.

---

## Recursos visuales y sonoros

Una parte importante del trabajo fue **reunir, limpiar y adaptar** los recursos gráficos y de audio para que funcionen dentro de Unity:

- **Sprites de personaje:** hojas de sprites de los 4 trajes, recortadas cuadro a cuadro y con los *pivots* ajustados a mano para que las animaciones no "salten" al cambiar de pose.
- **Enemigos y jefes:** más de 25 hojas de sprites recopiladas y reorganizadas. Algunos jefes (Kraid, la cola de Ridley y el brazo del PKS) se separaron en capas como archivos PSB/PSD para animarlos con huesos en lugar de cuadro a cuadro.
- **Tiles y escenarios:** 10 hojas de tiles convertidas en paletas de tiles, tiles animados y reglas para armar las 55 salas.
- **Objetos y efectos:** rayos, explosiones, salpicaduras, lava, burbujas, objetos, la nave, el cielo y otros elementos del escenario.
- **Interfaz:** HUD, menús, fondos e íconos, agrupados en *sprite atlases* para mejorar el rendimiento.
- **Audio:** 10 pistas de música (título, intro, exploración, jefe, objeto, final) y 97 efectos de sonido (disparos, impactos, daño y muerte de enemigos, rugidos de jefes, puertas, estaciones, interfaz, etc.), recortados y preparados para reproducirse en bucle cuando hace falta.

---

## Lo que quedó en el camino

No todo lo que se hizo llegó a la versión final. A lo largo del desarrollo se descartaron o rehicieron **más de 380 archivos** (sin contar tiles), entre ellos unos **120 scripts**, unas **110 animaciones** y **80 prefabs**. Algunos ejemplos:

- **Versión para Android** (2021–2023): controles táctiles con joystick virtual y gamepad en pantalla, *build manager* separado para móvil y PC y selección de armas desde el HUD.

  > **Nota:** se dejó de mantener por un bug del joystick virtual de Unity (`OnScreenStick`), que se trababa de forma aleatoria al combinarse con el cambio automático de control de `PlayerInput` ([ISXB-48](https://issuetracker.unity3d.com/product/unity/issues/guid/ISXB-48)). Unity lo corrigió recién en el Input System 1.5.1.
- **Jefe Serris** y sus salas: el jefe quedó programado y animado, pero se sacó del mapa final.
- **Mini-fase de Kraid** y una sala de **selección de jefes**.
- **Enemigos descartados:** Avispa, Concha, Fune, Skirt, Saltador, Bull, Geruda, una planta de esporas anterior y un proyectil de **agujero negro**. Choot, Dessgeega y una tercera variante de Ripper también quedaron hechos pero sin usar.
- **Traje Alpha** (2023–2024), con sus propios sprites de muerte y de Crystal Flash.
- **Objetos y puertas:** tarjeta morada, reservas de misiles y de super misiles, y una puerta de tarjeta adicional.
- **Mecánicas:** puentes, teletransportes, bloques que reaccionan a los pasos del jugador, regeneración pasiva de vida y una cámara para mirar alrededor.
- **Shaders:** agua, brillo de sprites y un efecto de Speed Booster anterior.
- **Música y escenarios:** el tema de Norfair, el tema de título de Metroid Fusion, tiles de Norfair y una escena de pruebas "SFC".
- **Reescrituras:** varios sistemas se rehicieron desde cero, como el menú (unos 12 scripts reemplazados), el controlador y las animaciones del jugador, el guardado del mapa, el inventario y la entrada para menús.
- **Video Gameplay**: al creador (yo) le dió pereza hacer video de demostración.
---

## Tecnologías

- **Unity 2022.3** (LTS) + **C#**
- Universal Render Pipeline 2D, Shader Graph y post-procesado
- Cinemachine y Timeline
- Input System
- 2D Animation, PSD Importer, Tilemap y Tilemap Extras, Pixel Perfect
- Addressables y TextMesh Pro

**Recursos de terceros usados en el editor:** [Path Creator](https://github.com/SebLague/Path-Creator) (Sebastian Lague), [Mulligan Renamer](https://github.com/redbluegames/unity-mulligan-renamer) (Red Blue Games) y Joystick Pack.

---

## Aviso legal

Este es un **fan game sin fines de lucro**. *Metroid*, sus personajes, nombres, sprites, música y efectos de sonido son propiedad de **Nintendo**. Los recursos gráficos y sonoros provienen de los juegos originales de la saga y se usan solo con fines de aprendizaje y como homenaje. Todo el código del juego fue escrito para este proyecto.

Nada de demandas Nintendo que me cago en todo.
