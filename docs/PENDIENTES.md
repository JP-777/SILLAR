# Pendientes

**Verificación del MVP WEB:** 2026-11-30 00:15 -05:00 (America/Lima), base `e938535` más cambios locales. La creación y procedencia histórica figuran abajo. Por mandato de JP del 29/11, se prioriza el producto funcional; certificación integral y clasificación exhaustiva de rescates quedan aplazadas. Main no se fusiona sin autorización. Los estados de esta revisión describen la rama de trabajo, sin atribuir sus cambios a main.

**Pendientes posteriores al MVP:** observar las pantallas nuevas cuando el control del navegador permita acceder a la instancia; ejecutar la puerta completa sobre el artefacto final; completar la acreditación temporal de cobertura de pagos en reportes. M11 sigue aplazado y excluido; un proveedor de pagos o IA requiere un encargo posterior. El detalle de implementación y comprobaciones está en BITACORA.md.

**Última modificación parcial:** 2026-10-15 — America/Lima (entradas 25, 27, 34 y 35). **Procedencia verificada:** §25/JP-01 decidida en `1a07bb0c715e57bcb3ead52c083f739e0f372a25` (04/10) y recuperada sin cambios desde `196b9c6deb206bc2ed91662f3517347eef65dc10`; §27 y §34 desde el cierre M08, tree `6de2517370b0e5c257e4926a57260ecd090edaad` (15/10); §35 desde `6b4b5d140ca8fe6f1ea6a00ccbf00335de5ce714` (restaurabilidad M05b, renumerada desde §34). Las entradas 31–33 mantienen su procedencia original en `db07c22b3d66ba2d1ac29ed9a9168715c5a968af`.

**Creación:** 25 de agosto de 2026, 21:04:02 -05:00 — America/Lima (`1d3f78874cae9a57659166495bb84151b0797db4`)
**Última revisión general anterior:** 7 de octubre de 2026 — America/Lima
**Commit verificado en la revisión general anterior:** `f7ceea8257ba20a27065645f1c86288c73507bec`

Lo que está decidido pero no hecho, y lo que está aplazado a propósito.

> **Por qué existe este archivo.** Se perdió trabajo una vez por tener esto solo en una
> conversación: al retomar M03 nadie recordaba que el SPEC de M04 ya estaba escrito y que había
> una corrección acordada sin aplicar. Una lista no evita el olvido; **evita redescubrirlo
> construyendo**, que es cuando cuesta caro.
>
> **Cada entrada lleva su disparador.** Un pendiente sin disparador es un deseo: nunca hay un día
> en que toque. Con disparador, alguien lo encuentra el día correcto.
>
> **Artefacto explícito.** Por mandato del 26/11 no se fusiona main. Una solución en la rama de trabajo se registra con su commit y sus comprobaciones, sin afirmar que esté integrada en main.
>
> **Al resolver una entrada, se borra de aquí y se registra donde corresponda** —bitácora del
> módulo o `BITACORA.md`—. Este archivo no es un histórico: es lo que falta.

---

## 1 · ~~`catalogHome` promete un catálogo que puede estar vacío~~ — **resuelto el 3 de septiembre de 2026**

Se borra el contenido y se conserva el número, por el mismo motivo que el 12: se cita desde la
bitácora y renumerar rompería las referencias. La resolución está en `BITACORA.md` §7.

**Lo único que no era de este pendiente y sigue vigente:** `crmHome` declara `'con-contenido'`
fijo y **está bien que lo haga**. Lo que promete —«entra o crea una cuenta»— es cierto siempre;
no hay un listado detrás que pueda venir vacío. Arreglarlo «por analogía» sería convertir en
condicional algo que no depende de ningún dato.

---

## 2 · ~~El footer público de plataforma no existe~~ — **resuelto el 4 de septiembre de 2026**

Se borra el contenido y se conserva el número, por lo mismo que el 1 y el 12: se cita desde la
bitácora y renumerar rompería las referencias.

Existe `PublicLayout`, que envuelve las cuatro rutas públicas y monta el pie; `cmsFooter` es su
primer contribuyente y consume la API de Social Links que ya estaba lista y sin montar.

**Lo que este pendiente advertía y sigue vigente** está abajo, en el 18: el hueco de
`PROTOCOLO-DISENO` §3 no se cerró por entregar el footer. Se cerrará el día que el protocolo
diga quién encarga las superficies de plataforma.

---

## 4 · M05a Servicios — existencia **CERRADA**: ratificada por JP el 26/09/2026

> **Registrado el 04/10/2026.** JP ratificó el 26/09/2026 que M05a existe como módulo propio
> (`docs/modules/services/DECISIONES-PREVIAS-M05a.md` §3). La pregunta de si existe queda cerrada.
> Lo que sigue se conserva como antecedente. **Siguen vivas** las preguntas de la visita al
> mostrador —ya no deciden si M05a existe, pero informan su diseño— y los datos administrativos de
> Bsale, que no dependen de M05a.

**Qué pasa.** Los dos ejemplos que la arquitectura da de M05a —anillado e impresión— **ya
funcionan como productos de M01** (`scripts/demo/datos.mjs:238` y `:248`), con precio nulo → «A
consultar» y unidad libre. Y M01 fue diseñado para admitirlos: `Product.cs:71-72` dice que
`SaleUnit` es texto libre porque «una lista cerrada dejaría fuera a los restaurantes **y a los
servicios**».

**Qué falta para decidirlo.** Observación de mostrador, no análisis. La pregunta que lo bloquea es
`GUIA-OBSERVACION-MOSTRADOR.md:70`, añadida el 25 de agosto de 2026 bajo «El precio» precisamente
porque faltaba:

> *«El precio de un servicio —anillado, impresiones—. ¿Sale de una lista fija o de la cabeza de quien
> atiende? ¿De qué depende: hojas, tamaño, color, tapa? ¿Hay tramos por cantidad o es lineal?»*

La de `:63` —«¿se cobran igual que un producto? ¿cómo se cuenta la cantidad?»— sigue en pie y es
complementaria: aquélla pregunta por el mostrador, ésta por el precio.

**En esa misma visita se completan los datos administrativos de Bsale:** certificado, costo, volumen, series y correlativos —preguntas 7 a 10 de `GUIA-OBSERVACION-MOSTRADOR.md`. No necesita una salida separada: la evidencia es la misma visita.

**Disparador (superado en cuanto a la existencia).** La visita al mostrador. Antes de la
ratificación, con esas respuestas se iba a decidir si M05a se construía, si bastaba una extensión de
M01 o si el requisito se resolvía en presentación. Esa elección ya no está abierta.

**Detalle.** `docs/modules/services/DECISIONES-PREVIAS-M05a.md` — las dos decisiones de
arquitectura y la de existencia están cerradas ahí.

