# SILLAR — Roadmap Modular

**Creación en Git:** 13 de agosto de 2026, 22:12:40 -05:00 (America/Lima), `f14518e`.
**Última verificación del alcance vigente:** 2026-11-30 00:15 -05:00 (America/Lima), base `e938535` más cambios locales del MVP.

**Mandato vigente desde el 29/11:** terminar un MVP funcional y visible; certificación integral posterior. La rama de trabajo reúne CORE y los doce módulos WEB no aplazados: catálogo, contenido, ventas, clientes, vitrina de servicios, órdenes de servicio, seguimiento, B2B, portal, reportes, asistente y campaña escolar. M11 sigue aplazado y excluido, ERP fuera de alcance, main intacto. Los cierres históricos y su evidencia se conservan abajo; no constituyen una puerta 6/6 del MVP.

**Alcance de los módulos nuevos:** M12 ofrece ayuda editorial con borradores, publicación y consultas sobre respuestas publicadas; no consume un proveedor de IA. M18 recibe listas escritas, aplica ofertas de temporada y permite cotizar, aceptar y atender hasta entrega. Ambas decisiones se documentan en sus SPEC y BITACORA.md. La comprobación visual de estas pantallas está pendiente por bloqueo del control del navegador; los recorridos por API y persistencia sí se ejecutaron.

**Última modificación:** 2026-11-30 00:46 -05:00 — America/Lima (filas de M11, M12 y M18 alineadas con la cabecera del MVP; revisión del líder técnico)
**Última verificación parcial:** 2026-11-30 00:46 -05:00 — America/Lima (filas de M11, M12 y M18, contra el código de la rama de trabajo)
**Commit de código verificado:** `c15320c` (rama `trabajo/cierre-web-20261126`). Las verificaciones del 06/10 se hicieron contra `d26f28a0439a9ac72dbedcc097dd8731b37a27c9`.

**Convención de estado:** ✅ se reserva exclusivamente para **CERRADO**, y en toda fila que lo lleva la explicación empieza por CERRADO. Un cierre propuesto, una entrega en curso o una candidata no llevan ✅.

**Versión:** 2.0 — reemplaza al roadmap BD → Backend → Frontend
**Fecha:** 14 de agosto de 2026

---

## Cómo cambia la forma de trabajar

El roadmap anterior avanzaba por capas: primero toda la base de datos, luego todo el backend, luego todo el frontend. Con la arquitectura modular eso deja de tener sentido, porque un módulo no está terminado hasta que atraviesa las tres capas y se puede activar y desactivar.

El nuevo roadmap tiene **una fase de fundación** y luego **un ciclo idéntico por módulo**.

**Entregas dentro de un módulo.** Un módulo grande se parte en entregas sucesivas, cada una
con su documento en `docs/modules/<código>/ENTREGA-NN-<nombre>.md` que refina el SPEC.
CORE va así: entrega 1, esqueleto y capacidades; entrega 2, instalación y autenticación.

### El ciclo de módulo (5 pasos)

Cada módulo recorre siempre los mismos cinco pasos, en orden:

| Paso | Nombre | Entregable | Dónde se hace |
|---|---|---|---|
| **1** | SPEC | Especificación: propósito, dependencias, tablas, contrato, endpoints, eventos, criterios de aceptación | **Este chat** |
| **2** | DATOS | Diccionario del módulo, ER del módulo, migraciones EF Core, `02_seed.sql`, `99_drop.sql` | Se diseña aquí, se implementa en **Claude Code** |
| **3** | API | Proyecto del módulo, `DbContext`, modelos, DTOs, endpoints, validaciones, Swagger | **Claude Code** |
| **3.5** | DISEÑO | Las pantallas del §9 del SPEC **con sus estados** —vacío, con datos, cargando, conflicto— en claro y oscuro, móvil y escritorio | **JP en Claude Design.** Ver `PROTOCOLO-DISENO.md` |
| **4** | UI | Componentes, páginas, rutas, servicios HTTP, integración con capacidades | **Claude Code** |
| **5** | CIERRE | Documentación del módulo, prueba de montaje y desmontaje, entrega | **Este chat** |

