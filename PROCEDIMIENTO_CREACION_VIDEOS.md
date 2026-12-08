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

## 2. Preparación del Entorno Unity, Personajes y Assets 3D

1. **Paquetes y compatibilidad en Unity 6:**
   * Instalar siempre **`glTFast`** (`com.unity.cloud.gltfast`) para importar `.glb`, **`Unity UI`** (`com.unity.ugui`) y **`Recorder`** (`com.unity.recorder >= 5.1.8` en Unity 6.6+ para evitar errores de `GetInstanceID`/`GetEntityId`).
   * Verificar antes de crear materiales si el proyecto usa **Built-in Render Pipeline** o **URP**: aplicar propiedades compatibles (`_Color`/`_BaseColor`, `_Glossiness`/`_Smoothness`, `baseColorFactor` para glTFast) y proteger referencias de URP (`VolumeProfile`) con `#if UNITY_RENDER_PIPELINE_UNIVERSAL`.
2. **Modelos `.glb` con esqueleto animado (*Rigged*) y orientación verificada:**
   * Priorizar siempre personajes 3D con huesos y reproducir sus **clips esqueléticos reales** (soportar tanto **Legacy `Animation`**, formato por defecto de `glTFast`, con `CrossFade` y `WrapMode.Loop`, como **Mecanim `AnimatorController`**). Al usar huesos reales, desactivar el bamboleo procedural rígido.
   * Mapear cuidadosamente cada estado (*Idle, Walk, Run, Jump, Slide, Dance*) a clips adecuados y **evitar clips de ataque/golpeo o salto brusco** al bajar toboganes o cruzar piscinas.
   * **Alineación frontal exacta (`+Z`):** calcular el ángulo real desde los huesos de cabeza vs. cola/pelvis **sin redondear a 90°**, ya que algunos `.glb` vienen exportados en diagonal (ej. `-48.6°`).
   * Normalizar la altura para que los protagonistas se vean **grandes y claros en pantalla** (`4.5–6 m` en circuitos amplios, con las patas apoyadas exactamente en `y = 0`).
3. **Props `.glb` (toboganes, árboles, trampolines, balones):**
   * **Nunca sobreescribir `localRotation` en la raíz del prefab `.glb`** (para no destruir la conversión `Z-up → Y-up` de `glTFast`). Usar siempre una jerarquía limpia: `ScaleHolder` (alineado al mundo) → `YawPivot` (giro en Y) → instancia `.glb` intacta, y **escalar siempre antes de rotar** para no deformar proporciones ni variar tamaños.
   * Inspeccionar las sub-mallas de modelos de Sketchfab y **ocultar geometría extra incrustada** (domos o placas cuadradas de pasto/tierra, pelotas decorativas sobre trampolines) antes de calcular los *bounds*.
4. **Conservar texturas originales y modelos multimaterial al cambiar de color:**
   * Al transformar o variar el color de un personaje o prop, aplicar el tinte **multiplicado sobre su textura original** (`baseColorFactor` / `_Color`) para conservar ojos, pelaje, costuras o gajos.
   * En modelos multimaterial (como `soccer_ball.glb` con `Black_s` y `White_s`), **nunca sobreescribir `sharedMaterial` único**: clonar y teñir únicamente el material claro (`White_s`) dejando intactos los detalles oscuros (`Black_s`).

---

## 3. Diseño de Escenarios, Colores e Iluminación

* **Escenarios mega-amplios y estaciones bien separadas:**
  * Dejar **18 a 28 metros libres** entre cada estación para que los obstáculos nunca se vean amontonados y para que los objetos con física (bloques, balones) no caigan sobre la siguiente estación.
  * Dimensionar casitas/cabinas con profundidad suficiente (`≥ 12 m` para animales grandes) para que **nunca sobresalgan hocicos ni colas** con las puertas cerradas.
  * Acompañar el fondo con colinas, árboles 3D reales y rocas **alejados a los costados** (`|x| >= 48–56 m`) para que ninguna hoja o roca tape las cámaras laterales.
* **Colores vibrantes, acabado plástico y variedad visual:**
  * Usar paletas primarias y neón de alto contraste con **un color diferente por carril** (cabinas, toboganes, trampolines, aros y cúpulas finales).
  * Aplicar **acabado plástico brillante estilo juguete 3D** en los props coloridos (manteniendo césped, tierra y rocas más naturales) y dar **movimiento continuo** a los elementos clave (aros 3D giratorios, cúpulas finales con rebote elástico) para mantener la atención visual.
* **Iluminación y volumen:**
  * Combinar una luz direccional cálida con sombras suaves, iluminación ambiental diferenciada (cielo, horizonte y suelo) y niebla lejana suave para dar profundidad sin quemar los colores.

---

## 4. Animación, Movimiento Natural y Mecánicas

* **Coreografía controlada (sin atascos):**
  * Controlar el desplazamiento principal de los personajes de forma guiada y determinista (sin física libre en animales) para evitar que se atasquen, vuelquen o salgan de la pista.
* **Contacto exacto en toboganes y rampas (cero hundimientos):**
  * Escalar y alinear el tobogán usando los *bounds* de la **canaleta** (no de los barandales) para que su borde superior quede al ras exacto de la plataforma superior.
  * Colocar un `MeshCollider` en la canaleta y usar `Physics.RaycastAll` filtrado **exclusivamente al grupo de toboganes**, con transición suave de entrada y salida, para que el personaje apoye siempre sobre la superficie real sin hundirse ni dar saltos bruscos.
* **Anticipación elástica en trampolines:**
  * Dividir el lanzamiento en 2 tiempos visibles: primero **compresión hacia abajo** (`~0.3 s`) del trampolín junto con el animal (disparando también la animación embebida del `.glb` si existe), y luego **rebote elástico amortiguado** al lanzarlo por el aire.
* **Física real solo en objetos destruibles:**
  * Reservar `Rigidbody` + `SphereCollider`/`BoxCollider` para pirámides de balones (`soccer_ball.glb`) o muros de bloques, manteniéndolos en `isKinematic = true` hasta el instante exacto del impacto y aplicando `AddExplosionForce` + partículas.

---

## 5. Dirección de Cámara Cinematográfica

* **Distancia amplia de cuerpo completo y seguimiento fluido:**
  * Mantener distancias amplias (`18 a 23 m` con `FOV ~46°` para personajes grandes) para ver siempre al **animal 100 % completo de pies a cabeza** junto con el obstáculo.
  * Evitar que la detección de obstáculos de cámara (`obstacleMask`) rebote contra colliders de bloques voladores o el `MeshCollider` del tobogán, y evitar arcos/marcos con pilares que tapen la acción (preferir aros 3D flotantes giratorios).
* **Ritmo dinámico sin monotonía:**
  * Abrir con un **plano general aéreo** que muestre todo el circuito.
  * En toboganes, usar **toma 100 % frontal moviéndose junto con el animal** durante la bajada.
  * Alternar planos frontales, laterales elevados y diagonales opuestos en cada estación — y alternar el lado de las cámaras entre turnos — para que el video nunca se sienta repetitivo.

---

## 6. Elementos Visuales 2D en Pantalla

* Mantener la pantalla **100 % limpia y sin textos** en videos puramente visuales (estilo universal sin idioma). Solo agregar letreros 2D emergentes con borde oscuro y animación elástica cuando el concepto del episodio lo requiera explícitamente, verificando que la cámara de renderizado los capture.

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