---

## 5 · M18 Campaña Escolar — MVP implementado en la rama de trabajo

**Qué pasa.** Salió de M07 —donde `BITACORA.md:781` la había aparcado el 15 de agosto— porque no
es contenido publicado: es una **operación de temporada** con personal atendiendo listas, ofertas
aplicándose y agentes de IA previstos.

**Decisión del 29/11:** texto genérico con asociación opcional a una presentación del catálogo al cotizar. No se obliga al cliente a identificar productos. Implementados SPEC, esquema, API y pantallas de temporadas, listas y atención. El recorrido persistente llegó a entrega el 30/11. Véase `modules/school-campaign/SPEC.md`.

**Disparador pendiente:** retomar la comprobación visual y la certificación integral cuando se habilite el navegador y JP retome esa fase. Reconocimiento de imágenes e IA quedan fuera del MVP; no bloquean la recepción de listas escritas.

---

## 6 · `b2b.quotes` — la referencia polimórfica de fase 2

**Qué pasa.** Una cotización nace de `special_order_leads` **o** de `institution_requests`. Hoy se
resuelve con dos columnas nulables excluyentes y un `CHECK`. Funciona.

**Qué queda abierto.** Si aparecen más orígenes cotizables, dos columnas no escalan. **No se
decide ahora**: sin un tercer caso real sería inventar.

**Disparador.** El tercer origen cotizable, o el SPEC de `quotes` de fase 2.

**Detalle.** `docs/modules/b2b/SPEC.md`, tabla `b2b.quotes` del §4 —donde vive `ck_quotes_origen`—
y la última fila del §10.

---

## 7 · ~~¿Está M11 Pagos en la fase correcta?~~ — **resuelta el 26 de agosto de 2026**

Se decidió que no: M11 se queda en Fase 4 y M03 abre con Yape y efectivo. Está abajo, en «Resueltos
recientemente», con la restricción que deja para el SPEC de M03.

**El número no se reutiliza y los de abajo no se renumeran.** Hay referencias a estas entradas desde
`ARQUITECTURA_MODULAR.md` y desde los documentos de M07, y un número que cambia de dueño es peor que
un hueco: el hueco se ve, la referencia movida no.

---

## 9 · Cerrado sin resolver: cómo llegó `cms` a la base del MVP (21 ago 2026)

El 21 de agosto apareció una fila del módulo `cms` en `core.modules` de `sillar_dev`, la base de
la demostración. La escribió el sincronizador de módulos de un binario que declara `cms`, o sea
el de M02, apuntando a la base equivocada.

**Estado: mecanismo probado, causa sin establecer. Contenido pero no resuelto.**

- **Contenido:** la fila se borró con el host parado, y el arranque volvió limpio. No hacía daño
  —la pantalla de módulos itera sobre el binario, no sobre las filas (`ModuleActivationService.cs:88`),
  así que nunca hubo tarjeta rota— pero dejaba un aviso permanente en cada arranque, y un aviso
  permanente sobre algo que no se va a arreglar entrena a la gente a ignorar los avisos.
- **Mecanismo probado:** una variable `ConnectionStrings__Default` heredada del entorno gana
  sobre el `.env`, en silencio. M02 lo demostró. **Pero demostrar que un mecanismo puede producir
  el efecto no demuestra que produjera éste.**

**Por qué cada vía está cerrada** — que no es lo mismo que no haber dado nada:

| Vía | Por qué se cierra |
|---|---|
| ¿Lo escribió nuestro binario? | **No pudo.** `main` nunca declaró `cms`: `git log -S "cms"` da tres commits y ninguno añade un módulo —documentación, un ejemplo en Markdown y un `WHERE nspname IN (…)`—, y hoy no hay ningún `"cms"` en C# |
| ¿Cayó `DotEnv` al directorio de trabajo? | **No.** El `.env` de M02 existía veintitantas horas antes de la fila, así que la primera búsqueda —la del árbol del binario— encontraba el suyo |
| Los registros de PostgreSQL | **Cubrían la ventana y no contenían nada.** `log_connections`, `log_disconnections` y `log_statement` estaban en `off`/`none`: una conexión que escribe una fila sin error no dejaba rastro. **No se perdió la prueba: no se tomó.** Corregido para la próxima |
| El historial de PowerShell | **No puede verlo.** PSReadLine solo graba consolas interactivas, y los dos agentes lanzan `powershell.exe -NonInteractive`. Cero coincidencias de `ConnectionStrings`, y la última escritura del archivo es de once horas antes del incidente pese a decenas de comandos por medio |
| El entorno de M02 hoy | Sin ninguna variable así definida, ni de usuario ni de máquina. La consola de aquel día ya no existe |

Lo que queda hecho: el registro de conexiones encendido en desarrollo
(`docker-compose.yml:22-25`) y el arranque diciendo de qué `.env` cargó, a qué base apunta y qué
claves le ganó el entorno. **La próxima vez habrá rastro.**

Y una propuesta sin hacer: que cada árbol ponga su propio `Application Name` en la cadena de
conexión. Desde el anfitrión todas las conexiones llegan con la misma IP de pasarela
—`172.18.0.1`—, así que el origen no distingue procesos; el nombre de aplicación sí lo haría, y
sale gratis.

**Disparador.** La próxima fila de módulo que aparezca sin que nadie la escriba. **Esa vez sí habrá
rastro**: el registro de conexiones quedó encendido en desarrollo (`docker-compose.yml:22-25`) y el
arranque dice de qué `.env` cargó, a qué base apunta y qué claves le ganó el entorno.

---

## 10 · ~~Defecto abierto: la auditoría enseña identificadores~~ — **resuelto el 3 de septiembre de 2026**

Se borra el contenido y se conserva el número, como el 1 y el 12: renumerar rompería las
referencias. **El `test.fail` de `transversal.spec.ts` ya no existe**; esa prueba es una
afirmación normal. La resolución está en `BITACORA.md` §7.

---

## 12 · ~~Riesgo abierto: el cajón del producto tras asociar una imagen~~ — **resuelto el 3 de septiembre de 2026**

Se borra el contenido y se conserva el número: se cita desde `BITACORA.md` §7 y desde el propio
arnés, y renumerar el resto rompería esas referencias. La resolución está en `BITACORA.md` §7.

---

## 13 · Los sueltos que siguen vivos

Las filas cerradas que venían de la bitácora salen de aquí: su resolución ya está
registrada donde corresponde y `PENDIENTES.md` no es un histórico.