**El paso 3.5 va donde va por dos razones.** Se diseña **después** del 3 porque hasta que el contrato no existe no se sabe qué datos hay que mostrar, y **antes** del 4 porque construir una pantalla que nadie dibujó produce una pantalla que hay que rehacer. Además cae justo cuando Claude Code está parado, y Claude Design consume del mismo cupo (`PROTOCOLO-DISENO.md` §6).

**Criterio de cierre innegociable, igual para todos los módulos:** el módulo se instala y se desinstala sin romper nada del resto del sistema. Si al desactivarlo aparece un enlace roto, una ruta muerta, un hueco visual o un error en el arranque, el módulo no está terminado.

Se mantiene la regla anterior: **no se pasa al siguiente módulo hasta que JP confirme el cierre.**

---

## Fase 0 — Fundación

Es la única fase que no es un módulo. Sin ella no se puede empezar.

| ID | Tarea | Estado |
|---|---|---|
| **F-01** | Repositorio, estructura de carpetas, `.gitattributes`, `.gitignore` | ✅ CERRADO |
| **F-02** | Entorno Docker Compose con PostgreSQL 16 funcionando en Windows | ✅ CERRADO |
| **F-03** | ADRs y arquitectura modular documentada | ✅ CERRADO |
| **F-04** | Material previo archivado **fuera del repositorio** (PRD, diccionario, ER, scripts, prototipo) | ✅ CERRADO |
| **F-05** | `CLAUDE.md` y plantilla de especificación de módulo | ✅ CERRADO |
| **F-06** | Decisión del nombre del producto: **SILLAR** (ADR-007) | ✅ CERRADO |
| **F-07** | Solución .NET base: `Api`, `Shared`, `Core`, contrato `IModule`, orquestador de módulos | ✅ CERRADO |
| **F-08** | Proyecto React base: `shared`, `layout`, `capabilities`, composición de rutas | ✅ CERRADO |

F-06 quedó resuelto antes de escribir código, que era justamente el objetivo: renombrar ahora costó una sustitución de texto.

---

## Fase 1 — MVP comercial · primera instalación

Módulos que entran en la primera entrega, en orden de construcción. El orden respeta las dependencias y prioriza lo que el PRD marca como núcleo: banners, productos y carrito.

