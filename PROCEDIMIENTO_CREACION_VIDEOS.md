# Guía General de Producción de Videos 3D Animados (Shorts 9:16 y Videos Largos 16:9)

> **Archivo de solo lectura — Metodología universal para crear videos 3D infantiles/familiares de alta retención.**

---

## 1. Formato, Nicho y Fórmula de Retención

* **Enfoque universal:** Historias 100 % visuales que se entienden sin importar el idioma, aptas para todo público y **cero violencia** (rebotes elásticos, chapuzones, cambios de color, vehículos divertidos, rescates y celebraciones).
* **Ritmo de retención:** Introducir una sorpresa o cambio visual claro cada **15 a 25 segundos** (cambio de color, derribo de objetos, apertura de cajas/puertas, aparición de personajes).
* **Formatos estándar:**
  * **Videos cortos (Shorts / Reels / TikTok):** Vertical **9:16 (`1080×1920`)**, 30 FPS, **45–60 segundos**, con gancho visual en los primeros 3 segundos.
  * **Videos largos (YouTube):** Horizontal **16:9 (`1920×1080`)**, 30 FPS, **5 a 10 minutos**, divididos en 5 a 7 estaciones o turnos de **35–45 segundos** cada uno, con ritmo pausado y fácil de seguir.

---

## 2. Preparación de Personajes y Assets 3D

1. **Modelos con esqueleto animado (*Rigged*):**
   * Priorizar siempre personajes 3D con huesos y animaciones base (*Idle, Walk, Run, Jump, Celebrate*).
   * Normalizar la altura de todos los personajes para que los protagonistas se vean **grandes y claros en pantalla** (con los pies apoyados exactamente en el suelo).
2. **Conservar las texturas originales al cambiar de color:**
   * Al transformar el color de un personaje, aplicar el tinte **multiplicado sobre su textura original** para que nunca se pierdan los ojos, el pelaje, las rayas ni el volumen. Evitar colores planos lisos sin detalle.
3. **Props y entorno esculpidos:**
   * Usar modelos 3D reales con bordes suavizados y curvas (vehículos, puertas, puentes, árboles, toboganes, cajas) en lugar de depender únicamente de cubos o cilindros básicos.

---

## 3. Diseño de Escenarios, Colores e Iluminación

* **Escenarios amplios y recorridos largos:** Diseñar pistas generosas para que cada recorrido dure al menos **10–15 segundos** y no se sienta apresurado. Acompañar el fondo con colinas, árboles, nubes y agua estilizada para dar profundidad.
* **Colores saturados sin brillo quemado:**
  * Usar paletas primarias y neón de alto contraste (azul, verde, rojo, rosa, amarillo), pero **controlar el brillo especular** (mantener superficies semimate/satinadas para que la luz del sol no queme los colores a blanco).
* **Iluminación y volumen:**
  * Combinar una luz direccional cálida con sombras suaves, iluminación ambiental diferenciada (cielo, horizonte y suelo), *Tonemapping* equilibrado y *Ambient Occlusion* (AO) para dar profundidad real en esquinas e interiores.

---

## 4. Animación, Movimiento Natural y Mecánicas

* **Coreografía controlada (sin atascos):**
  * Controlar el desplazamiento principal de los personajes de forma guiada y determinista (no con física libre) para evitar que se atasquen, vuelquen o salgan de la pista.
* **Física real solo en objetos destruibles:**
  * Reservar la simulación física para pilas de pelotas, muros de bloques o piezas que deben desmoronarse y rodar de forma natural al recibir un impacto.
* **Movimientos orgánicos:**
  * Usar transiciones suaves entre estados (respiración leve en reposo, trote natural sin bamboleos exagerados, giros graduales antes de caminar).
  * Al montar vehículos o plataformas móviles, fijar al personaje directamente a un punto de anclaje del vehículo para que no flote ni se desfase.

---

## 5. Dirección de Cámara Cinematográfica

* **Seguimiento confiable y libre de obstrucciones:**
  * La cámara debe seguir continuamente al protagonista o grupo activo y detectar obstáculos entre la cámara y el personaje para evitar que paredes, arcos o pilares tapen la escena.
* **Encuadres cómodos y sin recortes:**
  * Mantener distancias amplias y ángulos diagonales elevados que muestren tanto al personaje completo como la estación/obstáculo.
  * **Nunca** colocar la cámara pegada a la espalda de un personaje ni usar zoom artificial en la vista previa al revisar encuadres.
* **Ritmo de edición en cámara:**
  * Alternar planos generales aéreos (para presentar el circuito), planos laterales siguiendo la acción y **cortes secos** hacia planos frontales limpios en los momentos clave (transformaciones, activación de botones, apertura de puertas y celebración final).

---

## 6. Elementos Visuales 2D en Pantalla

* Agregar textos emergentes breves y muy legibles en momentos clave (por ejemplo, el nombre del color cuando un personaje se transforma) con tipografía gruesa, borde oscuro y animación elástica, asegurándose de que la cámara de renderizado los capture en el video final.

---

## 7. Audio Profesional (Reglas Estrictas)

* **Evitar por completo:** pitidos electrónicos sintéticos, sonidos estridentes o ruidos secos que parezcan disparos.
* **Flujo recomendado:**
  1. Exportar el video **limpio y en silencio** desde el motor 3D.
  2. Montar el audio en un editor de video usando:
     * Música alegre libre de derechos (por ejemplo, de bibliotecas de audio oficiales).
     * Efectos de sonido *cartoon* reales y suaves sincronizados con cada contacto (pisadas, botones, chapuzones de agua, rebotes elásticos, puertas, monedas y aplausos).
     * Opcional: voces cortas y expresivas o risas infantiles para reforzar las reacciones.

---

## 8. Renderizado, Postproducción y Publicación

1. **Grabación a velocidad de fotogramas constante:**
   * Exportar siempre a **30 FPS constantes** en **MP4 (H.264)** alta calidad (`1920×1080` para largos, `1080×1920` para Shorts) para garantizar fluidez perfecta sin tirones.
2. **Revisión de calidad antes de publicar:**
   * Verificar que ningún objeto tape la cámara, que los colores no estén quemados, que el ritmo sea pausado y que el audio esté bien nivelado.
3. **Miniatura de alto impacto:**
   * Crear una miniatura con máximo 2 o 3 elementos claros en primer plano, alto contraste y una situación visual intrigante que invite a hacer clic sin necesidad de texto largo.

---

## 9. Resumen del Flujo Paso a Paso

1. **Planificar el guion:** Definir el gancho inicial, 5–7 estaciones variadas y una fiesta final.
2. **Reunir assets:** Preparar personajes *riggeados* con texturas originales y props 3D detallados.
3. **Construir el mundo:** Armar recorridos amplios, iluminación suave y colores bien balanceados.
4. **Coreografiar y encuadrar:** Programar/animar movimientos naturales, físicas en objetos destruibles y cortes de cámara limpios.
5. **Renderizar MP4:** Exportar a 30 FPS constantes en la resolución objetivo.
6. **Editar audio y publicar:** Añadir música y efectos reales en postproducción, diseñar la miniatura y subir el video.