| Pendiente | Estado y disparador |
|---|---|
| **La búsqueda no encuentra por prefijo** | La decisión técnica ya está tomada: `COLLATE "C"` + trigram; no se vuelve a investigar desde cero. **Disparador:** la próxima unidad que toque servicios de M01, o antes de mostrar el catálogo a una clienta; lo que ocurra primero |
| **El paquete lleva código de módulos no licenciados** | Es una decisión de licenciamiento, no un arreglo aislado de navegación o portada. **Disparador:** cuando se decida el modelo de licencias; esa decisión llega al líder con la segunda clienta |
| **Conservar el stack e2e cuando haga falta diagnosticarlo** | `E2E_KEEP_STACK` solo se justifica cuando el desmontaje impida inspeccionar un fallo. **Disparador:** la primera vez que haya que reproducir desde cero un fallo e2e por falta de evidencia posterior |
| **Tu `.env` local está desfasado** | La formulación histórica ya no basta después de identidad derivada y `scripts/estrenar.mjs`, pero eso no autoriza a cerrar por analogía la condición general. **Disparador:** antes de reutilizar un `.env` existente en una instalación fuera de nuestras máquinas; ahí se decide si `estrenar.mjs` ya cubre el caso o si queda una regla explícita de sincronización |
| **Tipografía y logo de SILLAR** | La paleta está validada; lo demás queda para producto público. **Disparador:** antes de publicar el sitio |
| **Dominio del producto** | Sin registrar. **Disparador:** antes de publicar el sitio |
| **Nombres comerciales de las ediciones** | No bloquean código; son etiquetas de venta. **Disparador:** antes de publicar el sitio |

Aplazados por decisión, no pendientes: retención de auditoría, vectoriales en medios,
permisos granulares, vencimiento de licencias, marca blanca.

---

## 15 · ~~La ubicación del negocio está entregada, pero no se enseña~~ — **resuelta el 19 de septiembre de 2026**

Se conserva el número porque el cierre de Fase 1 ya la referencia. La premisa que le
daba nombre dejó de ser cierta: dirección, referencia, mapa y horario **se enseñan**,
y no en una superficie propia sino donde tenían que estar desde el principio —junto al
resto del contacto público.

La superficie que faltaba la aporta CORE como contribución al pie
(`frontend/src/modules/core/coreFooter.tsx:26-29`), con los valores leídos de los
ajustes públicos (`frontend/src/platform/publicContact.ts:35-50`) y pintados por un
único componente compartido (`frontend/src/platform/PublicContactDetails.tsx`), que es
el mismo que usa `/contacto`
(`frontend/src/modules/crm/pages/ContactPage.tsx:77-84`). Un negocio que compró
solamente el catálogo sigue teniendo pie con su dirección: era el supuesto que abrió
esta entrada y se cumple porque la contribución es de CORE, no del CMS.

La frase que dejó esta entrada sigue valiendo para la siguiente que aparezca:
*prometido y sin dueño es la peor de las dos formas de no existir*, y **entregado y sin
enseñar es peor todavía** — porque nadie lo echa en falta en la base de datos.

Entró en `main` con `294bb7944252f0b52d5c1873e54c76b16bb3157d`. Qué se publica, qué no
se publica y qué verde lo autorizó están en `BITACORA.md` §7.

---

## 17 · ~~El vocabulario de auditoría pertenece a cada módulo~~ — **resuelto el 10 de septiembre de 2026**

Se conserva el número porque ya forma parte de las referencias del cierre. La decisión quedó materializada en **cuatro contribuciones frontend**: CORE, M01, M02 y M04. La plataforma las compone sin conocer las etiquetas concretas y `AuditPage.tsx` dejó de ser propietario del vocabulario.

Con los cuatro módulos activos se conservan exactamente las mismas veinte asociaciones —CORE 7, M01 5, M02 5 y M04 3—. Si un módulo está desactivado, sus tipos históricos degradan deliberadamente al código técnico; los duplicados no tienen ganador silencioso y la señal de conflicto queda reservada al desarrollo.

La implementación y su costura de verificación entraron en `main` con `576fc7f3e843c0ce061ae72d030a8ce0781f3cd0`. La focal `test:audit-vocabulary` quedó incorporada a `[1/6]` antes del `typecheck`, pasó 14/14 y la puerta canónica completa pasó 6/6. La evidencia durable queda en `BITACORA.md`.
---

## 18 · El pie de plataforma no tiene tratamiento visual

**Esta entrada abrió con cuatro puntos y tres están cerrados.** Se dejan nombrados,
con lo que cerró cada uno, porque la entrada se cita entera desde la 2 y desde
`PENDIENTES-CLASIFICACION.md`, y porque el detalle importa: ninguno de los tres lo
cerró diseño.

**1 · El protocolo no tenía forma de encargar una superficie de plataforma. Cerrado el
20 de septiembre de 2026.** JP aprobó la opción A: corregir el protocolo ahora, en
lugar de pasar el encargo a mano y dejar el agujero abierto para la siguiente
superficie. Está escrito en `PROTOCOLO-DISENO.md` §3, «Superficies de plataforma». Era
el punto que bloqueaba a los otros tres, y por eso iba primero.

**2 · WhatsApp abre una conversación, no un perfil. Cerrado por producto.** Ya no se
enseña como una red más junto a Instagram y TikTok: aparece como **botón que nombra lo
que hace** y como **dato de contacto** al lado del teléfono y del correo
(`frontend/src/platform/PublicContactDetails.tsx:15-29`). Y tiene una sola fuente:
`whatsapp_number` de CORE manda, y el enlace heredado del CMS **deja de publicarse
cuando ese existe** en vez de competir con él
(`frontend/src/modules/cms/cmsFooter.tsx:69-76`). Dos destinos publicados que pueden
discrepar no son una redundancia: son un número equivocado esperando su turno.

**4 · El selector de categorías N:M con principal. Cerrado como decisión, no como
trabajo.** JP lo aprobó tal cual está el 20 de septiembre de 2026. Lo que hay hace lo
que la entrada pedía: varias categorías, una principal elegida solo entre las marcadas,
**promoción automática y anunciada** cuando se quita la principal
(`frontend/src/modules/catalog/components/CategoryAssigner.tsx:60-85`) y validación en
el backend, que rechaza una principal que no esté entre las asignadas
(`backend/Sillar.Modules.Catalog/Services/ProductService.cs:297` y `:525`). **Deja de
ser prerrequisito del paso 4 de M01.** Una sustitución visual futura sería una mejora,
no un bloqueo de Fase 1: la regla del paso 3.5 existe para que no se invente la
interacción desde código, y esta interacción ya está decidida y revisada.