| Orden | Módulo | Por qué va aquí |
|---|---|---|
| 1 | **CORE** ✅ | **CERRADO** — commit `73988ce`, 181 pruebas. Todo lo demás se enchufa aquí. Incluye licencias, activación, settings y usuarios admin. |
| 2 | **M01 Catálogo** ✅ | **CERRADO** — 17 de 17 criterios con su prueba. Base del negocio. La búsqueda va por `to_tsvector('spanish', …)` sobre índice GIN, no por `pg_trgm` ni `unaccent`: el nombre lleva colación no determinista y PostgreSQL no admite esas operaciones sobre ella. |
| 3 | **M02 Contenido Web** ✅ | **CERRADO** — dictamen favorable del colíder y autorización de JP, 27/09/2026 (America/Lima); 33/33 criterios y QA local sobre `2e6c721`: barrera 34/34, puerta 6/6, E2E 159/159, C21 y ciclo de desinstalación/reinstalación PASS. Evidencias originales y puerta roja previa declarada en `docs/modules/cms/evidencias/QA-B-INDICE-20260927.md`. Integrado con fast-forward desde `2191150`; el riesgo intermitente queda abierto en `PENDIENTES.md` §27. |
| 4 | **M04 Clientes** ✅ | **CERRADO** en 1.2.0, 02/10/2026 — ver `docs/modules/crm/CIERRE-M04.md`. Original `9f9015b` (19/19 criterios, doble puerta 6/6, registro `711bfba`); 1.1.0, instantánea sin dirección, certificada sobre `37c0fbf`; 1.2.0, identidad mínima, candidata `defebaf` con puerta 6/6, 645 PASS y 0 omitidas (evidencia `c1dcc5b`). Necesario para que Ventas tenga a quién asociar el pedido. **Y la identidad del cliente vive aquí, no en CORE**: `core.admin_users` es del personal —rol obligatorio y restringido a los tres de administración—, así que la cuenta de quien compra es de M04. Verificación de correo E2E mediante Mailpit v1.31.1 solo para desarrollo/pruebas. |
| 5 | **M03 Ventas Online** ✅ | **CERRADO**. Candidata productiva `e4e95e5e74fa93aeb4b9257f5fd427580dfb2ad8`, con evidencia de QA en `6ceb18e84534273d555b3ed73d043f61f3ad9450`. Reparación posterior del arnés e2e en `59558038d13b503ab941018be63e02cb9adb1bc8`: puerta **6/6, `rc=0`, 778 PASS, 0 omitidas** (`docs/modules/sales/evidencias/QA-M03-E2E-5955803-INDICE-20261005.md`), con su evidencia integrada hasta `9f098a4e5e44701be8419867bdf0028703a1753c`. Carrito y pedidos: prioridad número tres. **Requiere M01 y requiere M04**: la dependencia sobre Clientes era blanda y **la cuenta obligatoria para comprar la vuelve dura** (21 ago 2026). Este orden ya era el correcto; lo que estaba mal escrito era «aprovecha». |
| 6 | **M05a Servicios (vitrina)** ✅ | **CERRADO** el 05/10/2026 (America/Lima). Candidata certificada `a0ef78620fd2ab39bbff2e5814f1444100095b78`: puerta canónica **6/6 PASS, `rc=0`, 0 omitidas**, con `[M05A-CICLO]` corriendo **dentro de la etapa 6**; evidencias en `docs/modules/services/evidencias/QA-M05A-A0EF786-INDICE-20261005.md`. Integrado en `6bde7c9cfcad0f8932da006e7f22555c35cfc8cb`. Su costura en la puerta se acreditó en las dos direcciones el 04/10 (`COSTURA-INDICE-20261004.md`: sin M05a, etapa 5 **ROJA** con `EXIT=1`; con M05a, etapas 1 a 5 en verde y 611/611 pruebas). **Y entró a `main` con su mitad del arnés e2e puesta** —`Sillar.Modules.Services` en `migrate()` y `services` en `seed()`—, que es la forma correcta de cumplir la regla de paridad: el PRD insiste en que los servicios permanentes no queden escondidos, y su existencia como módulo propio la ratificó JP el 26/09/2026 (`docs/modules/services/DECISIONES-PREVIAS-M05a.md` §3) |
| 7 | **M07 Solicitudes B2B** ✅ | **CERRADO** el 06/10/2026 (America/Lima). Candidata `91eb85b2b5c7e23ad6fdf32ff16a7b0464a91d5a`: focal pendiente **2/2 PASS**; puerta canónica **6/6, `rc=0`**, backend **704/704**, e2e **179/179**, **883 PASS, 0 omitidas**. Evidencia en `d26f28a0439a9ac72dbedcc097dd8731b37a27c9` (`docs/modules/b2b/evidencias/QA-M07-91EB85B-INDICE-20261006.md`), integrada en `main`. Antecedente útil: la puerta roja sobre `60da5dc` (`qa/m07-60da5dc-rojo`) destapó las siete regresiones del grafo que `91eb85b` corrige. Colegios, empresas y pedidos especiales: parte del valor diferencial del negocio. **Depende duro de M04, así que no puede empezar hasta que M04 cierre** (24 ago 2026). Ver `docs/modules/b2b/DECISIONES-PREVIAS-M07.md` |

Al cerrar la Fase 1, la primera instalación tiene su web completa y el producto cuenta con siete módulos vendibles.

### CORE por entregas

CORE es demasiado grande para un solo ciclo de cinco pasos, así que se parte en entregas con su propio documento bajo `docs/modules/core/`.