**Lo que sigue vivo — 3 · el pie no tiene tratamiento visual.** Hoy es un borde
superior, una lista de enlaces de texto y una sección de contacto con estilos mínimos
(`frontend/src/platform/platform.css`). Es honesto —cada enlace dice a dónde lleva— y
deliberadamente sin iconos: no se añade una dependencia de iconos por cinco enlaces ni
se dibujan a mano logotipos que son marcas de otros. Pero es lo mínimo para que exista,
no una decisión de diseño. **Lo que cambió es que ahora se puede encargar**, que es
justamente lo que el punto 1 impedía.

**Disparador.** Cuando diseño se reactive, como superficie de plataforma y con los
módulos activos nombrados en el encargo: el mismo pie con solo CORE y con CORE más el
CMS no es la misma pantalla.

---

## 19 · ~~El verde de main no está registrado~~ — **resuelto el 10 de septiembre de 2026**

Se conserva el número para no romper referencias. La regla ya se aplicó a los dos movimientos posteriores al último registro: `d409c0e → 2d22ecf` y `2d22ecf → 576fc7f`.

Cada fast-forward queda acompañado en `BITACORA.md` por el commit probado y por el verde que lo autorizó. No se repitió una corrida únicamente porque el mismo árbol pasara a llamarse `main`: la evidencia pertenece al árbol integrado, no al nombre de la rama.
---

## 21 · H23 — el estado del sistema y lo que decían los registros no coincidieron una vez · **INCIERTO / DIFERIDO**

**Qué pasó.** Una discrepancia entre el estado efectivo del sistema y lo que indicaban
los registros. No se reprodujo después, y no se midió la causa.

**Por qué no dice «resuelto» ni «no reproducible».** «Resuelto» afirmaría una causa que
nadie comprobó. «No reproducible» suena a cerrado y es lo mismo con mejor cara: dice
que se buscó una vez, no que no exista. Lo único cierto es que quedó **incierto**, y
darlo por bueno sin volver a mirarlo es la barrera que calla de `BITACORA.md` §4 —
indistinguible de una que funciona hasta el día que hace falta.

**Disparador, y es explícito a propósito:** *reabrir inmediatamente si vuelve a
aparecer una discrepancia entre el estado efectivo del sistema y lo que indican los
registros.* No hace falta que sea el mismo síntoma ni el mismo componente. La segunda
ocurrencia es la que convierte una rareza en un defecto, y es además la que trae la
evidencia que la primera no dejó — por eso el disparador es la aparición, no una fecha.

**El número.** Se abre con el 21 porque el 20 se propuso y se disolvió sin llegar a
existir aquí (`PENDIENTES-CLASIFICACION.md` §F). Los números no se reutilizan.

**Y lo que esta entrada deja a la vista.** Hasta ahora «H23» no significaba nada dentro
de `docs/`: el catálogo de hallazgos H01–H29 se usó entero para cerrar la Fase 1 y
**ningún documento de este repositorio lo recoge** — los códigos solo aparecen en
código y pruebas, como `e2e/tests/h29-navegacion-estrecha.spec.ts` o
`scripts/verificar.mjs:2002`. Mientras eso siga así, esta entrada es la única forma de
volver a encontrar H23 el día que reaparezca, y queda para el líder decidir lo
general: o el catálogo entra a `docs/`, o cada hallazgo que no se cerró necesita su
entrada como esta.

---

## 22 · Releer la regla de patrones sobre colaciones no deterministas al cambiar PostgreSQL

**Qué pasa.** La regla actual nació de un comportamiento comprobado en PostgreSQL 16: determinadas
operaciones de patrones sobre las colaciones ICU no deterministas del proyecto fallan con
`SQLSTATE 0A000`. Ese error es hoy parte de la barrera que impide usar accidentalmente una
expresión incompatible.

PostgreSQL 18 cambia una parte de esa premisa: admite `LIKE` sobre colaciones no deterministas.
Eso **no permite borrar ni invertir la regla en bloque**. `ILIKE` y las expresiones regulares
tienen comportamiento distinto, y además algunas ubicaciones usan `COLLATE "C"` no solo para
evitar el error sino también como parte de expresiones e índices concretos. La revisión tiene que
hacerse ubicación por ubicación.

**Ubicaciones a releer, verificadas sobre `b3bf5b6`:**

- `backend/README.md:350` — formula la regla general para búsqueda por patrón.
- `docs/modules/crm/DATOS.md:427` — registra el `0A000` de `LIKE/ILIKE` sobre `email`.
- `docs/modules/crm/DATOS.md:442` — aplica la restricción a `full_name`.
- `docs/modules/crm/DATOS.md:450` — la usa al justificar `crm.spanish_unaccent`.
- `docs/modules/catalog/DATOS.md:179` — incluye tanto expresiones regulares (`~`) como
  `LIKE/ILIKE`; por eso no se puede trasladar automáticamente un cambio de `LIKE` al resto.
- `docs/modules/crm/BITACORA-M04.md:147` — registro fechado de lo que era cierto con
  PostgreSQL 16. **Se relee como evidencia histórica; no se reescribe.**

**Disparador.** Cada vez que cambie la versión de PostgreSQL en **cualquier entorno**, incluida
una instalación real. La revisión forma parte del cambio de versión, no de una limpieza
documental posterior.

**Qué hacer ese día.** Comprobar en la versión nueva cada ubicación y decidir si su regla sigue
en pie. Si una regla de proyecto debe conservarse pero el motor ya no falla con `0A000`, necesita
una **barrera propia y verificable**: no se puede seguir contando con un error del motor que ya
no ocurre como única protección.

**No hacer ahora.** No se cambia `COLLATE "C"`, `pg_trgm`, la búsqueda textual, los `CHECK`, las
expresiones regulares ni ninguna consulta. Este pendiente existe precisamente para que esas
decisiones se revisen con evidencia del motor que vaya a usarse.

---

## 23 · PostgreSQL de producción — **DECIDIDO: versión mayor 16**

**Decisión del líder técnico, 21 de septiembre de 2026 — America/Lima:** las instalaciones de
producción usan **PostgreSQL 16**, la misma versión mayor que desarrollo y pruebas.

**Regla de actualización.** No se cambia de versión mayor de PostgreSQL sin ejecutar antes la
revisión de §22, porque las reglas y barreras que dependen del comportamiento del motor tienen
que releerse contra la versión que realmente se vaya a desplegar.

**Qué fija esta decisión.** La versión mayor: **16**. No fija la variante concreta de imagen.

**Discrepancia que sigue registrada, no resuelta:** `ADR-006-entorno-de-desarrollo.md:30`
especifica `postgres:16-alpine`, mientras `docker-compose.yml:3` usa `postgres:16`. Ambas son
PostgreSQL 16; decidir entre `16-alpine` y `16` es otra cuestión y esta decisión no la resuelve.

**Estado.** La pregunta de versión de producción queda cerrada. La discrepancia de imagen se
conserva como evidencia y no se corrige en esta unidad.

---

## 24 · Una instalación existente no tiene una ruta de actualización para las migraciones nuevas

**Qué pasa.** El repositorio sabe aplicar las migraciones de todos los módulos desplegados durante
la instalación inicial, pero no tiene hoy una ruta operativa equivalente para actualizar una
instalación ya existente.

La evidencia verificada sobre `986b8cb` es:

- `backend/Sillar.Core/Setup/InstaladorDeModulos.cs:21` declara que el instalador que orquesta
  migraciones **solo se usa desde `POST /api/setup`**.
- `backend/Sillar.Api/Program.cs:126-142` monta `POST /api/setup` únicamente en modo instalación;
  una instalación completada conserva solo `GET /api/setup/status`.
- En `backend/Sillar.Core/Services/SetupService.cs`, la llamada a
  `instalador.PrepararAsync(...)` está en torno a `:169` y la comprobación de una instalación ya
  existente en torno a `:181`. Esas líneas por sí solas no demuestran el alcance: la barrera real
  es que ese servicio se alcanza desde la ruta de instalación que desaparece en modo normal.
- `backend/Sillar.Api/Modularity/ModuleBootstrapper.cs:233-258` permite aplicar migraciones al
  arrancar solo en desarrollo, y esa vía corresponde a CORE; fuera de desarrollo las rechaza.
- `backend/Sillar.Core/Services/ModuleActivationService.cs:175-196` comprueba que exista el
  schema al activar, pero no comprueba que estén aplicadas todas las migraciones del módulo.

**Riesgo.** Una instalación puede tener ya el schema de un módulo y recibir un binario que espere
una migración posterior. Esa instalación pasa la guarda de existencia del schema y puede fallar
más tarde al usar código que dependa de la migración pendiente. Es la misma clase de fallo tardío
que H28 obligó a evitar para el caso de schema ausente, pero aquí el schema sí existe.

**Disparador.** La **primera actualización de una instalación real**.

**Decide cómo resolverlo:** el **líder técnico**. Hace falta decidir cuál es la ruta explícita de
despliegue/actualización que aplica, verifica y deja trazabilidad de las migraciones pendientes de
todos los módulos desplegados.

**No hacer ahora.** No implementar esa ruta, no migrar al arrancar en producción y no relajar la
guarda de activación.

---

## 25 · ~~¿Sigue vigente «M11 no antes que M09»?~~ — **RESUELTA por JP el 04/10/2026**

M09 Inventario fue movido a **SILLAR ERP**, mientras M11 Pagos permanece en **SILLAR WEB** como
pasarela de pago en línea. La duda era si la condición histórica de orden debía sobrevivir a esa
separación de productos.

**Decisión formal de JP: no. M11 no espera a M09.**

- M09 **no es dependencia dura** de M11.
- M09 **no es dependencia blanda** de M11.
- M09 **no es requisito previo de construcción** de M11 v1.
- M11 continúa dentro de SILLAR WEB según su roadmap.
- No se añade `inventory` a `HardDependencies` ni a `SoftDependencies`.
- Si aparece en el futuro un caso real en el que M11 necesite inventario, se especificará entonces
  como una integración nueva; esta decisión no la anticipa.

**Consecuencia documental.** La frase histórica «M11 no antes que M09» deja de ser una condición
vigente. No se reinterpreta ninguna decisión distinta: M09 sigue perteneciendo al ERP y M11 sigue
siendo la pasarela de SILLAR WEB.

---

## 26 · `core.admin_users.email` tiene el mismo hueco de blancos en los bordes

**Qué pasa.** La aplicación recorta el correo administrativo antes de escribirlo:
`AdminUserService.cs:70` usa `request.Email!.Trim()` y `SetupService.cs:220` usa
`admin.Email!.Trim()`. Sin embargo, en la base `core.admin_users.email` solo tiene la barrera
`ck_admin_users_email_not_empty`; no existe todavía una restricción equivalente a la decidida
para `crm.customers.email` que haga a PostgreSQL autoridad también frente a escrituras que
salten la aplicación.

**Riesgo.** Una escritura directa, importación o ruta futura que no pase por esos dos `Trim()`
puede guardar un correo con blancos al principio o al final y dejar una semántica distinta entre
aplicación y base.

**Disparador.** **Antes de la primera instalación real.**

**Decide/corrige:** CORE, fuera del cierre de M04. La regla deberá comparar bajo una colación
determinista y no debe limpiar datos existentes automáticamente: si hubiera filas incompatibles,
la decisión sobre esos datos corresponde a una persona.

**No hacer dentro de M04.** No se modifica `core.admin_users`, sus migraciones ni sus servicios
en esta unidad.

---

## 27 · M02 — posible inestabilidad E2E bajo presión de memoria (RIESGO RESIDUAL · DISPARADOR CUMPLIDO)

**Creación:** 27/09/2026, America/Lima. **Última revisión de esta entrada:** 2026-10-15, America/Lima.
**Código verificado al abrirla:** `2e6c72151a7046aad8269acbe2e5e4bff8f452cf`. **Evidencia histórica:** `docs/modules/cms/evidencias/QA-B-INDICE-20260927.md` (commit documental `2191150`).

**Observado y limitado el 27/09:** La primera puerta local tuvo 157 E2E aprobadas y 2 fallidas: la prueba que entonces se registró como `catalogo.spec.ts:209` y `[M02-C32]`. Sus originales desaparecieron al reiniciarse la sesión; solo sobreviven los hashes registrados por Claude B. Una segunda puerta se interrumpió por agotamiento de memoria. Ese número de línea se conserva únicamente como referencia histórica: **no es el identificador durable del disparador**.

**Identificador durable del disparador:** la prueba cuyo nombre es `Con M01 desactivado no queda entrada de menú, ni ruta viva, ni hueco en el inicio`, en `e2e/tests/catalogo.spec.ts`, o `[M02-C32]`. La medición del colíder del 15/10 comprobó que esa prueba está en la línea 210 tanto en `origin/main` como en `origin/qa/m08-repair-6de6-20261012`; §27 la había citado como línea 209 sobre `2e6c7215`. El desplazamiento ocurrió antes del `main` actual, **no** por los trece commits de reparación de M08. Desde esta revisión el disparador se nombra por el nombre de prueba, que sobrevive al movimiento de líneas.

**Revalidación posterior histórica:** Con memoria liberada y monitorizada, la puerta completa sobre el mismo SHA del 27/09 finalizó 6/6 y Playwright 159/159, sin fallos, inestables ni omisiones; C21, C32 y el ciclo obligatorio aprobaron. Esa ejecución verde no demuestra que no exista un defecto intermitente.