| Entrega | Alcance | Estado |
|---|---|---|
| **01** | Esqueleto del módulo, `IModule`, sincronización de `core.modules`, `/api/capabilities` | ✅ CERRADO |
| **02** | Instalación, login, sesiones por cookie, CSRF, cambio de contraseña, CRUD de usuarios | ✅ CERRADO — commit `de4994a`, 95 pruebas |
| **02.1** | Token CSRF determinista derivado de la sesión (ADR-012) | ✅ CERRADO — commit `4c37cdc` |
| **03** | Activación de módulos, `site_settings`, auditoría consultable | ✅ CERRADO — commit `4fe76b4`, 152 pruebas |
| **03b** | Gestión de medios | ✅ CERRADO — commit `dd14431` |
| **04a** | Pantallas de módulos y usuarios | ✅ CERRADO — commit `005e8fb` |
| **04b** | Configuración, auditoría y medios en el panel | ✅ CERRADO — commit `73988ce`, 181 pruebas |

**CORE está cerrado.** Siete entregas, 9 tablas, 20 rutas, 181 pruebas y 6 entradas de menú filtradas por rol. Lo único pendiente es la **verificación visual del panel**, que Claude Code no puede hacer porque no ve la interfaz — la lista está en la §6 de la bitácora.

---

## Fase 2 — Operación de servicios

| Orden | Módulo | Notas |
|---|---|---|
| 8 | **M05b Servicios (órdenes)** | Órdenes de servicio reales. **No existe en el diseño previo, se construye desde cero.** |
| 9 | **M06 Seguimiento** | Historial de estados y tablero kanban. Es la trazabilidad que pidió la cliente en la entrevista. |
| 10 | **M18 Campaña Escolar** | Operación de temporada: listas escolares **de texto** atendidas por personal, con ofertas de temporada y vínculo **opcional** a productos del catálogo. **Sin IA en v1** (decisión del MVP, 29/11/2026). **No es contenido publicado**, y por eso sale de M07, donde `docs/BITACORA.md:781` la había aparcado el 15 de agosto. |

Estos dos módulos son, comercialmente, el diferenciador más fuerte del producto: casi ningún sistema de este segmento ofrece seguimiento de trabajos personalizados.

---

## Fase 3 — Portal del cliente

| Orden | Módulo | Notas |
|---|---|---|
| 10 | **M08 Portal del Cliente** | Cuentas, historial y consulta de estados. Muestra pedidos si M03 está activo y trabajos si M06 está activo. |

Introduce autenticación de clientes finales, distinta de la de administradores. Es el punto donde la seguridad deja de ser un asunto interno.

---

## Fase 4 — Integración y análisis

| Orden | Módulo | Notas |
|---|---|---|
| 11 | **M10 Reportes** | Analítica sobre eventos publicados por los demás módulos. |
| 12 | **M11 Pagos** | **APLAZADO** (decisión de JP, 26/11/2026): el Yape con confirmación manual de M03 cubre la necesidad. Excluido del árbol integrado; su código y pruebas se conservan en el rescate `2b3a702cec84`. Disparador: cuando confirmar pagos a mano se convierta en un trabajo, o se quiera vender a quien no pasa por la tienda. |
| 13 | **M12 Asistente** | Ayuda editorial: borradores, publicación y respuestas sobre artículos publicados. **Sin proveedor de IA en v1** (decisión del MVP, 29/11/2026). Un chatbot con IA queda como evolución futura y exige definir su alcance antes de estimarlo. |

**M09 Inventario sale de esta fase** y pasa a SILLAR ERP: sin existencias fiables no hay punto de venta que valga.

---

## SILLAR ERP — aparcado hasta cerrar lo que está en curso

Producto aparte sobre el mismo código (ADR-015, enmendada por la ADR-017). **No se empieza hasta que M01 esté cerrado**, y antes de escribir su primera línea hay dos cosas que hacer:

| Antes de M13 | Por qué |
|---|---|
| **Observar el mostrador** — `GUIA-OBSERVACION-MOSTRADOR.md` | Un flujo de trabajo no se puede entrevistar, hay que verlo. Sin esas mediciones no se especifica nada. Se puede hacer ya: no consume tiempo de desarrollo |
| **Datos administrativos de Bsale** | Certificado, costo, volumen, y sobre todo **series y correlativos en uso**: al migrar, la numeración no puede reiniciarse ni saltar. Preguntas 7 a 10 de la guía |

| Orden | Módulo | Notas |
|---|---|---|
| 1 | **M09 Inventario** | Cuenta contra `catalog.product_items`. Antes hay que decidir dónde vive el concepto de ubicación |
| 2 | **M13 Punto de Venta** | El dolor diario y medible. Incluye caja y turnos |
| 3 | **M14 Comprobantes** | Se enciende cuando el negocio lo necesita, no antes |
| 4 | **M15 Compras** | |
| 5 | **M17 Sucursales** | Solo cuando haya un segundo local real |
| 6 | **M16 Sincronización** | El último: su tamaño depende de si las sucursales son nodos autónomos o terminales, y eso sigue abierto (ADR-017 §Lo que queda abierto) |

**Bloqueo transversal:** la ADR-016 (claves `uuid` v7 en tablas replicadas) hay que aplicarla **antes** de la primera migración de M01, porque sus tablas se replican.

---

## Fase 5 — Comercialización

Trabajo de producto, no de cliente.

- Firma criptográfica del archivo de licencia y control de vencimientos.
- Instalador o script de aprovisionamiento de una instancia nueva.
- Documentación de venta: qué hace cada módulo, qué requiere y cuánto cuesta.
- Entorno de demostración con módulos activables para mostrar en vivo.
- Definición del modelo comercial: licencia perpetua, suscripción o producto completo.

---

## Equivalencia con el roadmap anterior

Nada del trabajo previo se pierde. Se reubica:

| Módulo anterior | Dónde vive ahora |
|---|---|
| BD-01 Análisis de entidades | Absorbido en el catálogo de módulos de `ARQUITECTURA_MODULAR.md` |
| BD-02 Diccionario de datos | Paso 2 del ciclo de cada módulo — y así se completa lo que quedó a medias |
| BD-03 Modelo ER | Paso 2 del ciclo de cada módulo, más el mapa de dependencias |
| BD-04 Script SQL | Se convierte en las migraciones EF Core de cada módulo |
| BD-05 Datos semilla | Se parte en `02_seed.sql` por módulo |
| BD-06 Optimización | Deja de ser global: la búsqueda entra en M01, los índices en cada módulo |
| BE-01 a BE-04 | Fundación F-07 |
| BE-05 Productos y categorías | Paso 3 de M01 |
| BE-06 Pedidos | Paso 3 de M03 |
| BE-07 Clientes | Paso 3 de M04 |
| BE-08 Documentación Swagger | Parte del paso 3 de todos los módulos |
| BE-09 Validaciones y errores | Fundación F-07, en `Sillar.Shared` |
| BE-10 Seguridad admin | Módulo CORE |
| BE-11 Deploy | Fase 5 |
| FE-01, FE-02 | Fundación F-08 |
| FE-03 a FE-08 | Paso 4 de sus módulos respectivos |
| FE-09 Panel admin | Se reparte: cada módulo trae su propia administración |
| FE-10 Responsive y UX | Criterio transversal del paso 4 de cada módulo |

Una consecuencia que conviene notar: **el panel administrativo deja de ser un módulo aparte**. Cada módulo trae su propia administración, porque si el panel fuera único, desmontar un módulo dejaría un menú roto en el panel.

---

## Reparto de trabajo

**En este chat:** especificaciones de módulo, decisiones de arquitectura y de producto, diccionario y modelo ER, documentación para el cliente, revisión de entregables, ADRs.

**En Claude Code:** creación de proyectos, scripts SQL, código de backend y frontend, migraciones, pruebas, refactorizaciones, depuración.

El artefacto puente es `CLAUDE.md` en la raíz del repositorio, más el `SPEC.md` del módulo en curso. Claude Code no necesita conocer la conversación: necesita el SPEC.