**Disparador cumplido el 14/10/2026:** La segunda y última canónica autorizada de M08 sobre el tree `6de2517370b0e5c257e4926a57260ecd090edaad` volvió a fallar en `Con M01 desactivado no queda entrada de menú, ni ruta viva, ni hueco en el inicio`; agotó su `test.setTimeout(180_000)` porque la SPA no volvió a montar tras activar B2B. Se conservaron logs, trazas, `error-context`/DOM diagnóstico y 217 muestras de memoria/Chromium/FD fuera del scratchpad.

**Capacidad medida, sin cierre automático por entorno:** durante la etapa 6 la memoria disponible llegó a 111304 kB con swap 0; cerca del artefacto de esta prueba había 377756 kB disponibles. Esa presión explica que una ejecución pueda agotar timeouts, pero §27 prohíbe usarla para declarar resuelto el riesgo o negar un defecto intermitente. **Queda obligatorio un diagnóstico reproducible propio de esta prueba**, con memoria medida y límite declarado; no es una nueva canónica de M08.

**Evidencia del disparo:** `/var/tmp/sillar-m08-a15-tree6de-second-final-canonical-20261014-152625.tar.gz`, SHA-256 `cc670b69ab9d1a77e1ba1e77a2cc39cf4dc0842774551e83b095f4e45434a401`. El cierre durable del candidato y la receta por tree están en `docs/integracion/CIERRE-M08-CERTIFICADO-EN-CONTENIDO-20261015.md`.

**Vigía de memoria, todavía no implementado:** sigue vigente la propuesta de incorporar a `scripts/verificar.mjs` un vigía que registre memoria y, ante un umbral de seguridad acordado, interrumpa ordenadamente la puerta preservando artefactos. El vigía externo usado en QA no debe presentarse como protección de `main`.

**Responsable de seguimiento:** Infra QA; Integración conserva el expediente y escala cualquier decisión de política por la jerarquía normal. **Estado:** DISPARADO — diagnóstico reproducible pendiente.

---

## 28 · Evidencia de desmontaje de esquema confundible con evidencia de desmontaje de módulo (RIESGO DE CRITERIO)

**Creación:** 27/09/2026, America/Lima. **Última revisión de esta entrada:** 2026-09-27 15:45:30 -0500 (America/Lima).
**Base verificada:** `3758b6e3a9367bde8a262b4efd9f6927343aa1cd` (rama `integration/m04-contrato-snapshot`). **Escrita por:** Claude Code D, como escritor único de costuras en este turno, a petición del colíder.

**Disparador:** «Al revisar los criterios de cierre de cualquier módulo ya cerrado».

**El riesgo.** Hay dos cosas distintas que se pueden llamar «desinstalar»:

- **Desmontar el esquema:** borrar y recrear las tablas del módulo sin tocar las de los demás. Se
  acredita con pruebas de persistencia, sin aplicación.
- **Desmontar el módulo:** desactivarlo desde la plataforma, desinstalarlo, reinstalarlo y
  activarlo, comprobando lo que ve una persona —menú, rutas, portada, enlaces— y que los demás
  módulos siguen en pie.

El criterio de cierre de `CLAUDE.md` («se puede instalar y desinstalar sin romper nada… si al
desactivarlo aparece un enlace roto, una ruta muerta, un hueco visual…») exige el segundo. Una
evidencia del primero puede leerse como si acreditara el segundo, y no lo hace.

**De dónde sale.** Al contrastar las pruebas de M04 `Test12_eliminar_schema_crm_no_toca_core_ni_catalog`
y `Test13_reinstalar_crminitial_sobre_schema_limpio_funciona` (`CrmPersistenceTests.cs:333` y `:414`)
con el criterio 16 de su cierre («Se desinstala M04 y CORE y el catálogo siguen enteros; se
reinstala y arranca», `docs/modules/crm/CIERRE-M04-PROPUESTA.md:37`): las dos acreditan el esquema.
En `e2e/tests/` no había un spec del ciclo de M04 como módulo; los que lo desactivan
(`aa-vacios.spec.ts:250`, `contenido.spec.ts:848`) lo hacen como medio para vaciar la portada, sin
comprobar que desaparezcan sus rutas y su navegación. Para M04 se añade
`e2e/tests/zz-z-m04-ciclo.spec.ts` en la rama indicada arriba.

**Lo que no se afirma.** **No se ha verificado** si CORE o M01 tienen un vacío semejante; conviene
examinarlo con el disparador. Puntos de partida, sin veredicto: `e2e/tests/zz-desmontaje.spec.ts`
contiene «Desactivar M01 no borra nada, y al volver el catálogo está donde lo dejaron» y
`zz-instalacion.spec.ts` contiene «El schema catalog se elimina sin llevarse nada de core»; y para
CORE hay que decidir primero qué significa el ciclo en la plataforma misma.

**Lo que no se reabre.** El cierre histórico de M04 y su `SPEC.md` no se tocan por esta
observación.

**Responsable de seguimiento:** Integración. **Estado:** ABIERTO hasta el próximo repaso de
criterios de cierre de un módulo cerrado.

---

## 29 · `InProcessEventBus` no es una garantía de entrega entre módulos

**Hallazgo previo.** El bus en proceso puede perder eventos y por tanto no garantiza que un
consumidor durable reciba cada hecho.

**Consecuencia material — 06/10/2026, America/Lima.** El hallazgo dejó de ser teórico durante el
Paso 1 de M05b. La primera propuesta contemplaba eventos de transición para M06. El líder técnico
decidió que eso es incorrecto porque M06 depende duro de M05b y necesita la historia completa.

La arquitectura quedó:

- M05b cambia estado y escribe historial en una única transacción;
- M06 lee el historial por contrato;
- M06 llama una operación M05b cuando necesita provocar una transición;
- el bus queda reservado para avisos opcionales.

**El bus nunca es el camino por el que viaja un hecho que alguien necesita; es el camino por el que viaja un aviso.**

**Disparador.** Antes de diseñar cualquier integración donde otro módulo **necesite garantizar**
que recibió un hecho. En particular, releer esta entrada antes de:

- cualquier garantía futura de M10;
- cualquier reacción durable de M11;
- cualquier nuevo consumidor que no pueda reconstruir la verdad leyendo al dueño.

**No hacer ahora.** No reemplazar globalmente `InProcessEventBus`. No implementar una cola general
“por si acaso”. El patrón depende de la necesidad:

- si puede releer la verdad → lectura;
- si necesita entrega durable asíncrona → decidir mecanismo durable;
- si solo es aviso → bus puede bastar.

---

## 30 · Convergencia multinodo de prioridad y plazo en M06

**Pendiente.** Las tablas propias de M06 serán replicables. Dos nodos pueden modificar de forma
concurrente la prioridad o el plazo operativo de una misma tarjeta y producir dos valores válidos
localmente sin una política ratificada que determine cuál converge.

**Consecuencia.** M05b no resuelve este conflicto: es dueño del estado y su historial, no de la
prioridad ni del plazo de seguimiento. M06 tampoco debe inventar ahora “última escritura gana”,
bloqueo global ni una autoridad central. La marca `row_version` conserva material para la futura
sincronización, pero por sí sola no decide el significado del conflicto entre nodos.

**Disparador.** SPEC de M16 Replicación y Sincronización. Allí debe fijarse y probarse la política
de convergencia de las escrituras concurrentes de prioridad/plazo de M06 antes de habilitar su
sincronización real.

**No hacer ahora.** No añadir campos, colas, bloqueos ni dependencias a M05b; no resolver la
política dentro del Paso 1 de M06.

---

## 31 · Paralelismo de la puerta canónica: límite `-m:1` y causa registrada

**Hecho.** En la puerta sobre `253286b914eb98a0ec0c94b95820ac071723b48f`, 81 de 782
pruebas backend fallaron por desconexiones, cancelaciones o timeouts PostgreSQL mientras
varios proyectos creaban y borraban bases efímeras concurrentemente. La corrección
`92ec272a958c575c7a04b30d36cd4064a46b7a78` introdujo `-m:1` en la etapa 5 de
`scripts/verificar.mjs`: los 12 proyectos pasaron a ejecutarse secuencialmente, 782/782
quedaron verdes y las cancelaciones 57014 observadas bajaron de 79 a 0. La evidencia
independiente está en `qa/m05b-m06-92ec272-evidencias`, commit `db07c22`.

**Riesgo.** El límite protege al servidor QA actual, pero deja de someter a presión
conjunta las suites de los 12 proyectos. No prueba que el pool, los checkpoints o el
modelo base-por-prueba escalen sin el límite. Se observó un checkpoint de 93,4 s.

**Disparador.** Cuando cambie PostgreSQL de QA, su capacidad/pool o la forma de crear
bases de prueba, o cuando se incremente sustancialmente el número de suites que hacen
CREATE/DROP DATABASE, revisar si el límite corresponde al arnés o a la capacidad del
servidor y ejecutar una contraprueba controlada antes de relajar `-m:1`.

**No hacer ahora.** No retirar `-m:1`, no inflar los timeouts y no atribuir estas 81
fallas al producto sin evidencia nueva.

---

## 32 · Duración de la puerta canónica con módulos adicionales

**Hecho.** La puerta verde de `92ec272` inició el 08/10/2026 a las 22:59:13 y
terminó el 09/10/2026 a las 00:00:07 (America/Lima): aproximadamente 60 min 54 s,
de los cuales la etapa backend tomó 5 min 31 s y la suite e2e cerca de 52,4 min.
Se acreditaron 782 pruebas backend y 180 e2e sin omisiones.

**Riesgo.** Un aumento del número de módulos o de ciclos físicos puede encarecer la
frecuencia de la certificación y la integración sin mejorar proporcionalmente la señal.

**Disparador.** Cuando la duración canónica alcance tres horas o su crecimiento
comprometa el ciclo de integración, medir el desglose por etapa y diseñar una
estrategia de ejecución que conserve una puerta final completa con cobertura íntegra.

**No hacer ahora.** No omitir suites, desactivar ciclos ni convertir una focal verde en
certificación final.

---

## 33 · Nombres de pruebas en inglés en M05b y M06

**Hecho.** En el candidato certificado permanecen pruebas de ServiceOrders y Tracking
con nombres de métodos mayoritariamente en inglés, contrarios a la norma de trabajo
en español. La QA independiente registró el hallazgo, no lo corrigió y confirmó que
no bloqueaba la integración funcional.

**Disparador.** Antes de implementar el primer conjunto de pruebas de cualquier módulo
nuevo, exigir nomenclatura en español desde el diseño. Cuando se vuelva a tocar por
razones funcionales una suite heredada de M05b o M06, planificar su renombrado en un
delta documental/test separado y sin alterar las aserciones.

**No hacer ahora.** No abrir una corrección cosmética sobre el SHA funcional ya
certificado ni repetir la puerta canónica únicamente por renombrar métodos.

---

## 34 · Infra QA — fiabilidad transversal de la puerta (RIESGO TRANSVERSAL · DECISIÓN JP PENDIENTE)

**Creación:** 15/10/2026, America/Lima. **Origen:** cierre de M08 sobre el tree `6de2517370b0e5c257e4926a57260ecd090edaad`.

**Hecho.** Dos canónicas sobre el mismo contenido devolvieron conjuntos distintos de rojos en la etapa E2E, mientras las etapas 1–5 fueron verdes en ambas. La segunda canónica midió `MemAvailable=111304 kB` con swap 0 en su mínimo y, en otro momento, un renderer Chromium con 4128 descriptores abiertos y 4273 FD Chromium totales. La puerta actual no permite convertir cualquier rojo de etapa 6 en una lectura estable del producto bajo la capacidad de esta máquina.

**Lo que este pendiente NO decide.** No rechaza M08, no fabrica un 6/6 verde, no autoriza integración a `main` y no declara que todos los rojos sean «del entorno». §27 conserva por separado la obligación específica de diagnosticar la prueba de catálogo que volvió a fallar.

**Pendientes de Infra QA, en orden:**

1. Habilitar swap en el equipo de QA y fijar qué puede correr en paralelo durante la etapa 6.
2. Implementar el vigía de memoria de §27: umbral acordado, parada ordenada y preservación de artefactos.
3. Medir el límite real `Max open files` de los procesos renderer Chromium.
4. Evitar que las specs de ciclo hereden el navegador de las ~190 pruebas anteriores; la implementación concreta corresponde al dueño del arnés.
5. Ejecutar el diagnóstico reproducible de `Con M01 desactivado no queda entrada de menú, ni ruta viva, ni hueco en el inicio` exigido por §27; es una focal, no una canónica.
6. Inventariar `ERR_INSUFFICIENT_RESOURCES` como señal probable de recursos, sin convertirla en prueba de entorno: también puede existir un bucle de peticiones.
7. Alinear las firmas de saturación del verificador con los estados actuales del diagnóstico de arranque, incluido `nada-montado`.
8. Guardar la URL/recurso en los errores de consola del fixture; hoy el collector conserva el mensaje pero pierde ese discriminador.
9. Conservar en el resumen de la puerta las cifras de carga, FD y el `N passed` de etapa 6.
10. Incorporar `e2e/unit/` a una barrera canónica: `e2e/package.json` declara `test:unit`; la comprobación independiente ejecutó 8 pruebas verdes, pero ninguna de las seis etapas actuales de `scripts/verificar.mjs` invoca ese comando.

**Disparador de decisión:** antes de abrir M10, M11 y M12, JP debe decidir el tratamiento de esta fiabilidad transversal. El colíder recomienda resolverla antes de abrir los tres frentes; **esa recomendación no se registra aquí como decisión ya tomada por JP**.

**No hacer ahora:** no añadir `retries`, no aumentar `workers`, no partir la suite ni silenciar aserciones para conseguir un verde retrospectivo; no ejecutar una tercera canónica sobre `6de25173…` sin autorización nueva y expresa.

**Responsable:** Infra QA. **Estado:** ABIERTO; tratamiento previo a M10/M11/M12 pendiente de decisión JP.

---

## 35 · Restaurabilidad integral de M05b ServiceOrders

**Procedencia:** sección §34 de `docs/pendiente-restaurabilidad-m05b-20261009`, commit `6b4b5d140ca8fe6f1ea6a00ccbf00335de5ce714`; renumerada para no colisionar con §34 Infra QA de M08.

**Hecho.** La paridad estática del arnés acredita los nueve módulos
reales en binario, migrate, seed y puerta. Las pruebas PostgreSQL de
M05b acreditan su seed y configuración, mientras [M06-CICLO] acredita
la reconstrucción de Tracking conservando ServiceOrders. No se ha
ejecutado una comparación destructiva integral de M05b entre
POST /api/setup y migrate()+seed().

**Comprobación pendiente.** En una base PostgreSQL exclusivamente
efímera, comparar ambos caminos por schema, tablas, historial de
migraciones, claves foráneas aplicables y configuración del seed.
Acreditar también que el arnés detecta una restauración incompleta,
sin declarar PASS por mera existencia de schema.

**Disparador.** Cuando una prueba destructiva necesite reconstruir
M05b, o antes de la primera instalación real; lo que ocurra primero.

**Responsable.** Integración y QA independiente, con el dueño del
módulo para las correcciones que efectivamente se demuestren.

**No hacer ahora.** No bloquear M08, no destruir datos de desarrollo
o producción, no atribuir a [M06-CICLO] una cobertura que no ejecutó
y no repetir una puerta completa sin una razón técnica acreditada.

---

## Resueltos recientemente

*(se borran de arriba y se anotan aquí solo hasta que entren en la bitácora del módulo)*

- **La auditoría ya no enseña identificadores.** (3 sep 2026) Era el 10. La columna «Entidad»
  muestra el tipo en castellano y el identificador completo vive en un `<details>` que se
  despliega a voluntad; el filtro «Usuario» pasó de pedir un número a un desplegable por nombre y
  correo, con los dados de baja incluidos. Había **una segunda fuga por la columna «Resumen»** que
  solo apareció al arreglar la primera. Registrado entero en `BITACORA.md` §7.

- **La portada ya no promete un catálogo vacío.** (3 sep 2026) Era el 1, y su disparador —el
  cierre formal de M02— se cumplió. `catalogHome` pregunta al mismo endpoint público que usa
  `/catalogo` si hay al menos un producto publicado, y declara `'cargando'`, `'vacio'` o
  `'con-contenido'` según la respuesta (`catalog/routes.tsx`). Los casos vacíos viven en
  `e2e/tests/aa-vacios.spec.ts`, que es el único momento de la suite en que el catálogo está
  de verdad vacío. Registrado entero en `BITACORA.md` §7.

  **Nota de verificación — 22 sep 2026.** La frase anterior se conserva porque documenta cómo
  se produjo el error, pero el inventario de cierre M02/M04 realizado por Chat 2 sobre
  `a7416ae` comprobó que **M02 no estaba formalmente cerrado el 3 de septiembre**: al contrastar
  `docs/modules/cms/SPEC.md` §11 quedaron **22 criterios PASS, 0 FAIL y 11 SIN EVIDENCIA**,
  sin una bitácora que demostrara todos los criterios de cierre. Lo que sí se cumplió ese día
  fue el **disparador operativo** usado para resolver este pendiente de la portada en
  `1f620c1`: M02 estaba construido e integrado lo suficiente para ejercer su contribución a la
  portada y cerrar ese comportamiento concreto. Eso no equivale al cierre formal del módulo.

- **El cajón del producto no se cerraba tras asociar una imagen.** (3 sep 2026) Era el 12, y su
  disparador —la tercera aparición— se cumplió en la puerta de la reconciliación. Ya no es un
  riesgo: la carrera está reproducida a voluntad y cerrada. **Una carga de la ficha que ya no es
  la vigente no puede escribir `editing`**, y las rutas que cierran el cajón invalidan lo que
  esté en vuelo antes de cerrarlo (`ProductsPage.tsx`). La prueba que la provoca —reteniendo la
  recarga con `page.route()` hasta después del guardado— está en
  `e2e/tests/imagenes-asociadas.spec.ts`. Registrado entero en `BITACORA.md` §7.

- **M11 Pagos se queda en Fase 4, y M03 no lo espera.** (26 ago 2026) La duda era si el checkout de
  M03 tenía que aceptar tarjeta desde el arranque. **No:** la tienda abre cobrando con **Yape y
  efectivo**, y la tarjeta llega con M11 sin adelantar nada de ella.

  **Lo que queda de esta decisión no es un pendiente, es una restricción del SPEC de M03**, y va
  escrita aquí hasta que ese SPEC exista:

  - **El pago se guarda como hecho consumado** —cuándo, método, referencia y **el nombre** del
    trabajador que lo registró—, **nunca una FK a `core.admin_users`**. Es exactamente lo que ya hace
    `b2b.quotes` y por el mismo motivo: esa tabla no se replica, y el dato que hace falta dentro de un
    año es **quién cobró**, que sobrevive a que la cuenta se dé de baja o se renombre.
  - **El estado del pago y el estado del pedido son dos cosas distintas.** Fundirlos obliga a rehacer
    la máquina de estados **con pedidos reales dentro** el día que entre la pasarela — y es el mismo
    defecto que M04 corrigió con «de baja» y «bloqueada»: **un estado que carga dos significados
    obliga a elegir el peor comportamiento para los dos.**

- **La puerta no era reproducible.** `verificar.mjs` corría las pruebas del backend (`:126`) antes
  de la etapa e2e (`:157`), y dos pruebas de `ReactivacionRedSocialTests.cs:162` exigen la base
  `sillar_e2e`, que solo existe en la etapa 5. No podían correr nunca. El *394/394 con 0 omitidas*
  de la entrega de M02 salió de una corrida con la conexión apuntada a mano, no de la puerta.
  → En construcción: base efímera propia `sillar_verify_*` para la etapa 4.
