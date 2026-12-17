# Bitácora de SILLAR

**Fecha de creación:** 14 de agosto de 2026, 23:25:09 -05:00 (America/Lima).
**Última verificación de esta continuación:** 2026-12-17 16:03 -05:00 (America/Lima), contra `283810b72e7b6dd92a6a2656e8477b0e8043e80a` y los cambios de ejecución remota descritos abajo.
**Commit del MVP:** `e7650978ad0b1711c4a329659a03afd553c509e9`. Última puerta completa intentada: `283810b` (decimonovena, etapas 1–5 verdes; 95 E2E aprobadas observadas antes de terminar la sesión del equipo, sin resultado final).

## Continuación: cierre único de SILLAR WEB — 26 de noviembre de 2026

**Estado actual: MVP implementado; certificación reanudada por JP el 30/11. Los cambios de cierre M18 están conservados en `4a6fd45` y apartados de esta línea por el nuevo orden de JP; el primer 6/6 no certificará M18. El ciclo físico, la puerta completa, el inventario y las capturas siguen pendientes. Sin 6/6.** Las dos primeras corridas pasaron 1–4
y fallaron en 5. La tercera pasó 1–3 y falló por conexión en 4. La cuarta pasó 1–4 y falló en 5 por una expectativa de migraciones desactualizada. La quinta pasó 1–5 y ejecutó E2E, que falló y fue interrumpida; no hay 6/6. La sexta se detuvo en etapa 1 por F4 y la séptima por tipos del formulario; ambos errores se corrigieron después. La octava pasó 1–5 y terminó E2E con 198 aprobadas y una fallida, sin omitidas. Los cierres
históricos que siguen más abajo corresponden a sus árboles y fechas; no se
transfieren al conjunto pendiente de integrar. No se afirma 6/6 ni se sustituye
«sin comprobar» por cero fallos.

**Mandato vigente de JP:** un solo ejecutor y una rama de integración; terminar
SILLAR WEB y entregar esta bitácora completa. ERP fuera de alcance. M11 Pagos
aplazado y excluido del árbol integrado: Yape manual en M03 cubre v1. No fusionar
ni rebasar `main`. Se permiten commits y empujes de la rama de trabajo. El encargo
del 26/11 sustituye las antiguas restricciones de aprobación por etapas de
`CLAUDE.md`; las decisiones reversibles se toman y se registran.

### 2026-12-17 16:03 -05:00 · decimonovena incompleta; traslado de la puerta a un ejecutor remoto

- **Observado:** corrida 19 sobre `283810b72e7b6dd92a6a2656e8477b0e8043e80a`, árbol `51c5308e58eefdc45a5bc3f5a4d3857534a86a26`, limpio al iniciar el 16/12 a las 13:24:06. Etapas 1–5 verdes; 2450 pruebas backend en 17 proyectos. Durante la observación en vivo se vieron 95 E2E aprobadas y ninguna fallida; no existe resumen final ni archivo de salida. No se acredita 6/6 ni cero omisiones. El fragmento E2E no se recuperó del disco tras el reinicio: se distingue ese contador observado en herramientas de la evidencia persistida.
- **Clasificación: entorno.** El diario de arranques muestra que aquella sesión terminó el 16/12 a las 15:29:07; después hubo nuevos arranques y los procesos ya no existen. No se encontró el motivo ni quién terminó la sesión. No se atribuye a esta corrida el apagado normal de Docker de la siguiente madrugada. No se modifica ninguna barrera de producto.
- **Error propio:** al adaptar el supervisor 18 al 19 dejé inicialmente el nombre del observador 18. Se detectó durante la corrida, se corrigió y se recuperaron 92 salidas recientes, incluidos los 17 resúmenes backend, en `tmp/cierre-web/puerta19-salidas/`. Ambos observadores solo volcaban un archivo activo al cerrarse o al terminar: el corte dejó sin copia el E2E. La nueva conservación hace copias atómicas cada diez segundos mientras sigue activo, además del cierre; no se afirma recuperación de lo perdido.
- **Decisión:** ejecutar la misma canónica en GitHub Actions, en Ubuntu 24.04 efímero, para independizarla de los apagados locales. Se descarta otra repetición local idéntica sin resolver esa precondición. `.github/workflows/puerta-web.yml` prepara herramientas, PostgreSQL y llama a `scripts/ci-verificar.py`, que ejecuta exactamente `node scripts/verificar.mjs`; no filtra pruebas ni cambia aserciones. Conserva HEAD, árbol, momentos, salida, registros y artefactos E2E incluso ante fallo. No despliega, no fusiona y solo tiene permiso de lectura. La activación automática se limita a la rama de trabajo y a cambios ejecutables; `main` permanece intacto.
- **Verificado antes de publicar:** control aislado con hijo de salida 23 → supervisor 23; hijo de salida 0 → supervisor 0; metadatos y árbol limpio comprobados en ambos. Un tercer control observó la copia del registro mientras el hijo seguía activo y después propagó su salida 23. Es comprobación del supervisor, no de la puerta. Sintaxis Python y `git diff --check` correctos. La primera ejecución remota todavía no ha ocurrido en el momento de esta entrada. Las seis etapas y la revisión de sus resultados siguen pendientes.
- **Dependencias de automatización, sin paquetes nuevos de producto:** acciones oficiales fijadas por SHA. `actions/checkout` v6 `d23441a48e516b6c34aea4fa41551a30e30af803`, MIT, 1 978 292 bytes; `actions/setup-node` v6 `249970729cb0ef3589644e2896645e5dc5ba9c38`, MIT, 8 151 710 bytes; `actions/setup-dotnet` v5 `26b0ec14cb23fa6904739307f278c14f94c95bf1`, MIT, 7 578 654 bytes; `actions/upload-artifact` v6 `b7c566a772e6b6bfb58ed0dc250532a479d7789f`, MIT, 10 246 335 bytes. Tamaño: suma de blobs del árbol Git no truncado, sin `.git`, sin compresión y sin las herramientas descargadas. Motivos respectivos: abrir el commit exacto, reproducir Node, reproducir SDK y conservar evidencia. Licencias y árboles contrastados con la API de sus repositorios oficiales; uso contrastado con [setup-node](https://github.com/actions/setup-node), [setup-dotnet](https://github.com/actions/setup-dotnet) y [documentación de GitHub](https://docs.github.com/en/actions/tutorials/build-and-test-code/nodejs). pnpm 11.24.0 y SDK 10.0.114 reproducen las herramientas locales; EF 10.0.11 reproduce el manifiesto existente. La contraseña de PostgreSQL se genera solo dentro del ejecutor y no se sube en artefactos ni commits.
- **Pendiente y alcance:** primera puerta integrada, inventario, capturas inspeccionadas y cierre M18, en el orden de JP. Esta primera 6/6 tampoco certificará M18. Sin cambios de textos de cliente, precios o cobros.

### 2026-12-16 13:20 -05:00 · decimoctava puerta interrumpida por apagado del anfitrión

- **Artefacto observado:** `d0c83b2cf3fd9a28a9cd94db055bfac55622509b`, árbol `1a8cc0be60d7bae90c65822e9a6c9accd29b9010`, limpio al iniciar el 14/12 a las 16:25:54. Etapas 1–5 verdes; 95 E2E aprobadas y 0 fallidas observadas antes de SIGTERM. No hay resumen final ni salida del supervisor; no se deduce cero omisiones y no se acredita 6/6. Registro y metadatos: `tmp/cierre-web/puerta-18.log` y contiguos; contexto preservado en `puerta18-test-results/`.
- **Clasificación previa a editar: entorno.** El diario confirma apagado normal de Docker el 14/12 a las 17:24:35 y final de la sesión del anfitrión a las 17:24:37. La limpieza encontró EOF. No se identifica quién ordenó apagar. No se modifica ninguna guarda por esta interrupción.
- **Publicación de la corrección anterior:** el primer envío de `d0c83b2` recibió conexión reiniciada desde GitHub; el reintento terminó con salida 0. La focal había aprobado tres casos y el control negativo había rechazado el UUID deliberado. Esa evidencia permanece en `docs/evidencias/CONTROL-SLUG-M03-20261214.txt`.
- **Resolución:** repetir la canónica completa como corrida 19, sin otra puerta activa. El supervisor conserva resultados y continúa con inventario y capturas solo tras 6/6; no puede sobrevivir al apagado del anfitrión. No se trasladan contadores parciales como si fueran una corrida completa.
- **Pendiente:** primera puerta integrada, inventario publicado, revisión visual y cierre M18. Sin cambios de textos del cliente, precios, cobros o dependencias.

### 2026-12-14 16:24 -05:00 · fixture M03 corregido y barrera transversal comprobada

- **Base:** `9b6f24a2611f7ee54150be3b8aa4d049171b6016` más cambio en `e2e/tests/zz-z-m03-ciclo.spec.ts`. Control deliberado: un UUID insertado en el texto visible de Productos hace fallar la aserción existente; una fallida por la causa esperada. Archivo transversal restaurado byte a byte, sin diff.
- **Observado tras restaurar:** tres pruebas aprobadas, cero fallidas y cero omitidas: ciclo físico M03 y barrera transversal en ambos modos, incluyendo su ejecución posterior con la base poblada por el ciclo. Evidencia: `docs/evidencias/CONTROL-SLUG-M03-20261214.txt`.
- **Decisión:** conservar la aserción sin excepciones y corregir exclusivamente el slug artificial. Se descarta ocultar el slug o permitir UUID en la barrera, porque eliminaría protección válida. Sin textos productivos, precios, cobros ni dependencias nuevos.
- **Siguiente comprobación:** puerta 18 completa sobre el commit limpio de esta corrección. Solo si obtiene 6/6 se publicará el inventario y se ejecutarán capturas y ciclo M12; M18 permanece aparcado según JP.

### 2026-12-14 15:44 -05:00 · decimoséptima puerta: 200 de 201 E2E; dato artificial con UUID visible

- **Artefacto observado:** `9b6f24a2611f7ee54150be3b8aa4d049171b6016`, árbol `f067ea05d1d6750e89cfd1de22458433d7860b27`, limpio al inicio. Corrida del 13/12 21:40:32 al 14/12 00:14:54, America/Lima, salida 1. Etapas 1–5 verdes; 2450 pruebas backend aprobadas en 17 proyectos; E2E 200 aprobadas, una fallida, ninguna omitida. No hay 6/6. Registro y contexto preservados en `tmp/cierre-web/puerta-17.log`, metadatos y `puerta17-test-results/`.
- **Clasificación antes de editar: código del arnés, contaminación entre pruebas.** El DOM del fallo muestra «Cuaderno de compra M03» y su slug `cuaderno-m03-` seguido de un UUID. `e2e/tests/zz-z-m03-ciclo.spec.ts:64` lo creó con `randomUUID()`; `frontend/src/modules/catalog/pages/ProductsPage.tsx:135` presenta el slug público, no el identificador interno. La segunda ejecución transversal, con movimiento reducido, encontró ese dato que la primera aún no tenía. Las desconexiones posteriores no explican esta aserción.
- **Corrección:** el slug del fixture emplea la marca temporal de la compra; ejecución secuencial y un producto por recorrido. No se modifica el producto ni se excluye el slug de la inspección. La barrera transversal permanece intacta. Se comprobarán el ciclo y ambas variantes de la barrera, y un control deliberadamente rojo antes de repetir la canónica.
- **Obstáculo durante la comprobación:** Docker descargó capas y NuGet sufrió errores de red y tiempos de espera. Sus reintentos recuperaron los paquetes y la API arrancó sin cambiar configuración ni pruebas. Una comprobación auxiliar de conectividad no se ejecutó: la revisión automática de permisos agotó su plazo; no fue necesaria tras observar la recuperación en el propio registro. Esto no se cuenta como el rojo deliberado del detector.
- **Pendiente de comprobar en esta entrada:** focal corregida, control negativo, puerta 18, inventario publicado, capturas e inspección, cierre M18. Sin cambios de textos de cliente, precios, cobros ni dependencias.

### 2026-12-13 21:40 -05:00 · decimosexta puerta: 183 E2E aprobadas antes del apagado

- **Artefacto observado:** `cbf2382c7efc7f6d668d71b5e5378e02d4d0c052`, árbol `db6a209ac1b275f0f4efae80de9c7878742f4e72`, limpio al iniciar el 12/12 a las 00:21:56. Etapas 1–5 verdes; 183 pruebas E2E aprobadas y ninguna fallida registrada antes de SIGTERM. No existe resumen final ni archivo de salida del supervisor; no se deduce cero omisiones ni se acredita 6/6. Registro: `tmp/cierre-web/puerta-16.log` y metadatos contiguos.
- **Clasificación previa a cambiar código: entorno.** Docker recibió apagado y terminó a las 01:50:03 del 12/12; la sesión del anfitrión terminó a las 01:51:32. La limpieza devolvió EOF. El diagnóstico automático señaló saturación, pero el diario aporta la causa externa de la interrupción. No se identifica quién ordenó apagar y no se modifica el producto por esa señal.
- **Resolución:** repetir la canónica completa como corrida 17; no hay otra puerta activa. Se conserva el supervisor independiente de la conversación y la continuación condicionada a 6/6. No puede sobrevivir a un apagado del equipo. Se informó a JP de esa precondición, sin solicitar una aprobación de etapa.
- **Preparado durante la corrida, fuera del árbol certificado:** mediciones visuales en ambos temas y conservación de imágenes antes de limpiar el arnés; actualización de documentación desfasada; refuerzo de M18 para probar descuento congelado y versión intacta ante fallo del historial. Son preparativos, no comprobaciones ejecutadas ni cierre M18. Las imágenes siguen pendientes.
- **Sin cambios productivos:** textos de cliente, precios, cobros y dependencias permanecen iguales. Inventario preparado: 164 referencias, con 25 ausentes sin decidir; no publicado todavía por el orden solicitado.

### 2026-12-12 00:21 -05:00 · decimoquinta puerta interrumpida y contraste con el apagado del anfitrión

- **Base observada:** `03f61a0c40598cf31b0a7cc2a5635b814678f315`, árbol `e1a88f12e23784f082d4b2920ee77c482979064d`. La corrida 15 comenzó el 09/12 a las 23:04 America/Lima. Etapas 1–5 verdes; se registraron 143 pruebas E2E aprobadas antes de SIGTERM, sin resumen final ni archivo de salida del supervisor. No hay 6/6; no se deduce cero fallos ni cero omitidas del fragmento. Registro preservado en `tmp/cierre-web/puerta-15.log` y metadatos contiguos.
- **Clasificación previa a editar: interrupción de entorno.** El diario del anfitrión confirma el fin de aquella sesión el 10/12 a las 00:50 y el apagado normal de Docker a las 00:50:05; la limpieza del arnés recibió EOF. No se atribuye quién ordenó apagar. Los reinicios anteriores de la API no bastan para diagnosticar un defecto: la suite activa y desactiva módulos y recoge stdout y stderr por separado (`scripts/verificar.mjs:173–221`). No debe interpretarse su concatenación como una segunda ejecución.
- **Acción:** conservar los artefactos, verificar que no existe otra puerta activa y repetir la canónica con árbol limpio como corrida 16. El entorno dispone de 22 GiB libres; se retira solo el stack efímero propio mediante el arnés. No se cambian pruebas ni guardas. La continuación de inventario y capturas se mantiene condicionada a una salida 0 con las seis etapas verdes.
- **Error propio evitado al contrastar:** el bloque de construcción que aparece después del último test procede de stderr acumulado, no demuestra un relanzamiento. Se leyó el recolector antes de cambiar el arnés.
- **Pendiente:** primera puerta integrada, publicación del inventario, inspección visual y cierre M18. Sin textos de cliente, precios, cobros ni dependencias nuevos.

### 2026-12-09 23:02 -05:00 · decimocuarta puerta: herramienta local EF sin restaurar

- **Observado:** corrida 14 sobre `9859b071f86e97e4da1b1322db4b7c3794608297`, árbol `ec0fdffb5297ea20517663269589e9dd82c81a4e`: etapas 1–5 verdes; etapa 6 roja antes de ejecutar pruebas (cero ejecutadas, cero omitidas), salida 1. Inicio 07/12 23:37 y fin 08/12 00:01, America/Lima. Evidencia local íntegra: `tmp/cierre-web/puerta-14.log` y `puerta-14-metadata.json`. No hay 6/6.
- **Clasificación antes de cambiar fuentes: entorno.** El arnés informó `Run "dotnet tool restore" to make the "dotnet-ef" command available.` al migrar CORE desde `backend/`. `backend/.config/dotnet-tools.json` fija EF 10.0.11; estaba instalada la herramienta global 10.0.12, pero la resolución local no estaba restaurada. La etapa 4 había funcionado desde otra carpeta; eso no acreditaba el entorno del arnés.
- **Resolución observada:** restauración de las herramientas declaradas desde `backend/`, salida 0; `dotnet ef --version` devuelve 10.0.11 en esa carpeta. No se cambia el manifiesto, la versión, ninguna dependencia productiva ni una guarda. Se repetirá la puerta completa como corrida 15.
- **Bloqueo externo:** la comprobación del manifiesto quedó inicialmente sin ejecutar porque la revisión automática agotó su cuota. JP restableció y ordenó continuar; se repitió la comprobación autorizada. No se eludió la revisión.
- **Rescate preparado:** contraste sobre `9859b071f86e97e4da1b1322db4b7c3794608297` con 164 filas únicas, 112 incluidas, 27 descartadas con motivo y 25 ausentes sin decidir (21 puntas, tres de ellas solo documentales). Se publicará tras la primera puerta, según el orden de JP.
- **Sin cambios** en textos de cliente, precios o cobros. M18 continúa aparcado hasta terminar la revisión visual; no se atribuye a estas cinco etapas su cierre pendiente.

### 2026-12-07 23:36 -05:00 · reanudación y clasificación de la decimotercera puerta

- **Artefacto observado:** `tmp/cierre-web/puerta-13.log`, sobre `0b083f92b20743f44db3d27373e4393b0686dc59`, árbol `3c7933d38b1d8ad43245c6b4d24c6b812bed8994`. Etapas 1–5 aprobadas; etapa 6 interrumpida mediante SIGTERM, sin resumen final acreditable. El registro informa salida 1 de la suite; el proceso supervisor no alcanzó a guardar su archivo de salida. No hay 6/6.
- **Clasificación previa a editar:** entorno. Se observa la señal de terminación y pérdida de conexión Docker (EOF) durante la limpieza; el diagnóstico automático además registró carga 24,1 para ocho núcleos. No se conoce quién emitió la señal ni se deduce un defecto de producto. Ahora no hay otra puerta activa, la carga es inferior a tres y quedan 28 GiB libres.
- **Resolución:** retirar únicamente el stack efímero de este árbol con el comando propio del arnés y repetir la puerta completa (corrida 14). La puerta barre su base huérfana identificada, sin intervenir en la base demo. No se cambian pruebas ni guardas para resolver esta interrupción.
- **Bitácora:** corregido el orden de las entradas 18:59/18:49 del 1 de diciembre conservando literalmente su contenido. Mi continuación anterior las había insertado fuera de orden.
- **Error propio al reanudar:** intenté usar el Python del contenedor; su enlace pyenv no existe y no ejecutó cambios. Repetido con el Python del anfitrión, como requiere este entorno.
- **Pendiente:** primera puerta integrada 6/6, inventario, inspección visual y cierre M18, en el orden de JP. Sin textos de cliente, precios, cobros ni dependencias nuevos.

### 2026-12-01 18:59 -05:00 · restauración E2E comprobada y control negativo observado

- **Base:** `6174e9e` más las correcciones anteriores. La focal terminó con cinco aprobadas y un único fallo deliberado: la nueva aserción rechazó el código recibido al anteponerle `P-`. El archivo corregido se restauró literalmente antes de guardar el cambio. Cero omitidas. Evidencia: `docs/evidencias/CONTROLES-E2E-20261201.txt`.
- **Observado:** ejemplo Swagger presente; Catálogo y sus dependientes vuelven a instalarse; M03-CICLO y M04-CICLO pasan después de la retirada física. Las guardas productivas no cambiaron. Esto cierra las tres causas de la duodécima corrida, no acredita todavía la puerta entera.
- **Siguiente:** guardar en la rama autorizada y lanzar la decimotercera canónica con árbol limpio. M18 sigue sin acreditar su cierre funcional. Sin textos de cliente, precios, cobros o dependencias nuevas.

### 2026-12-01 18:49 -05:00 · Catálogo reinstalado y margen del ciclo ajustado

- **Observado en la focal en curso:** Swagger y seed verdes; el ciclo físico de Catálogo pasó en 5,0 minutos, dentro del límite anterior de 300 segundos. Se retiraron y reconstruyeron Catálogo, Ventas, B2B y Campaña Escolar; las comprobaciones de CORE y paridad de migraciones pasaron. Ventas y Clientes todavía están en ejecución.
- **Decisión:** `zz-instalacion.spec.ts` dispondrá de 600 segundos para las trece migraciones del arnés y su recuperación. El límite anterior dejaba menos de unos segundos de margen según la duración redondeada observada. Es presupuesto del arnés, no un criterio de latencia del producto. No se elimina ni modifica ninguna aserción, guarda, rechazo o comprobación de paridad. La siguiente canónica ejecutará este margen; la focal citada pasó con el anterior.
- **Control negativo observado:** el formato antiguo `P-2026-0001` fue rechazado por la nueva aserción de Portal, exactamente en el punto alterado. Se mantiene temporalmente hasta terminar la focal; la continuación condicionada lo restaura antes de guardar.

### 2026-12-01 18:29 -05:00 · correcciones preparadas y control del código visible

- **Base:** `6174e9e` más la corrección de las tres causas anteriores. Tipos E2E con salida 0. La consulta añadida al ciclo se corrigió tras leer un escape de comillas incorrecto; no se presentó esa versión intermedia como acreditada.
- **Control deliberado:** la aserción de Portal exige ahora año y correlativo completo, sin prefijo. Para demostrar que sigue rechazando el formato antiguo, se introduce temporalmente `P-` en el código recibido por la propia prueba; se espera rojo exactamente allí. El archivo corregido original queda guardado en `tmp/cierre-web/m08-sales-poblado-corregido.ts` y se restaurará antes del commit. Se ejecutan también instalación y ciclos M03/M04 para comprobar la restauración del esquema. Ningún resultado se anticipa.

### 2026-12-01 18:25 -05:00 · duodécima puerta: tres causas y dos fallos encadenados

- **Árbol observado:** `6174e9e4bd975fcb29d0c07cfda1927e82b643dc`, limpio durante toda la corrida. Etapas 1–5 verdes; etapa 6 roja: 196 aprobadas, 5 fallidas de 201, cero omitidas, salida 1. Registro íntegro local `tmp/cierre-web/puerta-12.log`; el arnés retiró sus contenedores y volumen. No hay 6/6 y esta corrida no certifica M18.
- **Clasificación previa a editar: código, no entorno.** `m08-sales-poblado-http.spec.ts:180` aún exige el prefijo `P-`, contrario al código año-correlativo decidido por JP; recibió correctamente `2026-0001`. `zz-instalacion.spec.ts:156` detecta un ejemplo OpenAPI ausente para `ModulePermissionEndpoints.PermissionRequest`. La misma spec, en `:254`, retira Catálogo tras Sales/B2B pero omite Campaña Escolar, dependencia dura ya instalada: `catalog/99_drop.sql` rechazó la baja sin borrar Catálogo. Sales y B2B ya habían salido y el fallo impedía restaurarlos. Los posteriores M03-CICLO y M04-CICLO fallaron por esos esquemas ausentes; el DOM de M03 muestra explícitamente el rechazo de activación por falta de esquema. No se rebajan esas barreras ni se atribuyen sus errores al reinicio normal de API.
- **Decisión:** actualizar el formato exigido, aportar el ejemplo de permiso y hacer que el ciclo Catálogo retire/reinstale también M18, con restauración incluso tras fallo. El restaurador y la etapa 4 incluirán SchoolCampaign por paridad con el instalador; esto no adelanta su cierre ni incorpora el historial/pruebas aparcados. Repetir los escenarios afectados y después la puerta completa.
- **Preparación durante la espera:** inventario recontrastado contra `6174e9e`: 164 filas únicas, 110 incluidas, 26 descartadas, 28 ausentes sin decidir (24 puntas). Se recalcularon las diferencias respecto del borrador basado en `b8e3c55`; siete filas pendientes cambiaron su lista de archivos, no su categoría. Aún no se publica como cierre del paso siguiente.
- **Cobertura adicional detectada:** no existe ciclo E2E M12 en este HEAD. Se preparó `zz-z-m12-ciclo.spec.ts` fuera del árbol, para ejercitar la publicación, retirada y reinstalación física después de la primera puerta. Sin ejecución acreditada todavía.
- **Bloqueo externo:** la revisión automática rechazó la última consulta por cuota, no por peligro de la acción. JP restableció y pidió continuar; se recuperó el resultado del log, sin deducirlo del tiempo transcurrido. Sin textos de cliente, precios, cobros o dependencias nuevos en esta corrección.

### 2026-11-30 23:04 -05:00 · barrera monetaria actualizada y controlada

- **Base:** `e630f77` más la corrección de `BarreraMonetariaTests.cs`. Quince pruebas focales verdes; sustituir el bloqueo M18 por uno de dos enteros hizo fallar la prueba de inventario/firma; restaurado el archivo original, volvió a verde. Evidencia versionada: `docs/evidencias/BLOQUEOS-MONETARIOS-20261130.txt`.
- **Alcance:** se amplía la cobertura de la barrera, sin cambiar el servicio de Campaña Escolar ni adelantar su cierre. Sin dependencias, textos de cliente, precios o cobros nuevos. Siguiente paso: puerta completa sobre el commit limpio.

### 2026-11-30 23:03 -05:00 · undécima puerta: inventario de bloqueos desactualizado

- **Árbol observado:** `e630f77`. Etapas 1–4 verdes, incluida la migración física M12 reparada. Etapa 5: API 38/38; CORE 487/488, una fallida, cero omitidas. Etapa 6 no ejecutada; salida 1. Registro `tmp/cierre-web/puerta-11.log`.
- **Clasificación antes de editar: código de prueba.** `BarreraMonetariaTests.cs:67` enumera los archivos con bloqueos consultivos, pero no incluye `SchoolService.cs:38`, incorporado al MVP. Su llamada usa `hashtextextended` como único argumento bigint, fuera del espacio de dos enteros del bloqueo monetario. No hay evidencia de colisión monetaria en este fallo.
- **Decisión:** conservar el inventario exhaustivo y añadir M18; reforzar el contraste de cada llamada de M05b/M06/M18 con la firma completa de un argumento hash bigint, en lugar de buscar únicamente la palabra hashtextextended. Probar la sustitución deliberada por una llamada de dos enteros antes de afirmar verde.
- **Interrupción anterior:** la revisión automática rechazó una lectura preparatoria del inventario por cuota agotada; no fue una prohibición del contenido. JP restableció y ordenó continuar. La puerta ya lanzada terminó por el fallo anterior. No hay cambios visibles/económicos ni dependencias nuevas.

### 2026-11-30 18:13 -05:00 · composición M12 comprobada y migración por herramientas reparada

- **Base:** `f0cbb8c` más los cambios de esta entrada. `AssistantDbContextFactory.cs:8` permite construir el contexto fuera del host, con la conexión del entorno y el historial `assistant.__migrations`; no añade paquetes. El registro WEB vigente está en `AssistantModule.cs:46` y las rutas en `:65`.
- **Observado:** 353/353 pruebas del proyecto Assistant y 34/34 del puente, cero omitidas. Entre ellas, quince de composición WEB y siete de composición negativa candidata. Retirar las guardas iniciales de lectura, guardado, publicación y retirada produjo cuatro rojos; permitir una política candidata ausente produjo otro. Restauradas las fuentes productivas, ambas suites completas verdes. Evidencia: `docs/evidencias/COMPOSICION-M12-20261130.txt`.
- **Herramientas EF:** compilación API sin errores ni advertencias; generación SQL sin seleccionar contexto manualmente ni arrancar el host, salida 0, con las tres migraciones M12. No se atribuye ejecución física a generar SQL: la siguiente puerta la comprobará contra su base propia.
- **Limpieza observada:** consulta de `pg_database` sin resultados para las bases efímeras de las corridas 9 y 10; ambas fueron retiradas. Demo intacta.
- **Decisiones visibles/económicas/dependencias:** ninguna. Las pruebas antiguas de política siguen existiendo en la candidata; no se relaja una guarda de producto para hacerlas pasar.

### 2026-11-30 18:09 -05:00 · décima puerta: contexto de diseño ausente y composición antigua

- **Árbol observado:** `f0cbb8c`. Etapas 1–3 verdes; etapa 4 roja al llegar a Assistant; etapas 5–6 no ejecutadas, salida 1. Registro local `tmp/cierre-web/puerta-10.log`. No es un problema TLS ni de PostgreSQL: las once migraciones anteriores terminaron; EF no pudo elegir el contexto de M12.
- **Clasificación: código del arnés/producto de diseño.** M12 carece de `IDesignTimeDbContextFactory`, a diferencia de los otros módulos. El host sin instalar no registra su contexto y las herramientas encuentran varios candidatos. Mi inclusión en la etapa 4 omitió esta precondición; se corrige aportando la fábrica del contexto M12 con el mismo historial local y conexión explícita del entorno, sin arrancar el host ni migrar desde el panel.
- **Otro rojo observado, focal y separado de la canónica:** `ModuloAssistantPreparadoTests`, 6/13 verdes y 7 fallidas. Clasificación: pruebas del registro candidato anterior aplicadas al módulo WEB. Se sustituyen por comprobaciones de identidad real aportada por el host, autoridad CORE ausente, vida scoped, rutas WEB y rechazos dentro de lectura/guardado/publicación/retirada. Las pruebas de la candidata en `ComposicionInternaAssistantTests` permanecen intactas.
- **Focal del puente:** 5/7 verdes, 2 fallidas en `AssistantM12NegativeCompositionTests`: misma confusión entre el registro WEB y `AddAssistantInternalServices`. Se corrige solo la preparación para llamar a la composición candidata que sigue existiendo; se conservan sus aserciones de ausencia/duplicación de política, denegación y no exposición del adaptador EF.
- **Sin cambios de textos de cliente, precios, cobros o paquetes.** El inventario se preparó fuera del árbol mientras corría la puerta; la lectura posterior redujo las referencias pendientes a 28, sin incorporar código rescatado.

### 2026-11-30 18:00 -05:00 · barreras contrastadas y paridad M12

- **Base:** `e9f892d` más esta corrección. `AssistantQuarantineTests` ahora verifica admisión y migraciones WEB, separación de huellas y lectura fallida en el flujo productivo general. `PaymentsQuarantineTests` conserva sus rechazos; `AssistantNegativeDeploymentTests` invoca la composición candidata que realmente protege. No se altera la política productiva para dar verde.
- **Observado:** 23/23 focales verdes. Volver a excluir M12 produjo 12 fallidas; permitir huellas M11 produjo 7; montar la candidata sin licencia produjo 1. Restaurados ambos archivos productivos y nuevamente 23/23, cero omitidas. Evidencia resumida versionada en `docs/evidencias/CONTROLES-CUARENTENA-20261130.txt`; los registros completos permanecen locales.
- **Paridad:** la etapa 4 y el restaurador E2E incorporan migraciones M12, y el entorno E2E provisiona su licencia explícitamente. Omitir un módulo admitido no es una forma válida de certificarlo. M18 permanece pendiente según el orden de JP.
- **Pendiente:** repetir la puerta entera sobre el commit limpio; no se traslada este verde focal a otras suites. Sin cambios de textos de cliente, precios, cobros ni dependencias.

### 2026-11-30 17:56 -05:00 · novena puerta: clasificación antes de corregir

- **Árbol observado:** `e9f892d`. Etapas 1–4 verdes; etapa 5 roja en API: 25 aprobadas, 13 fallidas, cero omitidas; etapa 6 no ejecutada. Registro local `tmp/cierre-web/puerta-09.log`, salida 1. No hay 6/6.
- **Clasificación: código de pruebas, no entorno.** Doce expectativas siguen excluyendo Assistant del catálogo o interpretando sus huellas como cuarentena. El SPEC M12 vigente, §MVP funcional, y `AssistantModule` ya admiten la ayuda editorial WEB; `QuarantinedModules.Codes` conserva solo Payments. La prueba negativa restante llama al mapper WEB con los servicios de la candidata antigua: el servicio `AsistenteWeb` no está registrado y ASP.NET intenta inferirlo como cuerpo de GET.
- **Decisión:** actualizar los oráculos al contrato vigente, conservar la exclusión de Payments y probar que sus huellas siguen abortando aunque Assistant esté presente. La candidata negativa seguirá probándose mediante su propia composición. La licencia y activación WEB siguen siendo puertas de CORE, cuya prueba física `LicenciasYPermisosPersistenciaTests` las ejecuta en la operación.
- **Pendiente:** corrección, controles deliberados y nueva corrida completa. M18 continúa aparcado; esta corrida no lo acredita. Ningún texto de cliente, precio, cobro ni dependencia cambia por esta corrección.

### 2026-11-30 13:03 -05:00 · revisión integrada y comprobada

- **Observado:** bundle encontrado en Downloads después de la descarga de JP. SHA-256 idéntico al anunciado y `git bundle verify` correcto; importados `7cdf686`, `5262984` y `9348204`. Leída íntegra la entrada del líder técnico de las 00:46.
- **Integración:** merge en la rama de trabajo, commit `6a3412cf24ff19b9f234f7be3686ea2948153bba`; main intacto. Git combinó la bitácora sin conflicto. Se conservan literalmente las entradas del líder y de esta continuación, ordenadas por fecha; el resumen se coloca por delante.
- **Verificado sobre ese commit:** `test:audit-vocabulary` 15/15, `test:services` 7/7 y `test:fronteras` 34/34, cero omitidas. La barrera real inspeccionó 264 archivos y 1189 imports sin violaciones. No se repitió ni se deshizo ninguna corrección del líder.
- **Siguiente puerta:** se ejecutará completa sobre el HEAD integrado y limpio. M18 permanece en su estado MVP en esta línea; su cierre y su evidencia están aparcados en la rama indicada, pendientes de reintegrar al final del orden de JP.
- **Inventario preliminar durante la espera:** las 164 referencias se localizaron; 92 puntas son ancestros de la integración y 72 referencias requieren contraste. Se distinguieron snapshots que solo eliminaban masivamente archivos, piezas de diseño y cambios M11. Es lectura preparatoria, no todavía el inventario cerrado.

### 2026-11-30 12:58 -05:00 · JP mueve M18 al final y aclara la entrega de la revisión

- **Decisión de JP:** primero integrar la revisión, certificar la puerta, inventariar el rescate y capturar las pantallas; después cerrar M18. Los trabajos de M18 se conservan íntegros en `4a6fd450441f086a5237c37283195fceff579fa1` y en `trabajo/m18-pendiente-20261130`. Ya estaban guardados y publicados antes del cambio de prioridad.
- **Acción reversible:** se retira de esta línea el cambio de `4a6fd45`, conservando todas sus anotaciones. Se recuperará al llegar a M18. Por tanto, la primera puerta del nuevo orden no acreditará el cierre de M18. Sí existen sus trece pruebas y once controles observados en el commit aparcado; no se borra esa evidencia ni se afirma que nunca se hicieron.
- **Ciclo interrumpido por prioridad, no defecto de producto:** `m18-ciclo-01.log` llegó a instalar CORE y se interrumpió mediante SIGINT al runner propio. El arnés retiró su contenedor, volumen y red. Ninguna prueba E2E llegó a ejecutarse; salida 1, sin acreditación del ciclo.
- **Revisión:** el líder técnico no tiene escritura en GitHub; los tres commits llegan por bundle, no por pull. La búsqueda en Descargas/Downloads del anfitrión no encontró todavía `revision-lider-20261130.bundle`; se solicitó la ubicación exacta. Antes de importar se contrastará SHA-256 `0cae7f56930e990cf262432365993561a04c2bd31b912d6bce8b4b6b2b428eb2`.
- **Error de entorno propio:** el primer push usó el Git del contenedor, sin su ayudante de credenciales. Se repitió con Git del anfitrión y se confirmó `c15320c..4a6fd45` en la rama de trabajo. No se imprimieron ni copiaron credenciales.

### 2026-11-30 12:54 -05:00 · M18: trece pruebas y once controles negativos observados

- **Árbol:** `c15320c` más los cambios M18 de esta continuación. Se añadieron `SchoolCampaign.Tests`, historial y migración de campaña, retirada de la nueva tabla y paridad de migraciones/licencia en ambos arneses. Sin paquetes externos nuevos: el proyecto reutiliza las dependencias de pruebas ya versionadas.
- **Observado:** trece pruebas aprobadas contra PostgreSQL real, cero fallidas y cero omitidas. Cada ejecución crea y retira una base propia. Se ejecutan los nueve métodos públicos del servicio; catálogo real, autoridades controladas de permiso y moneda. El CHECK real del historial rechaza una atribución incompleta y se comprobó que el descuento y su versión no cambian.
- **Controles deliberados:** once alteraciones del servicio produjeron rojo de prueba, no de compilación: descuento, versión, historial, reintento, publicación/fechas, permiso de bandeja, privacidad de contacto, permiso de catálogo, cálculo de cotización, estados y clave privada ajena. Fuente restaurada y suite completa nuevamente verde. Evidencia: `docs/modules/school-campaign/evidencias/PERSISTENCIA-Y-CONTROLES-20261130.txt`; reproducción: `scripts/probar-m18-mutaciones.mjs`.
- **Preparado, no acreditado aún:** ciclo E2E M18 con guardas de módulo activo/referencia externa, retirada física, rechazo de activación sin esquema y reinstalación; capturas reales de siete pantallas a 390/1440 px y en ambos temas. Los tipos del arnés pasaron. Ningún resultado se atribuye todavía al ciclo ni a la puerta completa.
- **Error propio de búsqueda:** un patrón con comodines intermedios en `for-each-ref` devolvió cero referencias. La consulta remota y el prefijo exacto confirmaron las 164; no eran referencias perdidas. El inventario todavía no está clasificado. La rama de revisión continúa publicada en `c15320c`, sin `9348204`.
- **Cambios visibles/precios/cobros:** ninguno en el producto en este punto; solo textos ficticios de las pruebas. El descuento conserva sus reglas y ahora deja rastro. No se añadieron dependencias ni se tocó main.

### 2026-11-30 12:40 -05:00 · reanudación de la certificación y trazabilidad de M18

- **Base observada:** `c15320cfd0297786155705499af8085e77efa14e`. JP vuelve a exigir la puerta completa, inventario del rescate y revisión visual por el arnés Playwright. El aplazamiento del 29/11 deja de estar vigente.
- **Obstáculo observado:** `git pull --ff-only` y la consulta de la rama remota siguen devolviendo `c15320c`; `9348204` no existe localmente. Se pidió la publicación o ubicación de los tres commits de revisión. No se afirma haber leído una entrada que aún no está disponible ni se reproducen sus correcciones. Se continúa M18, independiente de esos archivos.
- **Decisión leída en código:** `IAuditWriter` no admite una transacción externa; `Core/Auditing/AuditWriter.cs` guarda en `CoreDbContext`. M18 incorpora `season_changes` en su propio contexto: fotografía anterior/posterior, versión, fecha y atribución humana congelada, en el mismo guardado y transacción de la campaña. No se añade un tipo a la auditoría central ni una dependencia externa.
- **Trabajo en curso:** modelo y servicio M18, migración, retirada explícita, proyecto de pruebas físicas. La puerta incorporará las migraciones de Assistant y SchoolCampaign, ausentes de su etapa 4. Todavía no hay nueva corrida ni se atribuye certificación a estos cambios.

### 2026-11-30 00:46 -05:00 · revisión del líder técnico sobre `c15320c`

- **Artefacto revisado:** rama `trabajo/cierre-web-20261126` en `c15320c` (producto `e765097`), en un clon limpio descargado de GitHub. `main` intacto en `58bb93a6f3021490a14c9144afd31fc7c02458a0`. La rama suma 233 commits y 522 ficheros sobre `main`.
- **Corrección de un error de la dirección, no del ejecutor.** El informe del colíder del 25/11 y el encargo del 26/11 afirmaban que la puerta nunca había pasado 6/6. **Es falso:** `docs/modules/tracking/evidencias/QA-M05B-M06-92EC272-PUERTA-20261009.txt` registra «TODO EN VERDE — las 6 etapas pasaron», `rc=0`, el 09/10/2026. Aquel informe generalizó a toda la historia dos corridas auditadas; el líder técnico lo avaló sin abrir esa evidencia. El ejecutor detectó la contradicción el 26/11 y conservó el registro histórico en lugar de reescribirlo: correcto. Lo que sí es cierto es que **ninguna puerta 6/6 se ha ejecutado sobre el árbol integrado**.
- **Inconsistencias encontradas y corregidas en esta revisión:**
  1. **`test:services` fallaba en `c15320c`**, y como forma parte de la etapa 1 de la puerta, **el árbol del MVP no podía pasar ni la primera etapa**. La aserción exigía el literal `catalogHome, servicesHome, crmHome`; al insertarse `salesHome` dejó de coincidir sin que se rompiera lo que su título protege. Ahora comprueba el orden. Commit `5262984`.
  2. **La pantalla de Auditoría mostraba códigos técnicos**: `service_order` (escrito por `ServiceOrderTransitionService`) y `knowledge_article` (escrito por `EditorialAuditProjection`) no tenían etiqueta. La prueba de vocabulario no lo veía porque solo comprueba las contribuciones registradas. Commit `7cdf686`.
  3. **`docs/ROADMAP_MODULAR.md`**: la tabla contradecía la cabecera del MVP (M11 sin «aplazado», M12 como chatbot con IA, M18 con agentes de IA). Alineada.
  4. **`docs/ARQUITECTURA_MODULAR.md`**: declaraba para M18 dependencias de M03 y M04 que el código no tiene (`SchoolCampaignModule.cs:13`: duras `core` y `catalog`, ninguna blanda). Alineada. Si M18 llega a crear pedidos o a enlazar cuentas de cliente, esas dependencias vuelven.
- **Verificado después de corregir, en este entorno:** etapa 1 completa —los doce pasos de `correrPasosDelFrontend`, `verificar.mjs:2085-2103`— en verde; tipos del arnés e2e `rc=0`. Las dos correcciones de prueba se rompieron a propósito y se vieron en rojo antes de restaurarlas. **Etapas 3 a 6 no ejecutadas aquí**: este entorno no tiene .NET ni Docker.
- **Comprobado y conforme, sin cambios:** Docker publica PostgreSQL, API y pgAdmin solo en loopback (`docker-compose.yml:34,88,113`); `external_settlement_id` con índice único filtrado (`OrderPaymentConfiguration.cs:92-95`); ninguna clave foránea hacia el esquema `core` en ninguna migración de módulo; plazo de pago por defecto 48 h (`SalesSettingsKeys.cs:10`); código de pedido año-correlativo (`OrderCode.cs:73`); SPEC de M10 y M18 presentes; fronteras del frontend sin violaciones; ninguna credencial ni fichero de `tmp/` versionado (`.gitignore:33`); M18 registra quién atendió cada solicitud con el trío de atribución (`school_campaign.events`).
- **Pendiente, para el ejecutor:**
  1. **M18 no tiene ninguna prueba** y **el cambio de descuento de una campaña no deja rastro**: `SchoolService.SaveSeasonAsync` (`SchoolService.cs:24-29`) modifica `DiscountPercent` sin evento ni auditoría. Un descuento que nadie sabe quién puso es justo lo que la atribución existe para evitar.
  2. **Ejecutar la puerta completa sobre el HEAD con estas correcciones.** La última canónica es la octava, sobre `8a3481f`: etapas 1 a 5 verdes y etapa 6 con 198 de 199. Después entraron carrito, serie anual, avisos de pago, nodo de cuenta de cliente, M12 y M18 sin pasar por ninguna puerta.
  3. **Inventario mínimo del rescate:** qué de las 164 referencias no está en el árbol integrado. La clasificación completa quedó aplazada por el mandato del MVP; sin ese inventario no se puede afirmar que no se perdió nada.
  4. **Revisión visual** de las pantallas nuevas, bloqueada en la sesión del ejecutor.
- **Errores propios de esta revisión:** busqué las migraciones de M12 solo en `Migrations/` y por un momento las di por ausentes (están en `Data/Migrations/`, tres); sospeché que `System.Security.Cryptography.Pkcs` era una dependencia nueva sin uso, y la fijó `3db0b09` el 28/10 como parche de seguridad de una transitiva; el primer intento de registrar el vocabulario importaba un fichero que la barrera de fronteras no permite, y la barrera lo cazó; y una sustitución en la prueba de vocabulario alcanzó dos bloques, que la propia prueba detectó. Ninguno llegó a un commit.

### 2026-11-30 00:22 -05:00 · versión funcional guardada y disponible

- **Commit de producto:** `e7650978ad0b1711c4a329659a03afd553c509e9`, «Completa el MVP WEB con Asistente y Campaña Escolar»: treinta archivos, sin credenciales, configuración de máquina ni paquetes nuevos. El árbol quedó limpio al terminar ese commit. Esta anotación y las cabeceras documentales se guardan después como constancia de ese artefacto.
- **Observado después de desacoplar los procesos de la sesión:** API con CORE y doce módulos WEB activos; tienda respondiendo en loopback. Los servidores se dejaron ejecutándose en segundo plano. Las instrucciones de acceso y las credenciales generadas están en almacenamiento local ignorado por Git.
- **Entrega funcional:** catálogo, contenido, clientes, compra con pago manual, servicios y seguimiento, B2B, portal, reportes, ayuda editorial y campaña escolar reunidos. Recorridos y límites descritos en las entradas anteriores. La revisión visual sigue pendiente por la política del navegador; la certificación sigue aplazada por JP. M11 y ERP no forman parte de este MVP. No se afirma 6/6.

### 2026-11-30 00:20 -05:00 · recorridos integrados completos y empaquetado del MVP

- **Artefacto:** `e938535` más cambios que se guardan en la rama `trabajo/cierre-web-20261126`. Main sigue en `58bb93a6f3021490a14c9144afd31fc7c02458a0`. La base de demostración y su configuración son locales; no entran en el commit.
- **Observado:** alta del cliente, envío al capturador SMTP y verificación real del enlace; carrito de PEN 25; pedido, aviso del cliente, pago manual del personal, preparación, listo y entregado. El aviso no creó un pago. Servicio publicado, orden ligada al cliente, asignación, nota interna y prioridad, avance hasta listo y lectura desde el portal sin revelar la nota interna. B2B recibió solicitud de volumen, generó cotización de PEN 300 y la expuso al cliente correspondiente. El portal reunió su pedido y su trabajo. M10 leyó pedidos, valores y pagos y exportó CSV con identificador de auditoría. Registros `mvp-negocio.log` y `mvp-modulos.log` bajo `tmp/cierre-web/`.
- **Montaje funcional observado:** Asistente y Campaña Escolar se apagaron por la operación real; sus rutas devolvieron 404 y el catálogo siguió disponible. Se reactivaron conservando artículos, temporada y solicitudes. La retirada física del esquema no se ejecutó sobre la demostración. Sus scripts usan objetos explícitos y RESTRICT, dentro de una transacción, para no eliminar relaciones ni vistas ajenas.
- **Compilación:** backend final aprobado, cero advertencias y errores. Frontend final aprobado, incluidos tipos; conserva el aviso de tamaño de paquete (652,79 kB sin comprimir, 183,49 kB gzip). HTML y archivos de la tienda respondieron 200. No se ejecutó una nueva puerta de seis etapas; no se atribuye 6/6 a este MVP.
- **Últimos ajustes:** estilos compartidos movidos a `frontend/src/shared/ui/editorial.css` para que M18 no importe otro módulo; colores ligados al tema existente, aviso ante permisos revocados y actualización de la bandeja. Enlaces privados generados con 32 bytes aleatorios; colegio/grado opcionales admiten ausencia y el reintento contrasta ambos. Se corrigió una descripción de creación documental usando el primer commit real. La primera operación de mover el CSS falló sin cambiar archivos; se aplicó después por el entorno del host.
- **Decisiones conservadas:** Asistente editorial local; M18 texto genérico con producto opcional; Yape manual; recojo en tienda; sin inventario; sin proveedor de IA o pagos nuevo. Sin paquetes externos añadidos. Composición candidata anterior del Asistente conservada fuera del flujo. No se descartaron nuevas ramas rescatadas en esta continuación; su clasificación exhaustiva se aplaza.
- **Disponibilidad:** servidores locales preparados para arrancar en segundo plano; scripts y credenciales ignorados por Git, con puertos limitados a loopback. Catálogo, campaña, preguntas, pedidos, trabajo y cotización de muestra permanecen disponibles. Ningún dato corresponde a una compra ni a una persona real.
- **Límites y pendientes explícitos:** el navegador bloqueó la adquisición de la pestaña local, por lo que no se afirma una inspección visual de las pantallas nuevas. Certificación canónica, acreditación temporal de cobertura total de pagos y clasificación restante de rescates quedan para la fase posterior solicitada por JP. M11 sigue aplazado, ERP fuera. No hay preguntas de producto que impidan usar el MVP.

### 2026-11-30 00:12 -05:00 · recorridos persistentes del MVP y preparación de la tienda

- **Artefacto:** `e938535` más cambios locales de Asistente, Campaña Escolar y composición WEB. Main intacto. Se continúa con el mandato funcional de JP, sin ejecutar una puerta canónica nueva.
- **Observado por HTTP contra la aplicación real:** trece módulos activos contando CORE; M11 no está incluido. Asistente guarda borrador privado, publica, responde, retira y republica conservando contenido. Campaña Escolar publica temporada, recibe una lista una sola vez ante reintento, cotiza PEN 26,10 con descuento del 10 %, acepta por enlace privado y pasa por lista para recoger hasta entregada. Los datos permanecen en la base separada de demostración. Registro local `tmp/cierre-web/mvp-recorridos.log`, salida 0.
- **Instalación observada:** el instalador real aplicó todos los esquemas. La activación inicial quedó esperando porque el arranque de desarrollo no reiniciaba tras activar; se habilitó el reinicio únicamente en el supervisor local. En esta continuación los procesos habían terminado: mi primer comentario tomó el registro de arranque histórico como estado actual. La petición devolvió conexión rechazada; corregí esa interpretación, arranqué ambos procesos y solo entonces repetí el recorrido con éxito.
- **Bloqueo visual:** el control del navegador rechazó adquirir la pestaña local por su política de URL. No se eludió ni se sustituyó por otro motor de navegador. Los resultados anteriores son de API y persistencia, no una comprobación visual. Queda pendiente observar las pantallas nuevas en navegador.
- **Demostración tangible:** se reutilizó el cargador existente por API: cuatro marcas, nueve categorías y veinte productos ficticios con variantes e imágenes de muestra. Se preparó un capturador SMTP local, limitado a loopback, sin envío a terceros ni datos reales. Su primera prueba detectó la variable SMTP ausente; se generó una credencial exclusivamente local y se preparó el reinicio. La configuración y las credenciales están ignoradas por Git.
- **Código/documentación:** se corrigieron comentarios obsoletos en AssistantModule, navegación y LectoresMonetarios. El pago manual existe; lo pendiente en reportes es acreditar desde qué fecha su cobertura es completa. No se inventa esa fecha. No se añadieron paquetes; Mailpit reutiliza la imagen de desarrollo ya existente.
- **Sin comprobar aún:** compra completa en esta instancia, correo tras el reinicio, recorridos de servicios/portal/reportes y pantallas nuevas. Certificación integral aplazada por JP; no hay 6/6.

### 2026-11-29 18:26 -05:00 · Asistente y Campaña Escolar implementados para el MVP

- **Base:** `e938535`, avisos guardados y empujados a la rama de trabajo; main intacto. Nuevos cambios todavía locales.
- **Asistente:** pantallas públicas y panel, borradores/publicación/retirada, preguntas exactas y sugerencias, sin proveedor externo. Se reutiliza la persistencia editorial y se añade historia de autoría. Se conecta la identidad real del host y la autoridad CORE por operación; se retira assistant de cuarentena. Se descarta activar la composición candidata que siempre deniega y carece de lectura administrativa: se conserva su código, fuera del recorrido MVP. Las fuentes públicas son páginas de la propia tienda.
- **Campaña Escolar:** módulo nuevo, temporadas/ofertas, listas genéricas, selección opcional de catálogo, presupuesto, aceptación por enlace privado y atención hasta entrega. La pregunta pendiente sobre líneas concretas o genéricas se resuelve a favor de texto genérico con asociación opcional, evitando obligar a crear productos para cada necesidad. Sin inventario ni cobro ni IA. Esquema local y migración EF generada, sin paquetes externos nuevos; referencias a proyectos propios ya presentes.
- **Observado:** compilación backend del Asistente aprobada; migración M18 generada después de restaurar sus referencias; tipos frontend de ambos módulos aprobados. No se ejecutan suites exhaustivas por el mandato MVP. Instancia separada preparada para el recorrido funcional; configuración privada ignorada por Git, sin sustituir .env ni la base de desarrollo.
- **Errores corregidos:** retirada textual de assistant eliminó también un argumento de una función histórica; compilación lo detectó y se repuso. El hook de permisos expone hasOperation, no has; corregido. El proyecto nuevo necesitaba restaurar referencias antes de generar la migración; se hizo. Ninguna de estas incidencias se presentó como verde.
- **Pendiente inmediato:** arrancar y recorrer la instancia, completar los huecos visibles detectados, y registrar qué funciona. La puerta completa sigue aplazada, sin 6/6.

### 2026-11-29 18:12 -05:00 · JP cambia la prioridad: terminar el MVP funcional y visible

- **Mandato nuevo, prevalente:** JP pide terminar SILLAR WEB a nivel funcional y visible; pospone validaciones y certificaciones y pide retirar lo que prolongue ese objetivo. Se mantiene un único ejecutor. El entregable pasa a ser un MVP tangible; la puerta 6/6 deja de bloquear esta entrega. No se afirmará una certificación que no se haya ejecutado.
- **Decisión de trabajo:** completar pantallas, persistencia y recorridos principales; solo compilación y comprobaciones de funcionamiento necesarias. Se aparcan la batería completa, nuevas mutaciones deliberadas, acreditaciones exhaustivas y clasificación de todas las ramas rescatadas. M11 sigue aplazado, ERP fuera, rama de trabajo sin fusionar a main. La bitácora sigue registrando decisiones y límites.
- **Último resultado ya terminado:** `avisos-regresion-01`: CORE 488/488 y CRM 132/132; Ventas 811 aprobadas y 1 fallida de 812, cero omitidas. La única fallida esperaba la lista antigua de migraciones; se añade `20261129195655_AvisosDePagoDelCliente` a esa expectativa. No se repite la suite completa por el nuevo mandato. La negativa de transacción de otra instalación pasó dentro de esa corrida. `crm-cascada-02`: 2/2, FK Ventas → CRM conservada (1 antes y después), salida 0. Bases propias retiradas.
- **Prioridad funcional:** conectar Asistente a tienda/panel usando persistencia existente y permisos de CORE; construir Campaña Escolar como recepción de listas de texto y atención por personal, con vínculo opcional a productos concretos. Las listas genéricas no se fingirán productos ni se cobrarán automáticamente. Completar después los huecos visibles restantes y dejar una instancia ejecutable.
- **Estado:** avisos de pago construidos; ciclo ampliado todavía no ejecutado. Asistente aún no montado, Campaña Escolar aún por construir. Sin 6/6. La revisión automática por cuota volvió a detener una lectura; JP restableció y cambió el alcance en este momento.

### 2026-11-29 17:45 -05:00 · avisos de pago: negativas demostradas y contaminación del arnés CRM reproducida

- **Artefacto:** `f10c14a54e3d5d79e1dfb01651d0e506ac0cc3d7` más cambios locales. No hay nueva corrida canónica: siguen acreditadas 1–5 de la octava y 198/199 en su etapa 6, sin omitidas; no hay 6/6.
- **Observado:** `avisos-fisicas-01`, 79/79, cero omitidas, salida 0, con Down/Up vacío. `avisos-integracion-01`, 2/2, cero omitidas, salida 0: escritor real CRM, pool de una conexión, concurrencia/reintento, rollback ajeno y sesión revocada durante bloqueo. Se añadió después negativa de transacción de otra instalación; todavía no está acreditada. Tipos frontend y E2E aprobados; barreras de fronteras 34/34 e higiene 18/18.
- **Controles negativos:** `avisos-mutacion-01`, salida 0 del arnés: sin triggers de aviso/historial, 0/4; restaurados, 4/4. Sin guarda de nodo CRM, 1/2 (el CHECK de blanco sigue actuando); restaurada, 2/2. Sin segunda lectura de sesión tras bloqueo, 0/1; restaurada, 1/1. Todos sin omitidas. La FK aún rechazaba borrar un aviso enlazado con 23503: ese rechazo no se confundió con el trigger 23514 que se estaba probando. Fuente `AvisosDePago.cs` restaurada y SHA-256 coincidente `694f214017fa0afad75f9674c7d60cbabab9137c381fb2b844ff69eba820a03a`; API recompilada sin errores ni advertencias.
- **Dependencia:** `Sillar.Modules.Sales.Tests.csproj` referencia ahora el proyecto CRM para verificar su productor real. Es código propio, sin paquete externo ni nueva licencia de tercero; ensamblado observado 390144 bytes, solo referencia de pruebas, sin aumentar el despliegue (CRM ya se incluía). El árbol no declara LICENSE raíz; no se inventa una licencia. Se mantiene la frontera de producción Ventas → CRM.Contracts.
- **Hallazgo reproducido:** `crm-cascada-01` instaló CORE/Catálogo/CRM/Ventas en base propia. Test13 CRM aprobó 1/1, pero las FK Ventas → CRM pasaron de 1 a 0; el observador terminó en rojo (salida 1) y retiró su base. `DROP SCHEMA crm CASCADE` seguido de migrar solo CRM no recompone las relaciones externas. Test12 usa el mismo patrón. La puerta comparte la base de etapa 5: sus verdes anteriores no acreditan la conservación de estas FK durante la suite.
- **Corrección en verificación:** `CrmPersistenceTests.cs` encierra ambas retiradas en una transacción con savepoint, crea una FK testigo real y exige restaurarla. Test13 ejecuta el SQL generado por las migraciones reales dentro de la misma transacción; no se precrea el esquema. El rollback devuelve todos los objetos originales y el Dispose elimina el testigo. Se descarta reinstalar solo CRM como limpieza y no se relajan guardas del producto.
- **Obstáculo:** revisión automática por cuota interrumpió el intento anterior de crear el observador de cascada; no se ejecutó entonces. JP restableció y pidió continuar; se creó y ejecutó en esta continuación. **Error propio menor:** intenté leer un nombre supuesto `LectoresMonetariosTests.cs` inexistente; no inferí ausencia de cobertura y localicé después `MonedaYAgregadosMonetariosTests.cs` con el inventario real.
- **Pendiente:** observar la corrección de cascada, regresiones completas CRM/Ventas y utilidad compartida CORE, nueva prueba de otra base, ciclo de navegador de avisos, cierres restantes y puerta completa. `main` intacto.

### 2026-11-29 15:02 -05:00 · CRM verde y aviso de Ventas integrado para verificación

- **Artefacto:** `f10c14a` más cambios locales. `crm-atribucion-02`: **132/132**, cero omitidas, salida 0, 1 minuto 2 segundos; base propia eliminada. Compilación API previa: cero errores y advertencias. Migración sobre cuentas anteriores exige nodo explícito, conserva fechas y rechaza Down con cuentas. Tipos frontend `avisos-tipos-01`: salida 0.
- **Cambios:** nuevo contrato y productor de atribución CRM; utilidad de nodo movida a Shared.Data manteniendo fachada CORE; migraciones EF `20261129195032_NodoDeCuentaDeCliente` y `20261129195655_AvisosDePagoDelCliente`; evidencia replicada de aviso, FK compuesta al historial, rutas propias, bandeja de atención y formularios públicos/administrativos. SQL y baja modular incluyen sus guardas. Ninguna dependencia nueva.
- **Observado visualmente:** captura móvil preservada de `m03-ciclo-04`: código `2026-0001`, importe PEN, plazo configurado y texto explícito sin reserva. Esa imagen pertenece a `f10c14a`, antes del formulario de aviso; no acredita el formulario nuevo.
- **Documentación corregida:** SPEC CRM seguía encabezada «Borrador, listo para construir» y 1.0.0 pese al código 1.2.0. Se declara ahora 1.3.0 con su ampliación y se distingue el cierre histórico del pendiente actual. La creación documental se contrasta con el commit de incorporación. SPEC Ventas incorpora aviso, limitaciones y evidencia por artefacto, sin transferir resultados.
- **En ejecución:** pruebas físicas focalizadas de Ventas, Down/Up vacío y regresiones. Pendientes todavía controles negativos deliberados, sesión real con bloqueo en avisos, ciclo de navegador ampliado, restantes módulos y puerta completa.

### 2026-11-29 14:56 -05:00 · nueva persistencia CRM: primer resultado físico y corrección del arnés

- **Artefacto:** `f10c14a` más cambios locales de atribución. `crm-atribucion-01`: **129 aprobadas/3 fallidas de 132**, cero omitidas, 56 segundos, salida 1; base propia eliminada. Migración `20261129195032_NodoDeCuentaDeCliente` aplicada sobre base vacía; negativa sin nodo y preservación de fechas alcanzadas dentro de su prueba.
- **Errores propios:** el fixture construía `HttpContextAccessor` en un helper asíncrono; su valor AsyncLocal no volvía al contexto del llamador, por lo que dos lecturas recibían sesión nula. Se usa un accesor de contexto explícito en las pruebas. La tercera negativa esperaba PostgresException directamente, pero EF envuelve SQLSTATE 55000 en InvalidOperationException; se comprueba ahora la excepción raíz exacta y su estado. No se afloja ninguna guarda del producto.
- **Implementado, todavía sin acreditar:** contrato CRM de lectura en la transacción del llamador, comprobación de sesión revocada/caducada y ficha activa; modelo de avisos separado del pago, autoría y referencia del historial en Ventas. El nuevo aviso relee después del bloqueo, acepta el mismo reintento incluso si el personal ya atendió el pedido, y rechaza otro contenido para esa identidad. Hasta 20 avisos por pedido: superado ese límite, se pide coordinar con la tienda. Los avisos tardíos no rescatan un vencido; los estados ya en verificación conservan su política previa.
- **Siguiente:** repetir CRM, generar y completar migración de avisos, probar su atomicidad y negativas, y acreditar interfaz. Sin nuevas dependencias ni nueva puerta canónica.

### 2026-11-29 14:46 -05:00 · ciclo público de M03 aprobado; atribución de avisos en construcción

- **Artefacto observado:** `f10c14a54e3d5d79e1dfb01651d0e506ac0cc3d7`, árbol limpio durante `m03-ciclo-04`, respaldado en la rama remota. Resultado **1/1**, cero omitidas, salida 0, 11 minutos completos; el recorrido duró 1,8 minutos y el stack propio quedó retirado. Comprueba configuración, compra pública, reintento, aislamiento entre clientes, pago vencido, permisos y reinstalación (`e2e/tests/zz-z-m03-ciclo.spec.ts:140`). No es una nueva puerta canónica; sigue sin 6/6.
- **Decisión siguiente:** el aviso «informé que pagué» será evidencia separada del pago acreditado. Su autoría congelará nombre, identificador local de cuenta y nodo de pertenencia; no se inventará una identidad administrativa ni habrá FK desde evidencia replicada a cuenta local. El aviso no registra importes cobrados ni promete existencias.
- **Leído:** CRM no conserva todavía el nodo de pertenencia de la cuenta; el origen de la ficha replicada no lo sustituye. Se aplica el patrón existente de CORE: cuentas nuevas capturan el nodo al nacer; cuentas anteriores solo se completan con el nodo explícitamente configurado en la conexión de migración. Si falta y hay cuentas, la migración aborta sin cambios. Se comparte la utilidad en Shared.Data y se conserva la fachada de CORE para compatibilidad, sin referencia CRM → implementación CORE ni dependencia nueva.
- **Descartado:** atribuir al cliente el nodo de origen de su ficha, usar identificador cero, atribuirlo a «Sistema», o contabilizar su aviso como cobro. La transición automática tendrá los tres campos de personal nulos y referencia a la evidencia humana del cliente.
- **Entorno:** la revisión automática rechazó la última escritura de borradores por cuota; no se ejecutó. JP restableció y pidió continuar. Se recuperó el resultado del ciclo desde su registro, sin deducirlo del tiempo transcurrido.
- **Sin comprobar:** nueva persistencia/aviso todavía por implementar, cierres de los restantes módulos y puerta completa. `main` intacto.

### 2026-11-29 08:15 -05:00 · CORE y Ventas completos; repetición pública siguiente

- **Artefacto:** cambio local sobre `595914b740c9b96d24691435cdd39ce71635d474`, fijado en el commit siguiente. Fuentes de backend sin modificaciones durante ambas suites. `core-autoridad-01`: **488/488**, cero omitidas, salida 0, 23 segundos; `ventas-autoridad-01`: **792/792**, cero omitidas, salida 0, 9 minutos. Ambas bases propias retiradas. CORE conserva una advertencia CS8765 en `BaseGuionada.cs:188`, fichero no modificado; no se declara compilación de pruebas sin advertencias.
- **Acreditado:** misma conexión y transacción para releer autoridad (`backend/Sillar.Core/Modularity/ModuleAuthorization.cs:20`), guarda en cobro/gestión (`backend/Sillar.Modules.Sales/Pedidos/GestionDePedidos.cs:124`), rechazo sin productor y de una base distinta, rollback ajeno, revocación tras espera y todas las regresiones de los dos proyectos. La mutación anterior volvió a verde con restauración exacta; no se repite sin un cambio que lo justifique.
- **Arnés:** tipos E2E corregidos salida 0 en `m03-ciclo-tipos-04`. Se preservó el contexto del fallo anterior antes de la repetición. El siguiente ciclo se ejecutará con árbol limpio e incorporará compra pública y la autoridad corregida; todavía no tiene resultado.
- **Leído para el siguiente pendiente:** la cuenta de cliente es local y su ficha se replica (`backend/Sillar.Modules.Crm/Domain/CustomerAccount.cs:8`). El aviso humano necesita atribución explícita sin confundir el origen de la ficha con el nodo de la cuenta; se conserva un borrador local, sin implementar ni dar por acreditado ese flujo.
- **Errores de trabajo:** varias búsquedas iniciales supusieron rutas de clases; cuando no existieron se localizaron por contenido. No se tomó el resultado vacío como ausencia del servicio. La corrección funcional demostrada sigue siendo el agotamiento de conexiones, no esas búsquedas.
- **Estado:** sin nueva puerta canónica; sin 6/6. No hay nuevas dependencias, claves ni configuración local en el cambio. `main` sigue en `58bb93a6f3021490a14c9144afd31fc7c02458a0`.

### 2026-11-29 08:03 -05:00 · autoridad transaccional: verde focal y negativa demostrada

- **Artefacto:** cambios locales sobre `595914b`, en `IModuleAuthorization`, `ModuleAuthorization`, `GestionDePedidos`, sus pruebas y las SPEC de CORE/Ventas. `cobro-pool-02`: **20/20**, cero omitidas, salida 0, 1 minuto 54 segundos de pruebas. Incluye una conexión, rollback del llamador, rechazo de Repeatable Read/Serializable y revocación de permiso o sesión mientras cobro/gestión esperan una fila bloqueada.
- **Control negativo observado:** `cobro-mutacion-01` sustituyó temporalmente la segunda lectura por la fotografía previa. La prueba de revocación terminó **0/1**, sin omitidas: no lanzó la excepción esperada. Restaurada la fuente exacta SHA-256 `37abb3a0636314cc1bcfc070e2fa18546a880138aa5915f8f06901124658d7e4`, la repetición terminó **1/1**, sin omitidas. API recompilada sin advertencias, salida global 0, base propia eliminada. No queda la mutación.
- **Ampliación antes de la suite completa:** se comprueba también la negativa cuando falta el productor transaccional y cuando la transacción pertenece a otra base. Estos casos adicionales aún no se dan por aprobados. Se corrige el diagnóstico viejo del fixture que afirmaba que Ventas no estaba incorporado a la puerta, y su comentario limitado a cuatro pruebas que ya no describe su uso.
- **Sin comprobar:** suite completa de CORE/Ventas sobre este cambio, recorrido público corregido y puerta canónica. La última puerta completa sigue siendo la octava, sin 6/6. Sin dependencias nuevas.

### 2026-11-29 07:17 -05:00 · reproducido el agotamiento de conexiones del cobro

- **Artefacto:** producto `595914b` sin alterar; nueva prueba física local y corrección del selector E2E aún sin commit. `cobro-pool-01`: **0 aprobadas/1 fallida**, cero omitidas, salida 1; base propia retirada. El error real fue `connection pool has been exhausted`, límite una conexión y espera 3 segundos, desde `ModuleAuthorization` llamado después del bloqueo en `GestionDePedidos.RegistrarPagoAsync`.
- **Decisión aplicada:** extender `IModuleAuthorization` con lectura dentro de la transacción del llamador. La implementación ausente rechaza con 503. CORE presta un contexto sobre esa conexión, verifica misma dirección/base y aislamiento Read Committed, y reutiliza la misma evaluación de licencia, activación, sesión y permiso; no abre otra conexión ni confirma, revierte o cierra la ajena. Ventas usa este camino también si recibe una transacción ya abierta y abre las propias explícitamente con Read Committed.
- **Descartado:** aumentar el pool o conservar el permiso previo; ninguno resuelve la dependencia circular ni una revocación durante la espera. Se adaptan los dobles existentes de Ventas y la construcción directa de CORE. Sin migración ni dependencia nueva.
- **Verificación siguiente:** conexión única, rollback ajeno, rechazo de aislamientos con instantánea antigua y revocación de permiso/sesión bajo bloqueo real. Todavía no se afirma verde del cambio.

### 2026-11-29 07:14 -05:00 · ciclo público rojo y reproducción de autoridad en preparación

- **Artefacto observado:** `595914b740c9b96d24691435cdd39ce71635d474`, árbol limpio durante `m03-ciclo-03`. Rama empujada; `main` intacto. El ciclo ampliado terminó **0 aprobadas/1 fallida**, sin omitidas, salida 1; el stack propio fue retirado. No es una corrida canónica ni acredita el resto del recorrido.
- **Error propio del arnés:** el alta de cliente esperaba `getByLabel('Correo', { exact: true })`; el contexto de error muestra el campo, pero el texto de la etiqueta incluye la marca de requerido. Se usa el nombre accesible del textbox para correo y la etiqueta no exacta para contraseña, como los recorridos CRM existentes. Se limita cada acción a 20 segundos: el límite global de 15 minutos sigue reservado para el ciclo físico completo, no para esperar un selector inexistente.
- **Leído:** `GestionDePedidos` relee CORE después del bloqueo usando la autoridad ordinaria. **Deducido, pendiente de demostrar:** con el pool limitado a una conexión esa relectura puede esperar la conexión que el propio pedido retiene. Se añade `CobroConConexionUnicaTests`, con instalación real, sesión y permisos persistentes; el registro de módulos en memoria es el único doble de disponibilidad. Se prepara también revocación mientras la operación espera una fila bloqueada.
- **Entorno:** la revisión automática rechazó ejecutar la consulta de estado por cuota agotada; JP restableció y pidió continuar. Se recuperó el resultado del fichero, no del silencio. Los borradores permanecieron fuera del producto mientras el ciclo estaba activo. Sin dependencias nuevas.
- **Pendientes:** confirmar la reproducción y corregir si corresponde; repetir compra pública; aviso del cliente separado del cobro, restantes módulos y puerta completa. No hay 6/6.

### 2026-11-28 22:29 -05:00 · configuración física aprobada y control negativo del historial

- **Artefacto:** cambios locales sobre `101d2778f73d494534eebb79d347258d3549e5fb`, que se fijan en el commit siguiente. Backend sin cambios durante la suite; las mejoras de interfaz y la bitácora se completaron mientras corría. `configuracion-fisicas-02`: **788/788**, cero omitidas, salida 0, 7 minutos 31 segundos. Base propia eliminada. Down completo sin datos y Up posterior terminaron 0 antes de las pruebas.
- **Observado:** se conserva el máximo histórico de la serie y un rollback devuelve el número; la edición conserva fotografía de autoría; un fallo al insertar evidencia no confirma la configuración sola. Las guardas internas rechazan lectura, escritura e historial sin permiso; los datos inválidos y una versión antigua no modifican configuración.
- **Control negativo observado:** `configuracion-mutacion-01`, en otra base propia. Desactivar únicamente el trigger de historial produjo **0 aprobadas/2 fallidas**: SQL pudo actualizar y borrar sin la excepción esperada. Al habilitarlo, **2/2**, cero omitidas, salida global 0. Se eliminó la base; no se alteraron fuentes ni binarios para este control.
- **Interfaz:** se impide confirmar con una cantidad editada sin guardar; solo se edita una línea a la vez y se puede restablecerla. Guardar una representación equivalente como `02` libera la confirmación. Los campos numéricos conservan texto mientras se editan para no introducir NaN al vaciarlos. Tipos frontend y E2E finales salida 0; fronteras 34/34 e higiene 18/18 acreditaron la composición del cambio.
- **Siguiente:** ciclo M03 ampliado sobre commit limpio, todavía sin resultado. No hay nueva puerta canónica. Sigue pendiente el aviso del cliente, la comprobación del cobro con pool único y los restantes cierres del producto.

### 2026-11-28 22:20 -05:00 · configuración y serie anual integradas; repetición física pendiente

- **Artefacto:** `101d2778f73d494534eebb79d347258d3549e5fb` más cambios locales. Nuevos `CheckoutSettings`, `CheckoutSettingsChange`, configuraciones EF, `ConfiguracionDeCompra`, rutas HTTP y pantalla de configuración. Permiso `sales/configure` declarado en CORE y exigido dentro de las operaciones. Publicación separada del plazo e instrucciones, sin autoría interna ni versión de edición.
- **Migración:** `20261128223201_ConfiguracionDeCompraYSerieAnual`, generada por EF y completada con semilla 48 horas, historial inmutable, negativa de reversión con evidencia y elevación del contador anual. No se reescriben códigos históricos ni se elimina un contador al revertir. El código nuevo usa el año de Lima y ámbito fijo de instalación, no el nombre del nodo. Sin dependencias nuevas.
- **Observado:** compilación backend y generación de migración con salida 0; lógica focalizada **59/59**, cero omitidas. Tipos frontend y E2E salida 0, fronteras **34/34**, higiene **18/18**, sin omitidas. Una advertencia de referencia XML ambigua se corrigió después de la primera compilación.
- **Primera suite física:** **786 aprobadas y 2 fallidas de 788**, cero omitidas, 5 minutos 58 segundos, salida 1; base propia eliminada. La migración Up se aplicó. Las pruebas rojas eran de continuidad de serie y guarda Down; ambas se detuvieron antes de ejecutar SQL porque `ExecuteSqlRawAsync` interpretó las llaves de regex como parámetros de formato. **Error propio del arnés:** se reemplazó por DbCommand literal unido a la misma transacción. No se cambió la regla del producto para obtener verde.
- **En ejecución:** repetición completa `configuracion-fisicas-02`, añadiendo Down completo sin datos y Up posterior. Todavía no se afirma su resultado. Las 779 pruebas anteriores pertenecen a `101d277`, no a esta nueva migración.
- **Recorrido preparado:** se amplió M03-CICLO con configuración desde panel, registro y acceso por interfaz, retorno a selección, carrito, negativa HTTP ante precio cambiado, revisión, compra, reintento sin duplicación, aislamiento de otra cuenta y captura móvil. La verificación de correo del cliente efímero se prepara por SQL; este recorrido no acredita entrega de correo. Sigue sin ejecución de navegador del nuevo alcance.
- **Entorno:** una revisión automática agotó su plazo; el reintento permitido funcionó. Más tarde la cuota impidió ejecutar tres comprobaciones; JP restableció y ordenó continuar. Se recuperaron las evidencias y se ejecutaron las comprobaciones, sin atribuir al producto esos rechazos.
- **Pendientes:** aviso del cliente separado de cobro, pool único en la autoridad del cobro, cobertura monetaria M10, resto de cierres WEB y puerta completa. No hay nueva corrida canónica ni 6/6.

### 2026-11-28 · 17:29 -05:00 · carrito físico acreditado; numeración y configuración en construcción

- **Artefacto observado:** `101d2778f73d494534eebb79d347258d3549e5fb` limpio durante `carrito-fisicas-02`: Catálogo **59/59**, Ventas **779/779**, cero omitidas, salida 0. Ventas duró 6 minutos 13 segundos. Base propia eliminada al terminar. La rama remota quedó respaldada hasta este commit; `main` intacto.
- **Acreditado físicamente:** dos confirmaciones simultáneas con autoridad monetaria CORE crean un pedido; una conexión basta para checkout; SQL no reescribe ni borra su identidad. No acredita todavía el pool de una conexión del cobro manual ni el recorrido público.
- **Decisión de producto aplicada a continuación:** el mandato vigente de JP prevalece sobre la antigua ratificación con prefijo. Los pedidos nuevos usarán `2026-0147`, con contador anual de la instalación WEB, independiente del nombre del nodo; los códigos históricos siguen reconocibles y no se reescriben. La migración elevará el contador hasta la mayor numeración ya conservada. No se construye federación ERP.
- **Configuración elegida:** tabla local propia con plazo inicial de 48 horas, rango de edición 1–720 horas naturales, celular/titular Yape e instrucciones opcionales sin datos inventados. Se conserva el plazo de cada pedido. Configuración y fotografía de su autor se guardarán juntas, con historial local inmutable; el panel no migrará. La comparación de versión impedirá sobrescribir una edición concurrente.
- **Pruebas históricas:** las pruebas de captura de etiqueta se adaptarán a la captura anticipada del plazo, manteniendo las barreras de conexión, transacción y rollback. La negativa por falta de etiqueta deja de representar el contrato vigente: se registra esta sustitución, sin saltar pruebas. El reconocedor y el compositor antiguo se conservan para compatibilidad de datos y los candidatos de correlación aplazados.
- **Sin comprobar:** los cambios descritos como siguientes aún son borradores; no se anticipa su compilación. Sin dependencias nuevas. La puerta canónica permanece en la octava corrida, 1–5 aprobadas y etapa 6 con 198 aprobadas/1 fallida, sin 6/6.

### 2026-11-28 · 17:20 -05:00 · precio revisado: negativa demostrada y restauración exacta

- **Artefacto:** cambios locales sobre `4dea009a663b62150e3c03703c780dffff39971e`. Suite física inicial de carrito: Catálogo **59/59**, Ventas **775 aprobadas y 1 fallida de 776**, cero omitidas, salida 1; limpieza completada (`carrito-fisicas-01`). Los doce casos nuevos pasaron; la roja fue el inventario explícito de escritores, que detectó `CarritoDeCliente`. Se incorpora con comprobaciones de que no inserta pedidos ni pagos y delega la compra en `CreadorDePedidos`; no se elimina la barrera.
- **Control negativo observado:** al retirar exclusivamente la comparación de revisión, el caso de precio cambiado terminó **0 aprobadas, 1 fallida**, esperado `PreciosCambiados`, observado `Ninguno`: nació el pedido indebido. Restauración exacta SHA-256 `2126c902ab9ebd092877c4227c149036bcdd6804f7dea23f81ef818b40b31d5e`; repetición **1/1**, sin omitidas, API recompilada, salida global 0 y base propia eliminada (`carrito-mutacion-01`). No queda mutación aplicada.
- **Trabajo adicional:** moneda congelada en detalle/lista propios, paginación de servidor y panel; pruebas preparadas de dos confirmaciones simultáneas con CORE monetario real, pool de una conexión y SQL que intenta reescribir/borrar la identidad. Estas pruebas adicionales aún no se dan por aprobadas. La prueba de conexión única de checkout no sustituye la pendiente del cobro manual.
- **Interfaz:** `pnpm typecheck` salida 0 (`carrito-tipos-04`), higiene 18/18 sin omisiones. Fronteras 34/34 anteriores corresponden a la composición de este cambio. El recorrido público todavía no se ejecutó.
- **Entorno:** otra consulta fue rechazada por cuota de revisión automática; JP restableció y ordenó continuar. Se recuperó el resultado persistido, sin inferirlo del silencio de los procesos.
- **Pendiente para producto:** quitar requisito de etiqueta de serie y emitir año-correlativo; persistir/configurar plazo e instrucciones de pago; aviso del cliente separado del cobro; acreditar navegador y nueva puerta. Las rutas públicas escritas se consideran en construcción hasta resolver estos puntos. Sin dependencias nuevas.

### 2026-11-28 · 09:50 -05:00 · carrito integrado, verificaciones aún parciales

- **Artefacto:** `4dea009a663b62150e3c03703c780dffff39971e` más cambios locales. Nuevos `IPublicSaleItems`, `PublicSaleItems`, `CarritoDeCliente`, `RevisionDeCarrito`, DTO y endpoints propios. `CreadorDePedidos` comprueba producto publicado, revisión y selección bajo la transacción de pedido. La interfaz de selección, carrito y pedidos se compone desde `routes.tsx`; Catálogo solo conoce el punto de aporte compartido. La guarda de clientes remonta por `customerId` y conserva la consulta al redirigir al acceso.
- **Migración generada:** `20261128144317_ConfirmacionDurableDeCarrito`; revisión local de carrito, intento nullable en pedidos históricos, índice único por cliente/intento, trigger de identidad inmutable y rechazo de Down con confirmaciones conservadas. El script de baja incorpora su función conocida con RESTRICT. Sin claves foráneas de pedidos replicados hacia carritos locales.
- **Observado:** compilación Sales.Tests con salida 0; generación EF salida 0. Catálogo **59/59**, cero omitidas, en la base propia del arnés. Sales sigue en ejecución: no se anticipa resultado. Fronteras frontend **34/34**, cero omitidas, salida 0; tipos canónicos salida 0 en `carrito-tipos-03`.
- **Errores propios:** el integrador se detuvo en una aserción porque supuse una forma de registro DI distinta; leí el registro real, corregí el punto de inserción y repetí. La primera invocación `tsc --noEmit` sobre un fichero con `files: []` terminó 0 sin revisar los proyectos; **no acredita tipos**. Al usar `pnpm typecheck`, apareció `customer.id` inexistente; corregido a `customer.customerId`, repetición 0. Quedan ambos logs, incluido el rojo real.
- **Inspección visual observada:** captura `m03-pedido-entregado-4dea009.png` del ciclo aprobado: estado Entregado, total con PEN, pago tardío con nombre congelado e historial legible. No acredita aún el diseño móvil ni las páginas públicas nuevas.
- **Sin comprobar/completar:** concurrencia de checkout en dos conexiones, control negativo de revisión de precios, recorrido público, moneda en DTO de pedidos propios, paginación efectiva, formato anual sin prefijo, configuración/aviso manual, cobertura M10 y pool de una conexión del cobro. Nada de ello se declara terminado por compilar el carrito. Sin dependencias añadidas.

### 2026-11-28 · 09:41 -05:00 · ciclo físico M03 aprobado; inicio del carrito

- **Observado:** `4dea009` limpio, `m03-ciclo-02.log/.rc`: **1/1**, cero omitidas, salida 0, 7,9 minutos de preparación y ejecución (2,2 minutos de recorrido). Se completaron pago vencido, reintento sin duplicar, revocación de permiso, entrega, vencimiento sin autoría humana, cancelación, baja física doble, negativa de activación sin esquema, doble reinstalación y conservación del catálogo y clientes. La aserción corregida comprobó el texto visible. No es una puerta canónica nueva.
- **Artefacto histórico contrastado:** `git ls-tree` de `e4e95e5e74fa93aeb4b9257f5fd427580dfb2ad8` conserva tablas de carrito y operación de compra, sin archivos en `frontend/src/modules/sales`. El historial de todas las referencias para esa ruta solo contiene `5193ce5`. Esto acredita esas rutas concretas, no descarta que exista trabajo bajo otro nombre. El rótulo histórico «cerrado» no acredita compra pública en el HEAD actual.
- **Decisión siguiente:** carrito persistente por cuenta, selección publicada mediante contrato de M01 y confirmación atómica con identidad durable del intento. Cambio de cantidad invalida revisión; reintentar una confirmación ya registrada recupera el mismo pedido. Una huella de los datos revisados exige nueva revisión si cambian precio, descripción o moneda; no se aceptan precios enviados por el navegador como autoridad.
- **Lectura:** `CreadorDePedidos` comprobaba variante activa, pero no publicación/actividad del producto padre. La guarda se añadirá en esa operación, para cubrir también el camino directo. El borrador se preparó fuera del árbol mientras corría E2E; todavía no está acreditado. Sin dependencias añadidas.
- **Pendiente técnico identificado, no demostrado como fallo:** el cobro del personal relee autoridad CORE después de bloquear el pedido; hay que comprobar el comportamiento con un pool de una conexión. La prueba monetaria previa protege la creación, no acredita este camino nuevo. Se conserva explícitamente como pendiente.

### 2026-11-28 · 09:32 -05:00 · resultado real del ciclo M03 y corrección de su aserción

- **Artefacto observado:** `5193ce5a16847151124429fcb306bcf909882acb`, árbol limpio durante la corrida. `m03-ciclo-01.log/.rc`: **0 aprobadas, 1 fallida, cero omitidas, salida 1**. El recorrido llegó a cobro tardío, reintento sin duplicación, denegación de permiso, entrega, cancelación, baja física y doble reinstalación; se detuvo en la comprobación final de la pantalla vacía. No se acredita el ciclo entero ni una puerta nueva.
- **Error propio:** `e2e/tests/zz-z-m03-ciclo.spec.ts:103` buscaba un encabezado; la captura accesible muestra el texto exacto como párrafo, conforme a `EmptyState`. Se cambia a búsqueda por texto exacto, manteniendo la exigencia de visibilidad. No se altera el producto para satisfacer el selector equivocado. Queda pendiente repetir el ciclo sobre el siguiente commit limpio.
- **Obstáculo de entorno:** la revisión automática rechazó una consulta de resultados por cuota agotada. Esa consulta no se ejecutó; JP reanudó el trabajo al restablecerse. No fue un error del producto ni evidencia de una prueba aprobada.
- **Sin comprobar:** compra pública, carrito y aviso del cliente siguen pendientes. La bitácora no convierte el avance del panel en cierre de M03. Sin dependencias añadidas.

### 2026-11-28 · 00:06 -05:00 · bloqueo de vencimiento demostrado en rojo y restaurado

- **Artefacto:** cambio local de M03 sobre `d94e7f9713ba7cc3763821cae78fd8e49473ca2c`, fijado en el siguiente commit. **Observado:** al retirar `FOR UPDATE SKIP LOCKED`, el caso físico de cobro concurrente falló **1/1** por cancelación de la espera (13 segundos). Se restauraron exactamente los bytes y la repetición aprobó **1/1**, sin omitidas; salida global 0 y API recompilada sin errores para retirar copias del binario mutado.
- **Evidencia:** `ventas-mutacion-01.log/.rc/.resultado`; SHA-256 restaurado `50801c5211ffde0479c71cc720367de07990246c7bedc2c2716b18f2a6dadd4e`. La base propia se eliminó en el `finally`. No queda una mutación aplicada.
- **Precisión documental:** el primer borrador contó 19 casos físicos nuevos; al contrastar las declaraciones se corrigió a **18** antes del commit. El total ejecutado sigue siendo 764, tomado de la salida de la suite, no del recuento manual.
- **Siguiente verificación:** recorrido E2E M03 sobre commit limpio. No se anticipa su resultado ni se declara completo el módulo: falta el tramo de compra pública y los pendientes descritos en SPEC.

### 2026-11-28 · 00:05 -05:00 · M03 físico repetido sin omisiones

- **Artefacto:** base `d94e7f9713ba7cc3763821cae78fd8e49473ca2c` más el cambio local de operaciones M03. **Observado:** Sales **764/764**, cero omitidas, salida 0, 3 minutos 50 segundos; migración aplicada sobre base propia y limpieza completada (`ventas-fisicas-02.log/.rc/.resultado`). Incluye 18 casos nuevos: bloqueo concurrente, doble cobro simultáneo, pago tardío, abonos, permiso revocado, cancelación, autoría inmutable, rechazo de borrado con pagos y negativa de baja ante objetos/dependencias ajenas.
- La prueba del Down ejecuta físicamente su guarda SQL con pagos presentes; no acredita todavía una reversión completa sin datos. Se distingue de la baja completa que se ejecutará en el ciclo E2E.
- Tipos frontend y E2E con salida 0 (`ventas-tipos-01.rc`, `ventas-e2e-tipos-01.rc`); fronteras 34/34 (`ventas-fronteras-01.log/.rc`). No hay resultado de navegador de este cambio todavía.
- **Control negativo en curso:** el arnés propio retirará únicamente `FOR UPDATE SKIP LOCKED` de vencimiento, exigirá que el caso de dos conexiones falle por esperar el cobro y restaurará los mismos bytes antes de repetir. Ningún resultado se anticipa; se conserva restauración en `finally` y digest del archivo.

### 2026-11-28 · 00:00 -05:00 · Ventas: operaciones reales y primera prueba física

- **Artefacto:** base `d94e7f9713ba7cc3763821cae78fd8e49473ca2c` más cambios locales de M03, aún sin commit de cierre. `main` no se modifica. El resultado M10 1/1 anterior permanece referido exclusivamente a d94.
- **Ficheros y decisión:** `GestionDePedidos.cs`, `BloqueoDePedido.cs`, `GestionDePedidosEndpoints.cs`, DTO y panel `frontend/src/modules/sales/` integran consulta, cobro, cancelación y avances manuales. Las guardas viven en la operación y se releen tras esperar el bloqueo. CORE declara tres operaciones; la cuenta aporta su fotografía completa, nunca el llamador. No se añadió dependencia.
- **Persistencia:** migración `20261128045120_OperacionesManualesDePedidos` añade identidad de reintento manual, comprobación humana de atención y motivo de cancelación, todos anulables en históricos. Índice único por pedido e intento, FK RESTRICT para conservar pagos y triggers que impiden reescribir hechos y atribución. Down protege evidencia; no es una eliminación silenciosa de campos. `99_drop.sql` deja de usar CASCADE y opera sobre objetos conocidos en una sola transacción.
- **Criterio comercial aplicado:** abonos parciales no preparan el pedido; no hay sobrepago, suma entre monedas ni moneda implícita. El pago tardío se registra y, sin posibilidad de atención, queda visible para el personal. Un pedido gratuito se confirma una vez. No se introduce proveedor ni M11. Registrar una devolución sigue fuera del alcance v1; cancelar conserva los pagos y lo explica.
- **Concurrencia:** vencimiento pasa a leer bajo bloqueo de fila, compartido con cobro y cambios manuales. El proceso periódico y el panel dejan un estado persistente que alimenta la bandeja. Se descarta depender del bus para el aviso obligatorio. M10 registra sus dos lectores reales; su cobertura permanece desconocida hasta acreditarla con evidencia durable, sin inventar fecha global.
- **Observado:** compilación de API sin errores ni advertencias; migración física aplicada. Primera suite Sales: **760 aprobadas, una fallida, cero omitidas, salida 1** (`ventas-fisicas-01.log/.rc`). La roja es la barrera de inventario de escritores: detectó correctamente `GestionDePedidos.cs`. Se incluye explícitamente y se exige que tome moneda del pedido congelado. No se elimina ni se amplía genéricamente la barrera. La base propia se retiró al acabar. Repetición en marcha, sin anticipar resultado.
- **Observado adicional:** tipos frontend y arnés E2E con salida 0; fronteras **34/34**, cero omitidas. Se escribió el ciclo M03 de navegador, aún no ejecutado. Incluye pago tardío sin atención, reintento, permiso revocado, entrega, cancelación, baja y reinstalación.
- **Errores propios:** omití inicialmente el campo persistente `Reason`; compilación lo rechazó con dos errores. Se añadió con su migración. Un script de edición buscó un comentario con texto inexacto, falló y dejó cambios anteriores ya aplicados; el comando siguiente se lanzó por faltar `set -e`. Se revisó el estado, se guardaron las dos salidas generadas en el directorio ignorado y se regeneró el modelo completo con retención. Las escrituras siguientes exigen salida correcta antes de avanzar.
- **Aún pendiente:** control negativo deliberado del bloqueo, repetición física, ciclo del navegador, compra pública/carrito/aviso del cliente, formato año-correlativo, cobertura del escritor, paginación completa, módulos M12/M18 y operaciones de los otros módulos. La puerta completa conserva su último resultado 5/6 más 198/199 E2E; no hay 6/6.

### 2026-11-27 · 23:44 -05:00 · ciclo M10 observado y continuidad de Ventas

- **Artefacto:** `d94e7f9713ba7cc3763821cae78fd8e49473ca2c`, limpio durante el ciclo. **Observado:** M10 **1/1**, cero omitidas, salida 0, preparación y ejecución 11 minutos. Evidencia local `tmp/cierre-web/m10-ciclo-01.log/.rc`. El ciclo verificó licencia previa sin interruptor, permisos desde el panel y HTTP, archivo CSV auditado, fuente ausente diferenciada de cero, baja física, negativa de activación sin esquema y reinstalación idempotente. No es una nueva puerta completa; sigue pendiente 6/6.
- **Leído:** `SalesModule.cs` solo monta rutas de pedidos del cliente. Las políticas de pago/cancelación están en `OrderTransition.cs`, pero no hay operación del personal que las persista. Los dos lectores monetarios siguen fuera del registro normal en `LectoresMonetarios.cs`; se integrarán conservando la cobertura histórica desconocida hasta acreditar el escritor. La ausencia de escritor no se convertirá en cero medido.
- **Decisión:** completar la operación transaccional del personal antes de su interfaz: autorización local dentro de la operación, bloqueo del pedido compartido con vencimiento, pago manual idempotente y fotografía de autoría. Las transiciones no afirmarán existencias garantizadas. Sin proveedor M11 ni nuevas dependencias. El formato visible año-correlativo del mandato vigente sustituirá al prefijo histórico, conservando legibilidad de códigos anteriores.
- **Sin comprobar aún:** las nuevas operaciones, el carrito y su interfaz, M12, M18 y la puerta entera. No se transfiere el resultado de M10 al producto completo.

### 2026-11-27 · 23:24 -05:00 · licencias y permisos físicos verificados

- **Artefacto:** base `6ea2d74fd4471d2ded81d3e104d740ac4ad19863` más el cambio local de autoridades, que se fija en el siguiente commit. `main` intacto. El empuje hasta `6ea2d74` está confirmado.
- **Persistencia:** `20261127234639_LicenciasYPermisosLocales` crea dos tablas locales; la única FK es permiso → cuenta, ambas locales. La baja de migración rehúsa borrar derechos o permisos conservados. La provisión de licencias comparte el bloqueo de activaciones. No hay migraciones desde el panel.
- **Observado en base propia:** CORE **488/488**, Reportes **152/152**, cero omitidas, salida 0 y limpieza completada (`permisos-fisicos-01.log/.rc`). Incluye licencia ausente, licencia sin activación, revocación en caliente, rol degradado con claims antiguos, permiso explícito incapaz de superar el rol, sesión revocada, auditoría atómica, autoría congelada y catálogo de operaciones inválido. La guarda vive en `ModuleAuthorization.cs:14` y activación relee autoridad antes de escribir en `ModuleActivationService.cs:150`.
- **Control negativo observado:** se retiró temporalmente `permission == false`; el caso físico pasó a **1 roja/1** porque no lanzó el rechazo esperado. Archivo restaurado con SHA-256 idéntico y repetición **1/1** verde. Se recompiló API para no dejar copias del binario mutado. Evidencia `permisos-mutacion-01.log/.resultado/.rc`; no queda mutación aplicada.
- **Frontend:** tipos con salida 0, fronteras **34/34**, vocabulario **15/15** y Reportes **67/67**, sin omitidas. E2E tipos salida 0. Se prepara `zz-z-m10-ciclo.spec.ts`: licencia sin interruptor, permiso desde el panel, denegación HTTP, CSV descargado y auditado, fuente ausente distinguida de cero, baja física, rechazo sin esquema y reinstalación. Su ejecución está pendiente; no se acredita por haberlo escrito.
- **Errores propios corregidos:** intenté compilar `Sillar.slnx`, que no existe; se repitió sobre `Sillar.sln` con salida 0. La primera invocación de EF no encontraba la herramienta global en PATH; se usó la ya instalada, sin dependencia nueva. Lancé Reportes sin su identidad efímera: 151 verdes y la prueba física correctamente roja; se repitió en base propia migrada y pasó entera. El inventario negativo de etiquetas no incluía las dos claves nuevas: se completó conservando su valor cero en AuditPage, sin mover etiquetas a la página.
- **Interrupción de cuota:** la revisión automática rechazó el lanzamiento de la repetición frontend; no se ejecutó. Al reanudar se recuperaron los resultados físicos y se ejecutó la repetición pendiente. No se trató el rechazo como aprobación ni se eludió la revisión.
- **Aún sin comprobar:** recorrido HTTP y navegador del nuevo cambio, todas las operaciones de los otros módulos, negativa física del Down con datos y nueva puerta completa. M03, M12 y M18 conservan el trabajo pendiente ya descrito; WEB no se declara terminado.

### 2026-11-27 · 18:43 -05:00 · ciclo M04 restaurado e integración de autoridades

- **Artefacto:** `6ea2d74fd4471d2ded81d3e104d740ac4ad19863`, limpio durante la prueba. **Observado:** repetición de M04 aprobada, 1/1, sin omitidas, salida 0; ciclo 8,8 minutos y preparación completa 14,3 minutos. Evidencia local `tmp/cierre-web/m04-ciclo-09.log` y `.rc`. No es una nueva puerta de seis etapas.
- **Corrección documental propia:** la entrada de la octava puerta se fechó 17:42 al redactarla, pero el commit que la conservó tiene hora 17:39. Se corrige al momento observado del commit; desde aquí se contrasta el reloj de Lima antes de fechar.
- **Integración en curso:** se aplican los borradores de `ModuleLicensing`, `ModuleAuthorization`, `AdminSessionAuthority`, permisos locales, operaciones declaradas y gestión en el panel. M10 protege lecturas y exportación dentro de las operaciones; la activación ya no recibe identidad arbitraria del llamador. Licencia y activación se serializan bajo el mismo bloqueo; provisión sin lista no concede derechos.
- **Alcance explícito:** quedan por generar y probar la migración de CORE, la persistencia y las rutas reales. Los demás módulos aún deben declarar sus operaciones administrativas. No se acredita autorización transversal por haber integrado únicamente M10.
- **Pruebas preparadas:** licencia ausente, licencia sin activación, revocación, rol degradado con claims antiguos, permiso independiente por operación, auditoría fallida con reversión, nombre congelado y catálogo inválido. Ningún resultado se anticipa. Sin nuevas dependencias. ADR-004 y SPEC CORE actualizados con creación, verificación y commit.

### 2026-11-27 · 17:39 -05:00 · octava puerta y baja física de M04

- **Artefacto observado:** `8a3481f402460bb32c887b3d203cb2100ee8fc36`, limpio durante la corrida. **Puerta 8:** etapas 1–5 aprobadas; etapa 6 fallida, 198/199 aprobadas, una fallida, ninguna omitida; salida 1. Evidencia local: `tmp/cierre-web/puerta-08.log` y `.rc`. Los ciclos M05b, M06 y M08 terminaron correctamente en esta corrida; esto no acredita todavía el producto completo.
- **Causa leída y observada:** `crm/99_drop.sql` rechazó la baja porque `portal` seguía instalado como dependiente duro. El ciclo de M04 retiraba Sales y B2B, pero no había incorporado la nueva persistencia de Portal. La barrera funcionó: no se debilitó ni se quitó el historial para forzar verde.
- **Corrección:** `e2e/tests/zz-z-m04-ciclo.spec.ts` comprueba Portal inicialmente apagado, retira su esquema con la baja canónica restringida antes de CRM, y exige restaurar los tres esquemas dependientes. Se conserva la reinstalación por el instalador y la paridad de capacidades final. La corrección está pendiente de su repetición focal.
- **Interrupción:** se agotó la cuota durante la preparación de permisos. La escritura de `interfaz.py` fue rechazada por la revisión automática y no ocurrió; los borradores anteriores permanecen ignorados, sin integrar ni acreditar. Se recuperó el resultado real de la puerta al reanudar. No se dedujo éxito de la interrupción.
- **Decisión en curso:** CORE conservará por separado licencias y permisos locales. La provisión manual de derechos se hará desde la configuración confiable del despliegue, sin concederlos desde el interruptor del panel ni elegir precios o firma comercial. Los permisos se comprobarán dentro de cada operación; no bastará con esconder enlaces. Diseño todavía pendiente de integración y pruebas.

### 2026-11-27 · 12:16 -05:00 · séptima puerta, contrato de formulario

- **Artefacto:** `3b5a6971a55d4cb1928c0190ad2ae35ef9df0b33`, árbol limpio.
  **Puerta 7:** etapa 1 fallida; 2–6 no ejecutadas; salida 1. F4 y sus 34
  pruebas ya pasan. Tipos detecta `InstallationTimeZonePanel.tsx:42`: `Field`
  recibe una función que entrega al control sus atributos de accesibilidad,
  no un elemento hijo directo. Se corrige respetando ese contrato, incluido
  el indicador de obligatoriedad. Evidencia: `tmp/cierre-web/puerta-07.log`.
- **Error de verificación propio:** la entrada anterior dio los tipos frontend
  por correctos a partir de un log vacío, sin confirmar la terminación del
  proceso. Esa afirmación queda corregida: no había evidencia de éxito. Desde
  aquí se exige código de salida del proceso, además de leer el log.
- **Repetición focal observada a las 12:17:** tipos frontend con salida 0;
  `git diff --check` limpio. Se prepara la octava puerta sobre nuevo commit.
- No se tocó la lista de módulos ni se rebajó una barrera. Sigue sin haber
  evidencia nueva sobre las etapas 2–6 ni sobre los ciclos del navegador.

### 2026-11-27 · 12:14 -05:00 · sexta puerta, barrera F4

- **Artefacto:** `58f9870666272cda265bb1cb703dffd4a9b2582d`, limpio al iniciar.
  Empuje autorizado a la rama de trabajo confirmado correctamente.
- **Puerta 6:** etapa 1 fallida; 2–6 no ejecutadas; salida 1. Los tipos y suites
  funcionales frontend pasaron hasta la barrera de fronteras. F4 detectó que
  `platform/auditEntityVocabularies.ts:1` importaba directamente un fichero
  interno de M10. Evidencia local completa: `tmp/cierre-web/puerta-06.log`.
- **Error propio:** omití pasar esa contribución por la entrada pública de M10.
  Corregido en el registro y `modules/reporting/routes.tsx`, que reexporta el
  vocabulario. Se conserva la lista de excepciones de la barrera: no hace falta
  ampliarla. No se inició ninguna modificación de licencias durante la corrida.
- **Verificación de la corrección:** barrera real y sus 34 pruebas verdes;
  vocabulario 15/15, sin omitidas. La próxima corrida irá sobre un nuevo commit
  limpio. Se corrigió la hora de esta entrada contra el reloj UTC convertido a Lima.
- **Sin acreditar:** se mantiene el cierre pendiente y ninguna conclusión
  sobre preview o restauración B2B, porque esta corrida no alcanzó E2E.

### 2026-11-27 · 12:12 -05:00 · artefacto para la sexta puerta

- **Base:** `1c34bd53d016ac0db6b94d9d0bc8b439166609db`; se fija a continuación
  el conjunto de cambios descrito arriba en un commit de la rama de trabajo.
- **Autoría de exportación:** el consumidor también exige nombre no vacío en
  el recibo. `CoreSeamEndpoints.cs:89` y dobles de Reportes actualizados;
  comentarios de los contratos dejan de afirmar que exportación está desconectada.
  Reportes focales: **145/145**, cero omitidas. Al retirar deliberadamente la
  guarda de nombre: **2 rojas/10** (nombre ausente y blanco). Restaurada con
  SHA-256 idéntico: **10/10**. Evidencia `m10-autor-*.log` en el directorio local.
- **Arnés:** tipos E2E correctos y **15/15** pruebas propias, cero omitidas.
  `git diff --check` limpio. `main` permanece en `58bb93a6`.
- **Puerta siguiente:** se ejecutará completa sobre ese commit, sin editar su
  árbol mientras corre. Esta anotación no anticipa resultados ni acredita M10:
  permisos, licencias y recorrido HTTP completo siguen pendientes.

### 2026-11-27 · 12:07 -05:00 · CORE verde y aislamiento E2E

- **Artefacto:** `1c34bd5` más cambios locales. CORE repetido en base propia:
  **483 aprobadas, 0 fallidas, 0 omitidas**; limpieza terminada. La advertencia
  de nulabilidad de `BaseGuionada.cs:188` permanece, sin error de compilación.
- **E2E:** ambos ciclos B2B carecían de restauración tras fallo. Se incorpora
  `restaurarB2BTrasFallo` en `grafoDeModulos.ts`, usada desde `afterEach`, con
  migración previa solo en el ciclo físico. Usa la API soportada y una sesión
  nueva, sin depender del navegador que pudo fallar. Se comprueba el estado
  inicial y el interruptor antes de pulsarlo; diálogo con plazo propio de 10 s.
  Un fallo de restauración no se silencia ni convierte el caso en aprobado.
- **Decisión de arnés:** `playwright.config.ts` sirve el frontend compilado con
  preview; `vite.config.ts` mantiene explícito su proxy y escucha loopback.
  Se ejerce así el artefacto publicable y se evita descargar el grafo de módulos
  de desarrollo en cada navegación. No se afirma que esto explique todos los
  errores de recursos de la quinta corrida: se comprobará al repetirla. No se
  quitan casos, vigilancia de consola ni el requisito de cero omisiones.
- **Documentación:** README del arnés deja de prometer 40–60 s para una suite
  que ya incluye muchos ciclos. Sin dependencias nuevas. Puerta canónica aún
  no repetida; restauración B2B y preview pendientes de ejecución.

### 2026-11-27 · 06:16–12:06 -05:00 · persistencia y autoridad de M10

- **Artefacto:** `1c34bd53d016ac0db6b94d9d0bc8b439166609db` más cambios locales;
  no es un nuevo cierre canónico. `main` no se modifica.
- **Cambios:** CORE incorpora `InstallationTimeZoneService`, fuente `SystemTzdbSource`,
  resolvedor durable, evidencia persistente y migración
  `20261127111438_EvidenciaDeZonaYAutoriaInmutable`. La misma transacción conserva
  configuración, acreditación y auditoría. La autoridad se relee desde la sesión
  y cuenta, sin confiar solo en sus claims. La configuración genérica no puede
  modificar la zona. El instalador conserva America/Lima cuando puede acreditarla.
- **Autoría:** `AuditWriter`, modelo, configuración, consultas y panel conservan
  nombre, id y nodo congelados. Se retira la FK al administrador. El histórico
  incompleto permanece identificado, sin inventar nombres. Restricción NOT VALID
  preserva ese histórico y rechaza nuevas fotografías incompletas; triggers
  impiden reescribir las fotografías. Acciones de sistema: los tres nulos.
- **M10:** `ReportsDbContext`, migración `20261127111557_HistorialDeInstalacionReportes`,
  scripts de instalación/baja, arnés y `ReportsPersistenciaTests`. Solo historial,
  sin copias de pedidos. Se conecta `OrderIndicatorsExportEndpoints` al módulo y
  `OrderCsvDownload` a la descarga del servidor. Se retira la ruta de auditoría
  de filas declaradas por el navegador; se descarta como prueba de una descarga
  porque no acredita ni contenido ni filas. Queda preservada en el commit base.
- **Observado físicamente:** ausencia de migración produce prueba roja; instalar
  la vuelve verde. Un objeto ajeno impide la baja sin perder historial. Baja
  repetida y reinstalación conservan el centinela externo. CORE verifica
  establecimiento de zona, rechazo de un alias por la vía genérica, reversión
  completa si falla auditoría, revocación de sesión/rol, nombre congelado tras
  renombrar y eliminar la cuenta, e inmutabilidad por SQL. Bases propias eliminadas.
  Evidencia local ignorada: `tmp/cierre-web/m10-fisico.log`.
- **Pruebas focales observadas:** lógica CORE 52/52; reportes 143/143; vocabulario
  de auditoría 15/15; interfaz reportes 67/67; tipos frontend y E2E y compilación
  backend correctos. La mutación deliberada de la guarda de zona produjo 6 rojas
  y 6 verdes; restaurada y contrastada por SHA-256, 12/12 verdes. Evidencia en
  `m10-logica-02.log`, `m10-reportes-logica-02.log`, `m10-vocabulario-03.log`,
  `m10-front-reportes-03.log`, `m10-zona-mutacion.log` y `m10-zona-restaurada.log`
  bajo el mismo directorio local. No son una puerta canónica nueva.
- **Suite CORE completa:** 482 aprobadas, 1 fallida, 0 omitidas. La única roja
  es el inventario de bloqueos: faltó declarar el nuevo bloqueo bigint de zona.
  Se corrige `BarreraMonetariaTests` para incluirlo y exigir que no choque con
  activación. Su repetición queda pendiente en el momento de esta anotación.
- **Errores propios corregidos:** expectativas de auditoría, vocabulario y ruta
  de exportación seguían el prototipo anterior; se actualizaron al contrato real.
  Un primer intento usó Python ausente en el contenedor; se retomó con el puente
  del anfitrión. El preciclo Portal aún exigía ausencia de esquema y se corrige
  a historial sin tablas de negocio. No se descarta ninguna rama adicional aquí.
- **Obstáculo:** la revisión automática agotó su cuota antes de guardar esta
  entrada y corregir el inventario. Esa acción no ocurrió; JP reanudó y se leyó
  nuevamente el árbol antes de aplicarla. La pausa no se registra como progreso.
- **Dependencias nuevas:** ninguna. **Puerta:** conserva quinta corrida 1–5
  aprobadas y 6 fallida/interrumpida. **Sin comprobar:** permisos/licencia,
  exportación HTTP real y ciclo E2E de M10, cobertura monetaria M03 y cierre
  restante. Las pruebas focales no acreditan esos puntos.

### 2026-11-27 · 06:09–06:15 -05:00 · quinta puerta y continuación de M10

- **Artefacto observado:** `1c34bd53d016ac0db6b94d9d0bc8b439166609db`, árbol
  limpio al recuperar la corrida. El empuje a `trabajo/cierre-web-20261126`
  terminó correctamente; `main` permanece intacto.
- **Puerta 5:** etapas 1–5 aprobadas; etapa 6 ejecutada y fallida. El arnés
  anunció 199 casos; no produjo resumen final completo, por lo que no se
  inventa un total aprobado ni omitido. El proceso recibió SIGTERM y la
  limpieza no pudo contactar con Docker (EOF). No hay archivo de retorno
  final de la envoltura. Evidencia local: `tmp/cierre-web/puerta-05.log` y
  trazas de `e2e/test-results`.
- **Observado en trazas:** `m08-portal-preciclo-api.spec.ts:144` aún esperaba
  ausencia de esquema Portal. Es un error mío: actualicé el ciclo integral
  pero omití esta expectativa del preciclo. Se cambia a exigir historial y
  cero tablas de negocio, conservando la frontera del SPEC.
- **Otros fallos:** H29 registra `ERR_NETWORK_CHANGED`; M07 ciclo registra
  `ERR_INSUFFICIENT_RESOURCES`; su ciclo de instalación se queda esperando
  el diálogo de desactivación. M01 y M04 encuentran M07 ya apagado, una
  contaminación de escenario. M05b termina su ciclo verde; eso no acredita
  la suite completa. La atribución global a saturación es una hipótesis del
  veredicto, no una explicación demostrada para cada caso. Pendiente corregir
  restauración y repetir sin dejar esperas interminables.
- **Interrupción:** la revisión automática agotó cuota el 26/11 antes de crear
  dos componentes y una suite de zona; esa escritura no ocurrió. JP reanudó
  el 27/11. Los borradores anteriores permanecían en el directorio ignorado;
  ahora se aplican para completar M10, aún sin migración ni pruebas propias.
- **Decisiones M10/CORE:** fuente horaria del runtime Linux `tzdata.zi`, con
  versión y SHA-256 para detectar alteraciones; autoridad de acreditación
  del superadministrador, comprobada en la operación. El instalador acredita
  America/Lima con la identidad real de su primera cuenta si dispone de
  fuente canónica. Ausencia de fuente o discrepancia conserva estado sin
  verificar. No se añade paquete ni se relaja TLS.
- **Persistencia en preparación:** Reports tendrá únicamente historial de
  instalación; los datos de negocio siguen en los dueños. CORE conservará
  evidencia de zona y fotografía de auditoría sin FK a administradores.
  No se rellenarán fotografías históricas con nombres actuales. Exportación
  se conecta al generador servidor; se retira la ruta que aceptaba un número
  de filas declarado por el navegador.
- **Ficheros:** cambios en `backend/Sillar.Core{,.Contracts}`, Reports, arnés de
  migraciones y preciclo Portal; se detallará la acreditación al terminar.
  **Sin comprobar todavía:** nuevas migraciones, persistencia M10, autoridad
  positiva, exportación real, permisos por operación y siguientes módulos.


### 2026-11-26 · 01:09–05:54 -05:00 · recepción, entorno y rescate

- **Artefacto observado:** checkout limpio sobre `main`, HEAD
  `58bb93a6f3021490a14c9144afd31fc7c02458a0`, TREE
  `319b88aad723179c1f10a8351f755994170a6fe5`. `git status`, `git rev-parse`
  y `git ls-remote --heads origin 'rescate/20261125/*'` confirman el punto de
  partida y las 164 referencias públicas. Las referencias ya están disponibles
  localmente bajo `refs/remotes/origin/rescate/20261125/`.
- **Decisión:** reutilizar este clon correcto y crear
  `trabajo/cierre-web-20261126`, sin mover `main`. Descartado un clon adicional:
  duplicaría el mismo rescate y su entorno. No se ha descartado todavía ninguna
  referencia de rescate; la disposición se registrará al seleccionar las piezas.
- **Ficheros tocados:** `docs/BITACORA.md` (esta continuación). Ningún cambio de
  producto todavía. No se agregaron dependencias.
- **Obstáculo de entorno observado:** el aislamiento del ejecutor falla antes
  de arrancar comandos (`bwrap`, creación de directorio del daemon). Las
  consultas se ejecutaron con revisión de permisos fuera de ese aislamiento.
  Una revisión posterior no pudo completarse por cuota de uso; la acción no se
  ejecutó. JP indicó que la cuota se restableció y ordenó continuar.
- **Diagnóstico y corrección de criterio:** inicialmente `node`, `dotnet` y
  `docker` no se resolvían en el contenedor del ejecutor. No significaba que
  faltaran en la máquina. La ruta correcta es el puente instalado
  `distrobox-host-exec`: observados Node 26.13.1, .NET SDK 10.0.114, pnpm 11.24.0
  y Docker cliente/servidor 29.10.0. El intento con `flatpak-spawn` falló porque
  no existe; ejecutar directamente el Node del anfitrión falló por bibliotecas
  compartidas, y Docker directo por permisos del socket. No se alteraron
  permisos ni se instalaron herramientas para resolverlo.
- **Precondición TLS:** no hay variables de proxy en el entorno del anfitrión.
  Esto no demuestra aún confianza TLS dentro de Docker. Pendiente ejecutar la
  compilación de la API con restauración NuGet real. No se relajará TLS.
- **Lectura de código:** la candidata `2b3a702cec84` desciende exactamente del
  punto de partida (comprobado con `git merge-base`). Incluye la cadena R10 y
  referencias a M10, M11 y M12 en `backend/Sillar.Api/Sillar.Api.csproj:26-36`.
  M11 deberá retirarse antes de considerar integrado ese árbol. El rescate
  `f50a96a66645` contiene una preparación de base propia para los cuatro
  escenarios monetarios; `ce6908102bd5` corrige cómo localiza la raíz. Pendientes
  de revisión y ejecución, no acreditados por existir.
- **Contradicción documental:** el encabezado histórico de esta bitácora y el
  roadmap declaran cierres 6/6 sobre árboles anteriores. La afirmación recibida
  de que la puerta nunca pasó no puede aplicarse a toda la historia sin
  contrastarla con esas evidencias. Para este cierre se exige una corrida nueva
  sobre el HEAD único; no se altera ni se borra el registro histórico.
- **Puerta en esta entrada:** etapas 1–6 NO EJECUTADAS. Sin pruebas omitidas
  contadas porque no hubo corrida. Sin porcentaje de avance inferido.

---

### 2026-11-26 · 05:54–06:15 -05:00 · candidata única y entorno ejecutable

- **Commit previo:** `875a58f1a653cc8a8fc14733fa97b2d89af6d53f`. Integración en
  preparación de `2b3a702cec84`, descendiente de la base e integrante de la cadena
  R10. Se conserva su ascendencia. `main` permanece en el commit original.
- **Selección:** candidata R10 más los dos archivos de pruebas de Ventas de
  `ce6908102bd5` (incluye `f50a96a66645` y acreditación independiente del servidor).
  Ficheros: `SalesDbFixture.cs` y `UnaConexionBajoElBloqueoPersistenciaTests.cs`,
  en `backend/Sillar.Modules.Sales.Tests/`. El fixture exige nombre efímero,
  loopback, puerto explícito y etiquetas/identidad Docker coincidentes; crea
  su base, instala por HTTP, acredita PEN por CORE y retira la base tras fallo.
  Leído en `SalesDbFixture.cs:100-197`; ejecución pendiente.
- **Descartado del árbol, conservado en el rescate `2b3a702cec84`:**
  `Sillar.Modules.Payments`, sus pruebas, `Sillar.Host.CommerceBridge` y sus
  pruebas. Motivo: JP aplazó M11 y prohibió incluirlo. El puente experimental
  mezcla M03/M10/M11 y no forma parte del host productivo. Sus pruebas de M10
  no se contarán como ejecutadas ni como omitidas: esa cobertura queda pendiente
  de acreditar contra el host real. No se eligió proveedor.
- **Costuras modificadas:** `backend/Sillar.sln`, el proyecto API, el proyecto
  Reports y las pruebas de cuarentena de API. Ahora se exige ausencia del binario
  Payments. Se mantiene la guarda que rechaza huellas de una instalación
  experimental de M11, sin borrar sus datos. `scripts/verificar.mjs` deja de
  exigir el proyecto retirado y conserva cero omisiones esperadas y seis etapas.
- **Seguridad:** la contraseña fija del fixture recuperado se sustituyó por una
  generada en memoria. No se agregaron secretos ni configuración de máquina al
  producto. `docker-compose.yml:34,86,111` publica PostgreSQL, API y pgAdmin
  únicamente en loopback. Se creó el contenedor propio con esta configuración;
  Docker confirmó la publicación en loopback. Los demás stacks no se tocaron.
- **Entorno:** ya existía `.env`, creado antes de este trabajo. `estrenar.mjs`
  se negó correctamente a sobrescribirlo. Se comprobó su coherencia sin imprimir
  secretos y se reutilizó. Su puerto propio evita una colisión que habría
  producido el desplazamiento derivado con otro árbol todavía activo.
- **Dependencias:** restauradas desde los lockfiles, sin versiones cambiadas ni
  paquetes nuevos. **Observado:** `dotnet build backend/Sillar.sln` terminó
  `rc=0`, 0 errores y 191 advertencias. `docker build` con NuGet real terminó
  `rc=0` y publicó la API en la imagen local de preflight. La confianza TLS dentro
  del build funciona en este entorno; no se deshabilitaron certificados ni se
  cambiaron feeds. Esta máquina puede ejecutar la corrida que acredita.
- **Corrección del contexto recibido:** M12 contiene dos migraciones
  (`AssistantInitial20261020.cs:10` y `AssistantQuotaLedger20261020.cs:17`);
  su existencia no acredita ejecución ni integración. M08 SPEC §4 ratifica cero
  tablas de negocio propias: se conserva esa frontera y se completará el
  esquema/historial de instalación para comprobar su ciclo persistente. M10
  obtendrá su SPEC desde la candidata, como excepción autorizada por JP.
- **Errores propios:** `git rm` se negó inicialmente por tratarse de archivos
  recién preparados por el merge; se verificó su procedencia y se retiraron con
  `git rm -f`. Las búsquedas de SPEC de M10/M12 por rutas supuestas no encontraron
  archivos: no se interpretan como ausencia de documentación en todo el rescate.
- **Interrupción externa:** la revisión automática agotó su cuota antes de
  guardar esta entrada y confirmar la integración. No ejecutó esas dos acciones.
  JP pidió continuar tras restablecerla; se recogieron los resultados anteriores.
- **Puerta:** etapas 1–6 aún NO EJECUTADAS. Las dos compilaciones focales no
  sustituyen una corrida canónica ni certifican módulos.

---

### 2026-11-26 · 06:15–06:38 -05:00 · primera puerta y recuperación de ciclos

- **Artefacto:** `650bbd83a5b83b4637cee371896c9e723ee27c55`, árbol limpio al
  lanzar `node scripts/verificar.mjs`. **Observado:** etapas 1, 2, 3 y 4 verdes;
  etapa 5 roja, API 26 aprobadas y 1 fallida, sin omitidas; los demás proyectos
  no llegaron a ejecutarse. Etapa 6 no ejecutada. Salida 1. La puerta completó
  su bloque de limpieza sin informar un error; una consulta posterior a
  `pg_database` confirmó que la base propia ya no existía. Log local `/tmp/sillar-web-puerta-01.log`.
- **Fallo y corrección:** `ModulosEnElDespliegueTests.cs:48` enumeraba carpetas
  aunque solo contuvieran residuos ignorados `bin/obj`. Al retirar M11, esa
  carpeta seguía presente y se exigía su DLL. Ahora el inventario exige el
  `.csproj` correspondiente. Se conserva la barrera para módulos reales y se
  añade control de un proyecto real frente a residuos. El rojo observado
  acredita que la barrera de despliegue sí impide un supuesto módulo ausente;
  la corrección pasó las dos pruebas focales, cero fallidas y cero omitidas.
- **Recuperado:** `3068a5583f01`, interfaz ratificada de M05b (15 archivos en
  `frontend/src/modules/service-orders`, rutas, navegación y dos registros
  históricos). No se modifica su diseño de producto. `5dce2398f04d`, solo
  `e2e/tests/zz-z-m05b-ciclo.spec.ts`; su versión de drop queda sustituida por
  la confirmada `d9c4a91` incluida en `df2c94798a15`.
- **Recuperado de `df2c94798a15`:** fixture, pruebas y proyecto de Services,
  más `database/modules/services/99_drop.sql`. Incluye `8125b68`, `1d18fce`,
  `50eb499` y `d9c4a91`: base destructiva propia, retirada aun con cancelación,
  nombre con timestamp reconocido por el barrido, rechazo de baja ante
  dependientes sin borrar sus datos. Ejecución física pendiente.
- **Recuperado del arnés:** `5c1434c` (esperar la SPA después del reinicio),
  `b910182` y `99b715f` (navegadores aislados por archivo de ciclo), `3220989`
  y `21e3358` (Portal distingue ruta montada, ausente e indeterminada).
  Se adapta M05b al mismo aislamiento. `fa3182d` aporta el ejemplo OpenAPI de
  moneda; `527185e`, publicaciones E2E explícitas en loopback.
- **Puerta reforzada:** etapa 1 ejecutará también las pruebas existentes de
  B2B, Seguimiento y Reportes, antes excluidas de su lista. No se añadieron
  dependencias ni se redujeron aserciones para lograr un verde.
- **Errores propios:** primero recuperé `99b715f` sin su fixture precursor;
  la inspección detectó la importación inexistente y se incorporó `b910182`
  antes de compilar. El inventario inicial del rescate asumió que todas las
  puntas tenían `frontend/src/modules`; falló al llegar a cuatro referencias
  de diseño. Se repitió distinguiendo esas cuatro, sin interpretar el fallo
  como ausencia global. Corregidas también tres referencias de línea erróneas
  a los puertos Docker en la entrada anterior.
- **Lectura e inventario:** 164 referencias, 133 puntas únicas; 69 puntas son
  ascendientes de este HEAD y 64 requieren disposición individual. Ninguna de
  las 129 puntas con frontend contiene carpetas `sales`, `assistant` o de campaña
  escolar en `frontend/src/modules`. Esto acredita solo esa búsqueda concreta;
  no equivale a probar que no haya prototipos o material en otras rutas.
- **Validación focal observada:** tipos E2E y 12 pruebas unitarias del arnés
  verdes, cero omisiones.
- **Sin comprobar todavía:** cierre de M05b/M06, prueba monetaria propia M03,
  resto de suites, persistencia e integración M08/M10/M12 y M18. No hay 6/6.

---

### 2026-11-26 · 06:38–06:48 -05:00 · segunda puerta, artefacto correcto e idempotencia

- **Artefacto:** `483bcac54e1baaddd3b2500ac9726b518e175d93`, limpio durante
  toda la segunda corrida canónica. **Observado:** 1, 2, 3 y 4 verdes; 5 roja
  en API, 19 aprobadas y 9 fallidas de 28, cero omitidas; 6 no ejecutada.
  Salida 1, log local `/tmp/sillar-web-puerta-02.log`. Los demás proyectos
  backend no llegaron a ejecutarse. El nuevo conjunto de pruebas frontend sí
  quedó incluido en la etapa 1. No se transfiere ese resultado a cambios posteriores.
- **Obstáculo leído:** el fixture de cuarentena copiaba DLL del host a su propia
  carpeta solo cuando no existían. Tras recompilar, comparaba hashes nuevos del
  host con residuos antiguos de la primera corrida y fallaba antes de descubrir.
  **Decisión:** descubrir directamente en la carpeta compilada del host.
  `ModuleDiscovery.cs` conserva su entrada de producción sobre
  `AppContext.BaseDirectory` y delega a una operación con directorio explícito;
  `PaymentsQuarantineTests.cs` usa esa operación sobre el despliegue real.
  Descartado borrar residuos a mano o sobrescribirlos en cada prueba: mantendría
  dos artefactos y permitiría volver a acreditar el equivocado.
  **Observado después de corregir:** 23 pruebas focales de cuarentena e inventario
  aprobadas, cero fallidas y cero omitidas.
- **M03:** se añade `ExternalSettlementId` a `Domain/OrderPayment.cs`, su
  configuración, snapshot y migración `20261126114656_IdempotenciaDeLiquidacionExterna`.
  Columna nullable, sin relleno de históricos; índice único parcial para valores
  presentes, colación ordinal C y rechazo de blancos. Límite técnico de 256
  caracteres para una clave durable e indexable, sin escoger proveedor ni
  montar M11. Un futuro adaptador deberá aportar identidad global, distinta del
  evento y de la referencia declarada por el cliente. El pago manual usa null.
- **Prueba preparada:** `IdempotenciaExternaPersistenciaTests.cs` comprueba
  varios pagos manuales sin identidad, duplicación entre pedidos por SQL directo
  y rechazo de blancos. **Todavía sin acreditación física** en esta entrada.
  Generación EF observada con salida 0; no se migró ninguna base de desarrollo.
- **Cero omisiones E2E:** nuevo `e2e/reporters/cero-omisiones.ts`, conectado en
  Playwright. Un resultado omitido, no ejecutado o inventario vacío produce fallo.
  `e2e/unit/ceroOmisiones.test.mjs` ejecuta Playwright real en carpetas temporales:
  prueba ejecutada verde, omitida roja, fallo normal conservado. 15 pruebas del
  arnés verdes, cero omisiones. Falsificación deliberada: sustituir el rechazo
  por el resultado verde del runner vuelve roja la prueba; observado código 1.
  Guarda restaurada en finally. Log local de mutación conservado en /tmp.
  La etapa 2 ahora ejecuta estas pruebas antes de los tipos.
- **Hallazgos leídos, pendientes:** M03 no monta operaciones del personal
  (`SalesModule.cs:141`), aunque `ICurrentAdmin.cs:31–42` ya da nombre y nodo.
  Su comentario de bloqueo quedó obsoleto. Los formatos de fecha de M05b y M06
  dependen todavía de la zona del navegador. Reportes tiene exportación de
  servidor escrita pero no montada y productores CORE no registrados. Se
  preparó un borrador de SPEC M10 fuera del árbol mientras corría la puerta;
  no se presenta como código integrado ni cierre acreditado.
- **Errores propios y límites:** la primera reparación de despliegue corrigió
  el inventario, pero no detecté antes este segundo problema de copias antiguas;
  la segunda puerta lo hizo visible. No se sustituyeron esas pruebas por mocks.
  Sin dependencias nuevas. Main intacto. Cierres de módulos y 6/6 pendientes.

---

### 2026-11-26 · 13:06 -05:00 · recuperación tras interrupción de entorno

- **Base:** `483bcac54e1baaddd3b2500ac9726b518e175d93`, con los cambios de la
  entrada anterior todavía sin confirmar. La revisión automática de permisos
  agotó su cuota antes de la última consulta; JP restableció la disponibilidad
  y pidió continuar. No fue una decisión de parar ni un resultado de pruebas.
- **Observado al retomar:** las sesiones de compilación de Sales.Tests y tipos
  E2E ya no existen y sus salidas temporales no se conservan en `/tmp`. No se
  les atribuye un verde. PostgreSQL propio está sano y publicado en loopback.
  Los cambios de código y esta bitácora sí siguen en la rama de trabajo.
- **Decisión:** guardar las siguientes salidas locales en `tmp/cierre-web/`,
  ignorado por Git dentro del checkout, para conservarlas entre reinicios del
  entorno. Los resultados efectivamente observados antes de la interrupción
  permanecen en las entradas anteriores; sus logs efímeros ya no están disponibles.
  La siguiente puerta repetirá las comprobaciones cuyo resultado no se recogió.
- **Límite:** el borrador de SPEC M10 preparado solo en `/tmp` no quedó integrado;
  no se cuenta como entregable. Se reconstruirá desde las lecturas registradas,
  distinguiéndolo de una evidencia de ejecución. Sin cambios en main.

---

### 2026-11-26 · 13:07–13:15 -05:00 · red propia y barrera de referencias

- **Tercera puerta, árbol limpio:** `0982560d53f6dee03bd3fd22a9fdfce5c00f0efa`.
  Etapas 1, 2 y 3 verdes; etapa 4 roja al abrir conexión desde CORE, antes de
  aplicar sus migraciones. Etapas 5 y 6 no ejecutadas. Código 1; evidencia local
  persistente `tmp/cierre-web/puerta-03.log`. No se atribuye a esta corrida
  ninguna prueba física de idempotencia.
- **Observado:** PostgreSQL aceptaba consultas dentro del contenedor, pero el
  puerto publicado cortaba o agotaba la conexión. Recrear solamente el contenedor
  conservando el volumen no resolvió el fallo. `ip route get` mostró que la
  subred Docker coincidía con la Wi-Fi actual: la ruta más específica enviaba el
  tráfico hacia la red física. No era un error del SQL ni del certificado NuGet.
- **Resolución:** retirada y recreación de la red exclusiva `sillarweb_default`
  y su único contenedor, sin borrar el volumen ni tocar otros proyectos. Docker
  eligió una subred sin colisión. La petición de protocolo SSLRequest obtuvo
  la respuesta esperada de PostgreSQL por loopback; el contenedor está sano y
  sigue publicado exclusivamente en 127.0.0.1. Las direcciones de esa máquina
  no se agregaron a ningún fichero de producto. Autenticación/migraciones se
  volverán a acreditar en la siguiente puerta.
- **Barrera nueva:** `backend/Sillar.Api.Tests/FronterasDeProyectosTests.cs`
  inspecciona los ProjectReference XML, incluidos los condicionados, de todos
  los proyectos de producto. Rechaza implementaciones ajenas, contratos no
  declarados como dependencia, referencias fuera del backend, contratos hacia
  EF y dependencias invertidas de Shared/CORE. La composición del host y las
  pruebas se distinguen explícitamente; no hay lista silenciosa de módulos omitidos.
  Usa los módulos del despliegue real para contrastar sus declaraciones.
- **Verificación:** 33 pruebas focales de fronteras, cuarentena e inventario
  verdes, cero omitidas. Se añadió temporalmente al proyecto Sales una referencia
  real a la implementación Crm; el inventario devolvió rojo. El primer ensayo
  usó verbosidad quiet y no conservó el motivo, por lo que no lo di por acreditado.
  Se repitió con salida detallada para exigir el mensaje que nombra la referencia
  prohibida. El proyecto se restaura siempre en finally. No se altera main.
- **Documentación:** `ARQUITECTURA_MODULAR.md` corrige M10 como lector por
  contratos, M09 exclusivo de ERP, M11 aplazado, dependencia CORE de M12 y
  referencias obsoletas a envíos/reservas. Distingue el requisito de licencia
  del estado todavía incompleto. Conserva fecha real de creación tomada de Git.
- **Pendiente:** guardas de licencia/permisos, módulos sin cierre y la puerta
  íntegra. La barrera de referencias no pretende inspeccionar SQL dinámico ni
  demostrar por sí sola toda la arquitectura. Sin dependencias nuevas.

---

### 2026-11-26 · 13:16–13:31 -05:00 · M03 físico y ciclo persistente de Portal

- **Cuarta puerta:** HEAD limpio `5799bd7dd5b9b56099b182d5b82aeb980be6724c`.
  Etapas 1–4 verdes; 5 roja, 2.208 aprobadas y 1 fallida entre los 12 proyectos
  ejecutados, cero omitidas. Los cinco proyectos posteriores no se ejecutaron;
  etapa 6 tampoco. Código 1; log y rc en tmp/cierre-web/puerta-04.*.
- **M03 observado:** 745/746. Los cuatro escenarios del fixture monetario con base
  propia pasaron; desaparece su bloqueo original. Los cinco casos nuevos de
  idempotencia también pasaron sobre PostgreSQL: duplicado por SQL directo
  rechazado, blancos rechazados y varios pagos manuales nulos admitidos.
- **Error propio y corrección:** añadí la migración de idempotencia pero olvidé
  actualizar la enumeración exacta de MonedaYAgregadosMonetariosTests.cs:161.
  La puerta lo detectó. Se incorpora su nombre a la lista; no se elimina la
  prueba ni se transforma en un Contains que dejase pasar migraciones extra.
- **Respaldo observado:** rama trabajo/cierre-web-20261126 enviada a origin en
  5799bd7. El primer intento usó Git dentro del contenedor, cuyo helper gh no
  existía; el envío mediante el puente del anfitrión sí terminó con código 0.
  Main sigue en 58bb93a6f3021490a14c9144afd31fc7c02458a0.
- **M05b/M06:** se extrae la conversión IANA de M10 a shared/zonedDate.ts y ambos
  módulos usan America/Lima para editar y mostrar fechas. Los campos dicen la
  zona. M10 conserva su propia guarda de admisión de zona acreditada. El plazo
  inválido de Tracking se rechaza antes de llamar HTTP, con error de campo.
  Ficheros: format.ts, board.ts, period.ts y páginas de órdenes/seguimiento;
  fechasDelNegocio.test.mjs se incorpora a la puerta. Cinco pruebas preparadas
  verdes, incluidas zonas de máquina distintas y horas inexistentes/ambiguas.
  La validación del árbol integrado está en curso, no acreditada aún.
- **Error propio:** al extraer la función sustituí también parte del identificador
  isReportZone y las pruebas dieron cuatro rojas por ReferenceError. Se corrigió
  antes de incorporar el borrador. No se presenta ese rojo accidental como la
  prueba deliberada de una barrera. La lectura anterior que suponía que Create
  no validaba su fecha era incompleta: ServiceOrderCreatePage.tsx:104 ya lo hace.
- **M08, decisión:** historial local de instalación en portal.__migrations, sin
  cuentas, pedidos ni preferencias duplicadas. Contexto/factory, contrato de
  migraciones, seed vacío y drop transaccional RESTRICT. No hay filas de negocio
  ni FK nuevas; el historial técnico no replica. SPEC actualizado antes del DDL.
  Pruebas preparadas de etapa 4 real, ciclo físico, negativa sin schema y
  conservación de proveedores. Su ejecución sigue pendiente. Se descarta crear
  tablas vacías de negocio solo para afirmar que existe persistencia.
- **M10:** SPEC redactado desde el candidato como excepción autorizada por JP;
  fija indicadores, incertidumbre, tiempos, permisos y exportación del servidor
  con auditoría durable. Sustituye el borrador perdido de /tmp. No acredita aún
  las costuras CORE ni su persistencia. No elige proveedor ni cambia precios.
- **Dependencias:** ninguna biblioteca nueva. Portal referencia Shared.Data,
  infraestructura ya distribuida en la misma solución; no aumenta versiones
  ni añade paquetes externos. Pendientes M05b/M06 completos, M08/M10/M12/M18,
  licencia/permisos CORE y superficies de M03. No hay entrega ni cierre parcial.

---

### 2026-11-26 · 18:11–18:18 -05:00 · validación focal y Portal persistente

- **Base de los cambios:** 5799bd7. JP volvió a indicar disponibilidad y continuar;
  se recuperaron las salidas conservadas, sin atribuir un resultado al lapso sin ejecución.
- **Observado:** tipos frontend y E2E verdes. Fechas 5, Reportes frontend 67 y
  fronteras frontend 34 aprobadas, sin omisiones. Prueba negativa deliberada:
  reintroducir new Date(local) en M05b vuelve roja la suite; restauración en finally.
  MonedaYAgregadosMonetariosTests: 65/65; PortalReaderTests: 6/6.
- **Portal físico:** migración 20261126182929_HistorialDeInstalacionPortal generada
  y revisada. En base exclusiva creada en el contenedor de este checkout,
  PortalPersistenciaTests falla sin migración y pasa después de instalarla.
  Un objeto desconocido impide el drop y conserva el historial por rollback;
  al retirarlo, baja repetida y reinstalación pasan. Un schema centinela ajeno
  conserva su fila. La base temporal se retira en finally. Log portal-fisico.log
  en tmp/cierre-web. Esto acredita el ciclo SQL, no todavía su ciclo HTTP/E2E.
- **Documentación corregida:** ARQUITECTURA_MODULAR ya no propone cuentas propias
  de Portal ni excluye del cierre los módulos que JP incluyó. Su reparto inicial
  se etiqueta histórico, no inventario actual. SPEC M08 clasifica el historial;
  SPEC M10 queda incorporado como contrato, con costuras pendientes explícitas.
- **Errores/límites:** una consulta de procesos demasiado amplia incluyó argumentos
  del escritorio; no era necesaria para diagnosticar el build. En adelante se
  limitará por nombre de ejecutable. No se incorporó esa salida al producto.
  No hay paquetes nuevos, no hay cambio de precios, main no se toca. La siguiente
  puerta debe acreditar este conjunto y ejecutar por primera vez sus ciclos E2E.

---

## Registro histórico conservado

Registro vivo para continuar el trabajo. Los documentos de `docs/` dicen **qué** construir; esto dice **con qué criterio** y **qué toca ahora**.

Si retomas el proyecto sin haber estado en la conversación: lee las secciones 1 a 4 antes de decidir nada.

**Última actualización:** 20 de septiembre de 2026 · **Fase 1 cerrada · verificación humana 5/5 y puerta canónica 6/6**

---

## 1. Estado

**Esta tabla estaba fosilizada el 18 de agosto y decía «M02 en adelante: sin empezar».** Se
corrige aquí el estado, no el histórico: lo que ocurrió en cada fecha sigue contado en la §7, que
es donde se lee en orden.

| | |
|---|---|
| Fundación F-01 a F-08 | Completa |
| CORE — backend | Completo. `media_assets` replicable |
| CORE — pantallas | Completo. **Verificación humana 5/5 aprobada el 20 de septiembre de 2026**; evidencia en `VERIFICACION-VISUAL-CORE.md` |
| **M01 Catálogo** | Construido, interfaz incluida. El selector N:M de categorías con principal queda **aprobado tal cual** y no bloquea nada |
| **M02 cms** | Construido: banners, destacados, promociones y redes |
| **M04 crm** | Construido: clientes, mensajes de contacto y sesión de cliente |
| Superficie pública | Portada, catálogo, tienda, `/contacto` y pie de plataforma con el contacto de CORE (§18) |
| M03 y siguientes | Sin empezar |
| SILLAR ERP (M13–M16) | **Aparcado** |

Entorno: PostgreSQL 16 en Docker con colación ICU `es-PE`. El árbol base usa `:5080` para el
backend y `:5173` para Vite; **cada worktree deriva los suyos de su propio directorio**
(`scripts/identidad.mjs`), que es lo que permite trabajar en varios frentes a la vez sin que uno
escriba en la base del otro.

**CORE terminado en siete entregas** (1, 2, 2.1, 3, 3b, 4a, 4b): base de datos, API y panel. Doce ADR.

**Cambio de rumbo del 14 de agosto.** Aparece un segundo producto. Lo construido pasa a llamarse **SILLAR WEB**; el nuevo es **SILLAR ERP**, y **SILLAR** queda como la plataforma y la familia.

| | SILLAR WEB | SILLAR ERP |
|---|---|---|
| Dónde vive | Nube, una instancia por cliente | Máquina del negocio |
| Internet | Necesario | **Casi obligatorio.** Sin conexión = modo degradado |
| Clientes | Navegador | Envoltura de escritorio y red local |
| Base de datos | Réplica de lo compartido | **El mando** |

Comparten código y módulos; no comparten instalación. Decisiones en ADR-014 a 017 — **la ADR-013 quedó sustituida** y **la ADR-015 quedó enmendada en su sección de sincronización**.

**Lo que gobierna el ERP:** el host modular corre dentro del negocio con PostgreSQL local; la envoltura de escritorio existe por el hardware —impresión de tickets y cajón de dinero—, no por estética; **las existencias son por sucursal**; y **el mando es uno solo y explícito** — el ERP si existe, la nube si el cliente solo tiene la WEB. Comprar el ERP es un traspaso de mando supervisado, no una activación de módulos.

**SILLAR ERP está aparcado** hasta terminar lo que está en curso en SILLAR WEB. La ADR-017 existe para no perder lo decidido, no para construirlo: deja cinco puntos abiertos, y el primero —si las sucursales siguen siendo nodos autónomos— decide el tamaño de M16.

**Siguiente paso del ERP, cuando se retome: observar el mostrador.** Ver `GUIA-OBSERVACION-MOSTRADOR.md`. Sin esas mediciones no se especifica nada: un flujo de trabajo no se puede entrevistar, hay que verlo. Se puede hacer en paralelo, porque no consume tiempo de desarrollo.

**Del 16 al 18 de agosto el proyecto se planificó en dos chats que se turnaban**, Backend y Frontend. **Se deshizo el 18** — el motivo y lo que costó están en la §7, y merece leerse antes de volver a partir el trabajo en dos cabezas. `PROTOCOLO-DOS-CHATS.md` queda retirado, conservado sin editar; lo que sobrevive está repartido en `CLAUDE.md` y `PROTOCOLO-DISENO.md`. Sigue vigente lo que nunca dependió de haber dos chats: **el diseño es referencia, nunca origen**, y **ningún proveedor escribe en el repositorio**.

**Dónde está el cierre de Fase 1.** La puerta canónica son seis etapas y la primera ya incluye
la higiene del frontend (`scripts/verificar.mjs:2035`), así que una regresión de presentación
corta antes de compilar los tipos. Están integrados H29 —navegación estrecha—, H05 —coherencia
de la contraseña de `.env.example`— y el §18 funcional. El cierre documental de esos hechos
entró en `50f5066e5acfea928ab2ed4a7cb62cdfa89d968b`.

**Fase 1 cerrada el 20 de septiembre de 2026.** JP completó los cinco juicios humanos
de `VERIFICACION-VISUAL-CORE.md`: estados de tarjeta en oscuro, redacción de los mensajes,
foco visible con ratón, repaso completo del panel y Swagger, y tiempo de reinicio al activar
módulos. Resultado: **5/5 PASS**. El mismo árbol integrado
(`6efc00de3a6a1a0587d0df7f3e949c9f0c985635`) había pasado la puerta canónica **6/6** y la
focal en vivo de la ADR-019 **1/1**. No quedan bloqueantes técnicos conocidos de Fase 1.

Dos asuntos permanecen abiertos deliberadamente y **no se reinterpretan como resueltos por
cerrar la fase**: el tratamiento estrictamente visual del pie (`PENDIENTES.md` §18.3), con
disparador cuando diseño se reactive, y H23 (`PENDIENTES.md` §21), **INCIERTO / DIFERIDO**
hasta que vuelva a aparecer una discrepancia entre estado efectivo y registros.

**La pregunta de cada campo sigue siendo la misma**, y no caduca al cerrar la fase: *¿tendría
sentido en un negocio que solo tiene la web?* y *¿esto le cierra la puerta al mostrador?*

---

## 2. El criterio

Reglas de decisión del proyecto. Una duda nueva se resuelve con estas, no improvisando otras.

**No se construye una abstracción hasta que existe un segundo caso real.** Se ha usado para *no* construir: `Result`/`Error` sin endpoint que los use, recuento de referencias entre módulos y archivos, marca blanca del panel.

**Fallar ruidosamente antes que degradarse en silencio.** El host aborta si un módulo activo tiene una dependencia dura inactiva. Un 403 de CSRF no se reintenta. A medias es peor que parado, porque nadie lo mira.

**Lo específico de un cliente nunca entra al producto.** Ni en código, ni en semilla, ni en nombres. Primero configuración, luego opción del módulo, luego módulo aparte.

**La documentación describe lo que debe existir, no lo que existe.** Un documento de entrega no da por hecho que lo anterior está construido: lo comprueba.

**Cuando código y documento discrepan, gana el documento y se avisa.** Y si el código tenía razón, se corrige el documento explicando por qué. Ha pasado varias veces y siempre mejoró el documento.

**Lo barato ahora es carísimo después.** Renombrar el producto antes de escribir código costó una tarde. La colación se fijó al crear el clúster.

**En la interfaz: ningún «Ha ocurrido un error» y ningún botón «Aceptar».** Un conflicto es una frase que dice qué lo impide y qué hacer; un botón nombra la acción que ejecuta.

**Cuando una convención se puede convertir en error de compilación, se convierte.** `confirmLabel` sin valor por defecto hace imposible terminar con un «Aceptar» por descuido. Vale más que cualquier revisión.

**Los mensajes de error del API son texto de interfaz.** Desde que la interfaz muestra la frase del servidor, acortarla a algo técnico degrada el panel sin tocar el frontend. Se redactan para quien administra su negocio.

---

## 3. Decisiones que se rompen sin querer

| Decisión | Por qué |
|---|---|
| Una instancia por cliente | Ninguna tabla lleva `tenant_id`; el aislamiento es físico |
| Un schema por módulo | Desinstalar es soltar un schema |
| FK cruzada solo en dependencia dura | Las blandas van en `database/integrations/`, **nunca** en una migración |
| Migraciones EF como fuente de verdad | Seeds e integraciones siguen siendo SQL a mano |
| Dos colaciones | `es_ci` respeta tildes para identidad; `es_search` las ignora para búsqueda |
| Token CSRF derivado | Estable en la sesión → varias pestañas, y sobrevive al reinicio del host |
| `installation_key` no sale del servidor | Uso criptográfico. Todo uso externo va por un valor derivado |
| Activar un módulo reinicia el host | El enrutamiento se construye al arrancar |
| `is_orphan` = desinstalado, no desactivado | Desactivar es reversible y pasa en cada demostración |
| **Activo en la base + ausente del binario = abortar** | Es un despliegue defectuoso, no una desinstalación. Inactivo + ausente sí es huérfano (ADR-019) |
| El `Dockerfile` no enumera módulos | Copia todo y `.dockerignore` excluye por patrón. Una lista a mano se queda corta sola |
| **El tema tiene tres niveles, no dos** | `:root` con los valores base, `@media (prefers-color-scheme: dark)` protegido con `:not([data-theme="light"])`, y `[data-theme="dark"]` explícito. Sin elección del usuario **no se pone atributo**: un atributo puesto de más le gana siempre al medio |
| SVG rechazado | Se ejecuta en el mismo origen del panel y puede pedir el token CSRF |
| Panel con marca SILLAR | Es lo que se demuestra al vender |
| Baja lógica en todo | Lo borrado deja huecos en banners y pedidos que lo referencian |
| Sin desactivación en cascada | El sistema nombra el obstáculo; la persona ordena |
| Módulos de demostración imposibles en producción | Dos barreras de compilación: `ProjectReference` condicionada a `Debug` y todo el contenido bajo `#if DEBUG`. En `Release` la DLL ni existe. La comprobación de ejecución es la tercera, pero es **configuración** y no basta sola |
| `localStorage` solo para preferencias de interfaz | La prohibición es para la sesión y el CSRF. El tema se guarda en `sillar:theme`, y solo cuando el usuario elige |
| SILLAR es la plataforma; WEB y ERP son los productos | Comparten código y módulos, no instalación |
| M13 depende de M14 de forma **blanda** | Sin Comprobantes, el punto de venta vende igual. Es lo que lo hace vendible fuera de Perú |
| Existencias **por sucursal**, no globales | Dos locales sin conexión no pueden vender la misma última unidad si cada uno descuenta de lo suyo |
| El conteo global es una **vista**, no una bolsa | Informa, no manda. De ahí no se descuenta nunca: se vende siempre de una sucursal concreta |
| Solo se suma lo **conectado** | El error va siempre hacia abajo: quedarse corto se corrige con una llamada; prometer de más se corrige delante del cliente |
| Preguntar no es comprar | La consulta a otro local no aparta nada. Separar y trasladar son actos del comprador, y son documentos |
| **M17 no aporta «sucursal», aporta «más de una»** | Sin él hay una sola ubicación y M09 funciona igual. M09 no sabe qué es una sucursal |
| Se cuenta y se cobra la **variante**, no el producto | 3 verdes y 0 azules no pueden sumar «hay 3». M09 y M13 apuntan a `product_items` |
| **Lo que se replica no referencia a lo que no se replica** | La fila viaja y la referencia se queda. No hay error de FK: solo un catálogo sin fotos (ADR-018) |
| Borrar un medio en uso: `SET NULL` donde cabe, `CASCADE` donde no | `RESTRICT` sacaría a la interfaz una violación de clave foránea, que es el error genérico prohibido |
| La galería avisa **sin contar** | «Si esta imagen está en uso, desaparecerá de donde esté». No ser silencioso no es lo mismo que ser exacto |
| La variante tampoco aporta «variante»: aporta **«más de una»** | Todo producto nace con una, sin nombre e invisible. La palabra no aparece hasta que hay dos |
| Un solo nodo manda en cada momento | Ningún nodo se declara mando a sí mismo porque dejó de oír al otro. Retomar el mando es un acto humano |
| Réplica ≠ respaldo | La réplica copia fielmente también el borrado accidental de doscientos productos. Hacen falta las dos |
| Se replica lo compartido, no el esquema entero | M01, M04 y M09. La web no carga caja ni compras; el ERP no carga banners ni captación |
| `uuid` v7 en tablas que se replican | Siguen naciendo filas en dos sitios: pedidos en la web, ventas en el mostrador. **Antes de M13** |

---

## 4. Hábitos que salieron de errores reales

- **Los avisos del arranque se leen.** Dos líneas ignorables delataron que la base ordenaba `ñandú` después de `zapato`.
- **Verificar el efecto observable, no que el mecanismo actúe.** El límite de tamaño funcionaba y la respuesta devolvía 500 en vez de 413.
- **Patrones de `.gitignore` anclados a la raíz.** `media/` sin anclar se tragó código fuente.
- **`tasklist /FI "PID eq <pid>"` antes de matar nada.** Matar por puerto tumbó Docker Desktop entero. Para liberar un puerto, cambiar el puerto.
- **Serialización de binarios explícita.** `Guid.ToByteArray()` habría dado tokens distintos en Windows y en Arch.
- **Cada entrada de `onlyBuiltDependencies` exige justificación en el commit.** La lista corta es la defensa.
- **Una lista escrita a mano de lo que hay que copiar se queda corta sola.** El `Dockerfile`
  enumeraba proyecto por proyecto y nunca se enteró de M01: `dotnet` avisó con un
  «Skipping project … because it was not found», el build terminó con éxito y el contenedor
  arrancó diciendo «Módulos descubiertos: 1». Un módulo entero desaparecido, sin un solo error.
  Se sustituyó por copiar todo y excluir por nombre en `.dockerignore`: así el próximo módulo
  entra solo y lo que se enumera es la excepción, no la regla.
- **Nunca canalizar SQL ni secretos por PowerShell.** `Get-Content x.sql | docker compose exec` convierte el texto a la página de códigos de la consola y las tildes llegan como `?`; y un hash BCrypt entre comillas dobles pierde todo lo que va detrás de cada `$`, porque PowerShell lo lee como variable. **Las dos veces el comando dijo que fue bien y escribió basura.** La forma segura es `docker compose cp` del archivo y luego `psql -f` dentro del contenedor.
- **El «modo oscuro» del navegador no es `prefers-color-scheme`.** Opera y Chrome tienen un forzado que aplica un filtro encima del tema claro. Verificar con eso da hallazgos falsos: hay que mover el tema del sistema operativo o emularlo desde las herramientas de desarrollo.
- **Una config que se lee correcta no prueba que el artefacto la contenga.** `componentSrcMap`
  hacía a `ModuleCard` descubrible para tipos y documentación, y **el bundle seguía sin
  incluirlo**: el entry sintetizado solo empaqueta lo que está bajo `src/shared/ui/`, así que
  `window.SillarUI.ModuleCard` quedaba `undefined`. La config se leía bien y el componente no
  llegaba; se arregló con `extraEntries`. Es la regla de **verificar el efecto observable y no
  que el mecanismo actúe**, y aquí se cumplió sola: lo destapó contar las entradas de
  `renderHashes` —16 donde debía haber 17—, no releer el `config.json`. Cuando se acuerde una
  comprobación, que sea un recuento o un `rg`, nunca «está bien puesto en la configuración».
- **`opacity` nunca sobre un contenedor con texto. Es regla, no anécdota.** Atenuar un
  contenedor atenúa su texto, y el contraste no sobrevive: `.mod.is-off` al 62 % y
  `tr[data-dimmed]` al 55 % dieron 2.4:1 y 2.14:1. **Van dos veces**, las dos corregidas en su
  instancia y las dos reaparecidas en otro componente — porque estaba anotado como lección y no
  como regla. Lo atenuado se marca con **borde, fondo o insignia con texto**, nunca bajando la
  opacidad de algo que se lee. Si hace falta atenuar de verdad, se atenúa un elemento sin texto
  dentro (un icono, una miniatura). Misma familia que las dos reglas de abajo: un valor que
  sirve para una cosa deja de servir cuando se aplica a otra.
- **Una protección redundante deja de parecer redundante el día que la otra falla.** Al mover
  `SILLAR-DISENO/` fuera del repositorio, la línea del `.gitignore` quedaba de sobra y se dejó
  puesta como red. **Se cobró el mismo día:** el agente de investigación siguió escribiendo en
  la ruta vieja —nadie le avisó del movimiento— y la carpeta reapareció dentro con sus informes.
  No entró a git porque la red seguía ahí. Quitar una protección porque «ya no hace falta» es
  apostar a que nada vuelva a la situación anterior.
- **El umbral del indicador de carga es 1000 ms, no 200.** Las dos cifras existen y hay que
  saber cuál gana: el material de **Diseño dice 200 ms**, la **investigación de usabilidad dice
  que por debajo del segundo no va nada**, y **gana la investigación** (ENTREGA-04A §4). Con 200
  ms casi toda petición acabaría enseñando indicador, que es lo contrario de lo que el umbral
  busca. Está escrito aquí porque el número equivocado sigue vivo en un documento archivado, y
  alguien lo va a reintroducir leyéndolo de buena fe.
- **Un detector mal parametrizado da el mismo verde que uno bueno.** `api-traduccion.spec.ts`
  llamaba a `lookup` con `?code=`, y el parámetro es `codigo`: la petición moría en la guarda de
  vacío **sin ejecutar la consulta**, que era justo lo que venía a probar. Igual pasó con la
  aserción de movimiento reducido, que falló por un regex mío y no por la aplicación. Una prueba
  que no toca lo que cree tocar es peor que no tenerla: ocupa su sitio.
- **`sm` vale para un control repetido en fila densa con ratón, y solo cuando existe otra
  manera de hacer lo mismo.** Las dos mitades cuentan. `Pagination` fijaba `sm` por dentro y
  dejaba la navegación del catálogo en botones de 26,8 px: repetido no era, denso tampoco, y
  **para llegar a la página 2 no hay segunda vía**. Un filtro sí puede ser pequeño —se quita
  desde su etiqueta o limpiando todos—, pero pequeño no es inalcanzable: el mínimo táctil sigue
  valiendo. Esta regla sola habría cazado la paginación antes de escribirla.
- **Una prueba afirma sobre datos que ella creó, y los encuentra por su identidad, no por su
  posición.** La prueba del precio buscaba sus productos «en la primera página» y dejó de
  funcionar en cuanto otra spec llenó el catálogo. Con 74 pruebas y subiendo, de ahí salen los
  arneses intermitentes. La siembra puede compartir estado —el catálogo real tampoco se vacía—
  pero **la disciplina va en el lado de la afirmación**: se busca por nombre, no por posición.
  Y si cada prueba trabaja sobre lo suyo, no hay nada que restaurar después.
- **Las dos vueltas enteras compran justo esto.** Los dos fallos de 04E pasaban al correr su
  spec sola y fallaban en la suite completa. Una ejecución por spec no los habría visto nunca,
  así que el coste de correr las 74 dos veces no es burocracia: es lo único que separa «esta
  prueba pasa» de «esta prueba pasa junto a las demás».
- **Una regla de estado que cambia SOLO el fondo es la que rompe el contraste.** Es la forma
  concreta del fallo anterior, y sale del censo: de las cinco reglas de `:hover` que oscurecen
  el fondo, cuatro **suben el color del texto a la vez** —`.ui-button--ghost`,
  `.ui-drawer__close`, `.ui-table__sortable`, `.ui-button--secondary`— y por eso ninguna falla.
  La única que cambiaba el fondo **sin tocar el texto** era `.ui-table tbody tr:hover`, y fue la
  única que dio 4.2:1. Al escribir un `:hover`, `:focus` o `:active`: si toca el fondo y no el
  texto, hay que comprobar el par a mano — `axe` mira el reposo.
- **Un fallo que solo aparece en hover, foco o activo es invisible para una pasada estática.**
  `axe` mide una foto, no un comportamiento — el contraste de `--text-subtle` sobre
  `--bg-sunken` **solo existe con el ratón encima**. Es la tercera vez que la puerta mide el
  reposo y se le escapa el estado: antes fueron el anillo congelado —contraste perfecto, cero
  información— y las tres transversales que escaneaban antes de que cargara la tabla.
- **Un dato que informa una decisión tiene que llegar antes de la decisión, no en su
  respuesta.** Van dos: `restartsAutomatically`, que el diálogo necesita antes de activar, y
  `productCount`, que existía **solo en la respuesta de la baja** — es decir, cuando ya se
  había elegido. Un recuento que llega después no informa, informa el pasado. La comprobación
  es una pregunta: *¿esto se lee para decidir? Entonces viaja en el listado.*
- **Un rol semántico nombra un significado, no una apariencia.** En cuanto un segundo uso
  quiere el mismo color por otro motivo, se parte. **Van tres:** `--primary`, que era fondo de
  botón y color de enlace (se partió en `--link`); `--danger`, que era texto y fondo (de ahí
  `--on-danger`); y `success`, que dice «va bien» y también «es la que ubica». El síntoma es
  siempre el mismo: el tono que sirve para una combinación no aguanta la otra.
- **Un token validado contra un fondo hay que validarlo contra todos los fondos del sistema.**
  `--text-subtle` cumplía 5.3:1 sobre `--bg-raised`, donde se comprobó, y daba **4.2:1 sobre
  `--bg-sunken`** — que es el fondo de una fila con el ratón encima, y también el de las cajas
  hundidas. No es un color nuevo: es el mismo en un sitio donde nadie lo miró.
- **Antes de dar tono oscuro a un color semántico, mirar si alguien lo usa de fondo.** Un
  semántico sirve de texto y de fondo, y esas dos necesidades **no piden el mismo tono**: el que
  se lee sobre fondo oscuro no aguanta texto blanco encima. Pasó con `--primary` (se partió en
  `--link`) y **volvió a pasar tres días después con `--danger`** (de ahí `--on-danger`). La
  comprobación es `rg "var\(--<token>\)" --glob '*.css'` y ver cuáles son `background`.
- **Una prueba que espera a que «la pantalla sea visible» puede estar mirando el hueco.** Tres
  pruebas transversales pasaban sin escanear nada: `main` es visible con el spinner puesto y la
  tabla vacía. Se descubrió porque una de ellas era intermitente. **Una prueba intermitente es
  la única señal de que otra estable puede estar vacía** — antes de silenciarla, mirar qué mide.
- **Una carpeta que un documento declara «fuera» tiene que estar fuera, no solo ignorada.**
  `PROTOCOLO-DISENO.md` §7 dice que `SILLAR-DISENO/` vive fuera del repositorio, y estaba
  dentro de la raíz, sin rastrear **y sin ignorar** — con los HTML y los `_ds_bundle.js` que
  exporta Claude Design, que es justo lo que el §1 prohíbe que entre. Nada fallaba: un solo
  `git add -A` habría metido el código de diseño en el repositorio del producto.
  **El `.gitignore` no bastaba**, y esa fue la lección real: protege del commit y de `rg`, que
  respeta el ignore, pero **no de `find`, de `grep -r` ni de abrir la ruta directa**. Una
  protección que funciona con una herramienta y no con otra es peor que ninguna, porque no se
  sabe cuál se aplicó. Se movió a `C:\SILLAR-DISENO` el 18 de agosto y el ignore se dejó
  puesto como red (`.gitignore:69`).
- **Un campo nulo puede significar dos cosas.** `admin_user_id` nulo era «cuenta eliminada» y también «intento de acceso con un correo inexistente». Confundirlas habría hecho que la auditoría mintiera sobre gente que solo se equivocó al teclear.
- **Una media query escrita antes de su regla base no aplica nunca.** Misma especificidad, gana
  la última. `layout.css` declaraba `.ly-sidebar { display: none }` dentro de un
  `@media (max-width: 860px)` colocado en la línea 16, y la regla base en la 29: **el CSS decía
  «esconder en móvil» y no escondía nada**. El panel llevaba roto en móvil sin que nadie lo
  supiera, porque nadie mira una hoja de estilos para comprobar que una regla que está escrita
  además se aplica. Se ve leyendo el `display` calculado, no el archivo. Y al arreglarlo salió
  la segunda mitad: el `display: none` que declaraba **tampoco era lo correcto**, porque no hay
  menú en la barra superior y esconder la lateral deja el panel sin ninguna forma de navegar.
- **Una `url` vacía es un hueco, no una ausencia.** Dar de baja un archivo dejaba la fila de
  galería del producto con `url: ""`, que en la ficha se pinta como imagen rota; el `?? ""`
  parecía defensivo y era justo lo contrario. **Lo que no se puede leer no se devuelve**: se
  filtra en la proyección. La fila se queda en la base —CORE no escribe en el schema del
  catálogo— pero deja de viajar.
- **Un estado vacío solo existe antes de que nadie cree nada, y eso es orden, no suerte.** Las
  tres pruebas de «todavía no hay nada» pasaban porque `catalogo`, `categorias` y `productos`
  van antes alfabéticamente que casi todo lo que siembra. En cuanto nacieron
  `medios-compartidos` y `presentaciones`, la de productos empezó a fallar **solo en la suite
  entera** — sola seguía verde. Están juntas en `aa-vacios.spec.ts`: si algo depende de correr
  primero, que se lea en el nombre del fichero.
- **Buscar por identidad también en la siembra.** `q=Torta` con `.find(p => p.name.includes(...))`
  cogía «Torta hereda consultar», de otra spec: la prueba despublicaba un producto y preguntaba
  por otro. El slug es la identidad; el nombre es una coincidencia. Es la misma regla de «no
  depender de la posición», aplicada a la búsqueda por API en vez de a la fila de una tabla.
- **Declarar lo que NO se promete vale tanto como declarar lo que sí.** El mismo día salieron
  tres accidentes de implementación que parecían garantías: el bus despacha los handlers en
  serie, el frontend de M01 manda las peticiones de presentaciones en fila, y el
  `if (isDeactivating)` hacía que emitir un evento dependiera de cuántas presentaciones tuviera
  el producto. **El primero era inofensivo porque está declarado** — el `<remarks>` de
  `InProcessEventBus` dice que no hay orden garantizado, así que quien construya encima sabe que
  se lo está jugando. Los otros dos no lo estaban, y uno era un hueco. El `<remarks>` del bus es
  el modelo a copiar.
- **Una comprobación que modifica lo que mide no comprueba: contamina.** Y su pariente: **una
  prueba que presupone el estado que se investiga no lo descarta** — mirar si una variable está
  definida *ahora* no dice nada de si lo estaba entonces, y peor, tocar el entorno para
  averiguarlo destruye la respuesta.
- **Un arreglo sobre la causa equivocada deja el caso con aspecto de cerrado.** Es peor que no
  arreglar nada, porque quita las ganas de seguir buscando. De ahí que convenga escribir «causa
  sin establecer» cuando lo es, aunque el síntoma ya no esté.
- **Una corrección se verifica con el mismo rigor que el fallo que corrige.** Lo que llega
  etiquetado como arreglo entra sin que nadie lo mire, que es exactamente cuando no debería.
- **Una vía cerrada no es una vía sin explorar.** «No encontramos nada» y «esto no pudo grabarse
  nunca» llevan al mismo sitio y valen distinto: la segunda gradúa la confianza, la primera deja
  la duda abierta para siempre. Cerrar una vía vale tanto como abrirla, y hay que decir cuál de
  las dos cosas se hizo.
- **Una aserción de ausencia necesita un ancla de su misma carga, no del armazón.** Envolver
  `goto` para esperar al armazón cierra la clase «página en blanco», pero **no la de contenido que
  llega por petición**: entre el armazón pintado y la respuesta del servidor sigue habiendo una
  ventana, más estrecha y por eso peor —falla una de cada veinte corridas y se acaba llamando
  prueba inestable. Censadas 73 aserciones de ausencia: **49 tienen ancla positiva a menos de seis
  líneas**; de las 24 restantes, la mayoría son un cajón que la prueba acaba de rellenar —anclado
  por la propia interacción— y **media docena son las de verdad**, sobre contenido asíncrono.
- **Una ruta absoluta en un documento no falla en otra máquina: no encuentra nada.** Y no
  encontrar nada se parece demasiado a que no haya nada. El diagrama de `PROTOCOLO-DISENO.md`
  llevaba `C:\` dentro, cuando lo que fija es **la relación** —dos carpetas hermanas—, no dónde
  viven. Es la misma familia que el `.env` que carga en silencio: **algo que solo funciona aquí y
  no lo dice**.
- **Un clasificador automático da falsos positivos en las dos direcciones, y hay que decirlo en
  las dos.** El mío marcó 24 aserciones sin ancla; al leerlas, la mayoría eran cajones anclados
  por la propia interacción y una —`configuracion:73`— estaba anclada con `toBeEnabled()`, que
  mi expresión no reconocía. Es fácil corregir el clasificador cuando exagera el trabajo; hay que
  corregirlo igual cuando lo esconde.
- **Un documento desactualizado no es neutral: fabrica errores.** El `ROADMAP_MODULAR.md` decía
  que la búsqueda de M01 iba con `pg_trgm` y `unaccent`. Es falso —va por `to_tsvector('spanish')`
  sobre índice GIN, porque el nombre lleva colación no determinista y PostgreSQL no admite esas
  operaciones sobre ella— y la cadena completa es la que importa: **estaba escrito, alguien lo
  leyó, lo repitió en un encargo, y hubo que corregir el mecanismo antes de implementar el
  selector de productos.** El argumento de que «ese documento no lo lee nadie» es falso por
  construcción: si de verdad no lo leyera nadie, no habría llegado a un encargo.
- **El momento que tiene tiempo no tiene navegador; el momento que tiene navegador no tiene
  tiempo.** Salió al buscar dónde vivía una animación de marca, y vale para cualquier cosa que
  quiera acompañar una espera. Medido:

  | Momento | Tiempo | Quién lo ve | Fases nombrables |
  |---|---|---|---|
  | Inicio de sesión | **903 ms** | Todo el mundo, cada día | Por debajo del umbral: no debe verse nada |
  | Reinicio por activación de módulo | 10–90 s | Casi nadie, y solo quien administra | El navegador no puede preguntar: no hay servidor con quien hablar |
  | Instalación | **17,2 s** | **Nadie: todavía no hay navegador** | Reales, pero ocurren antes de que exista interfaz |

  La instalación parecía la buena hasta que se lee cómo ocurre: **las migraciones crean la base que
  la API necesita para arrancar, y la API es quien serviría la pantalla** (`ModuleBootstrapper.cs:138`
  aborta sin base). Huevo y gallina. Moverlas dentro del arranque contradiría la ADR-009.
- **Un arreglo que parece correcto también hay que mirarlo por fuera.** No basta con que la causa
  encontrada fuera real: hay que comprobar que **lo que sale ahora** es lo que se quería. El
  arreglo del 401 tenía la causa bien —«quién soy» pedía autorización— y seguía sin funcionar,
  porque `Results.Ok(null)` y `Results.Json(null)` **no llegan a escribir el `null`**: los dos
  mandan `Content-Length: 0`, el cliente lo recibía como `undefined` y seguía pidiendo el token
  CSRF. Se vio con `curl -i`, no leyendo el código. **La firma dice qué devuelve el método; la
  cabecera dice qué recibe quien lo lee.**
- **No hay ancla para «no hay error»: lo que se puede esperar es el éxito.** Es la salida general
  de toda la familia de aserciones vacías. Una negación no tiene a qué agarrarse —cualquier
  instante antes de que la cosa aparezca la cumple— mientras que **el desenlace bueno sí se puede
  esperar**, y su fallo trae el motivo. Donde se quiera afirmar que algo no salió mal, se afirma
  que salió bien.
- **Lo que instalas para ver tampoco se mira solo: un diagnóstico se verifica.** Es la regla de
  «una corrección se verifica con el mismo rigor que el fallo que corrige», aplicada al
  instrumento. La línea que se puso para explicar por qué un cajón no se cerraba **tenía el mismo
  defecto que investigaba**, así que las dos veces que ocurrió la prueba murió sin decir nada.
- **Tres válvulas por la misma causa dejan de ser excepción y son una zona ciega.**
  `duringExpectedOutage` es la única forma de descontar errores de consola, y llegó a usarse en
  tres sitios por los mismos cuatro 401 — o sea **tres pruebas escritas para tolerar una
  regresión de esa área**. El criterio de terminado no era que el 401 desapareciera: era que las
  tres válvulas se pudieran quitar. Se quitaron.
- **La aserción de diagnóstico también puede ser vacua, y entonces el fallo se queda mudo.** Puse
  `expect(getByRole('alert')).toHaveCount(0)` antes de `expect(ficha).toBeHidden()` justamente
  para saber *por qué* un cajón no se cerraba. Corría antes de que el aviso pudiera renderizarse,
  así que pasaba siempre, y las dos veces que el cajón se quedó abierto la prueba murió en la
  línea siguiente sin decir nada. **Se pregunta por el desenlace y se exige el bueno**, en vez de
  negar el malo: así el mensaje trae el motivo.
- **`toBeHidden()` es vacuo igual que los demás, y peor porque parece que espera.** Medido, no
  supuesto: sobre una página en blanco, `toBeHidden()` **pasa** con un selector que no ha
  existido nunca — se cumple con el elemento ausente del DOM. Los dos creíamos lo contrario esta
  mañana. Va con las demás aserciones de ausencia, sin excepción.
- **Un `tbody` vacío no tiene cero filas.** `Table` pinta el estado vacío como una fila más
  (`patterns.tsx:279`), así que `tbody tr` da **1** con la tabla vacía. Tres pruebas exigían
  `toBe(0)` y pasaban: contaban antes de que la página pintara. **No habrían pasado nunca sobre
  una tabla pintada, ni vacía ni llena** — una aserción imposible que vivía de la vacuidad.
- **Una aserción de ausencia se cumple sola en una página que aún no ha pintado.** «Con M01
  desactivado el inicio no deja hueco» llevaba semanas en verde **y no afirmaba nada**: `goto()`
  vuelve antes que React, y tanto `toHaveCount(0)` como `not.toContainText` pasan sobre un `body`
  vacío. Se descubrió por accidente al romper una costura a propósito: la prueba seguía **verde
  con el archivo entero y roja en solitario**, y la diferencia era cuánto tardaba la página, no
  lo que enseñaba. **Antes de afirmar que algo no está, hay que esperar a que esté lo que sí
  debe estar.** Es la tercera cara de la misma regla: `main` visible no es pantalla cargada.
- **Playwright transpila sin comprobar tipos.** Un error de tipos en una spec **no sale por
  ningún lado**: la prueba corre igual. Uno llevaba días dentro, introducido al ampliar la
  comprobación de Swagger. Ahora hay `pnpm typecheck` en `e2e/`, que es la única forma de verlo.
- **Romper de más da el mismo rojo por otra causa.** Al comprobar que una prueba afirma algo, hay
  que quitar **exactamente** la línea de la que depende: quitar las tres emisiones de un archivo
  habría puesto en rojo las mismas pruebas sin decir cuál de ellas sostenía cada aserción. Es la
  misma familia que «provocar un fallo distinto del que se quiere probar da el mismo rojo», y por
  eso se aísla con un ancla única.
- **La mitad no probada de una tanda probada es la que menos se mira**, precisamente porque la
  tanda salió bien. Al romper una emisión a propósito, tres de cuatro pruebas se pusieron rojas y
  la cuarta se dio por buena — vivía en otro archivo y **ninguna de sus aserciones se había visto
  fallar**. Hubo que romper el segundo archivo aparte. Una tanda no está verificada hasta que
  cada aserción ha fallado una vez.
- **Una conducta escrita para un caso y no para su simétrico es la forma del hueco.** Se buscó el
  simétrico de la baja —¿reactivar avisa?— porque editar una presentación no avisaba y su
  simétrico, desactivarla, sí. Esta vez no había hueco: reactivar pasa por `UpdateAsync`, que
  emite sin condición (`ProductService.cs:463`). **Pero la sospecha valía igual**, y ahora hay
  una prueba que lo fija en vez de una lectura que lo supone.
- **Una vía de investigación puede estar cerrada por no haberse grabado nunca, no por haberse
  perdido.** Los registros de PostgreSQL del contenedor **sí** cubren la ventana del incidente
  —llegan al 20/08 06:31— y aun así no contienen nada: `log_connections`, `log_disconnections` y
  `log_statement` están en `off`/`none`, así que una conexión que escribe una fila sin error no
  deja rastro. Distinguirlo importa: no se perdió la prueba, no se tomó.
- **El historial de PowerShell no ve lo que hacen los agentes.** PSReadLine solo graba consolas
  interactivas, y las herramientas de los dos agentes lanzan `powershell.exe -NonInteractive`,
  que no escribe historial — comprobado: la última escritura del archivo es del 20/08 19:17 UTC,
  once horas antes del incidente, pese a haber corrido decenas de comandos desde entonces.
  **Buscar ahí solo puede encontrar lo que tecleó una persona.**
- **Un contrato está cerrado cuando un uso nuevo no lo amplía.** El de selección de M01 se dio
  por cerrado con las tres respuestas de su primer consumidor, y el **segundo uso** —releer para
  refrescar un snapshot— le añadió un campo: `IsActive`, porque `null` estaba significando dos
  cosas a la vez, «lo dieron de baja» y «ya no existe», que piden respuestas distintas. Estaba
  cerrado contra **un** uso, no cerrado. Barato hoy porque nadie lo consume todavía; el mes que
  viene, no.
- **Y de paso, el dato que M01 cerró sin poder tener:** mirar el contrato desde fuera dio dos
  carencias —slug e imagen—; **usarlo de verdad ha dado cuatro más**: precio, publicación,
  categoría y ahora la baja. Ninguna se vio al mirarlo. Mirar un contrato sirve para no
  equivocarse en lo que hay; **no sustituye al primer cliente**.
- **Demostrar que un mecanismo puede producir el efecto no demuestra que produjera éste.** Al
  provocar el fallo del `.env` salió un mecanismo real —y contrario a lo que se creía— y se dio
  por explicado el incidente con él. No podía serlo: la fila la escribió un binario que declara
  `cms`, y **el de `main` no lo declara** — lo dijo el propio arranque al reiniciar
  (`ModuleSynchronizer.cs:165`). Hay que comprobar que el caso concreto pasa por el mecanismo,
  no solo que el mecanismo existe. Tercera de la familia, junto a «un detector mal parametrizado
  da el mismo verde» y «provocar un fallo distinto da el mismo rojo».
- **Gana el `.env` del árbol del binario, no el del directorio desde el que se lanza.**
  `DotEnv.Load` prueba `AppContext.BaseDirectory` primero y solo mira el directorio de trabajo si
  ahí no hay ninguno, y la búsqueda **sube por el árbol**. Comprobado provocándolo: ejecutando
  desde una carpeta con su propio `.env`, cargó el del proyecto igualmente. Así llegó un módulo
  en construcción a la base de la demostración —el 21 de agosto— sin que nadie se enterara en
  días. **La carga era muda**, y una configuración equivocada se ve exactamente igual que una
  correcta: levanta, conecta y funciona, contra la base de otro. Ahora el arranque dice de qué
  archivo cargó y a qué base apunta, sin la contraseña.
- **El worktree aísla lo que está en git; todo lo de fuera sigue compartido.** La base de datos,
  el puerto 5080, `MEDIA_PATH` y las variables de entorno no los separa nadie. Es lo que hace que
  dos ramas «aisladas» se pisen sin tocar un solo archivo del repositorio.
- **Un valor derivado cambia cuando cambia su entrada, no cuando cambia la fila.** Formulación
  de M02, y es la regla que gobierna cualquier snapshot: quien copia datos de otro módulo no
  necesita saber en qué tabla vive cada campo, necesita enterarse cuando lo que copió deja de
  ser cierto. De ahí que M01 emita `ProductoActualizado` al cambiar sus **presentaciones** o sus
  **categorías**, no solo al editar la fila del producto.
- **Un arreglo bueno hace visible un hueco que llevaba ahí desde siempre.** El contrato atómico
  de 04D —que el `PUT` del producto acepte código y precio cuando hay una sola presentación—
  destapó que el otro camino estaba mudo: **el mismo cambio observable emitía evento o no según
  cuántas presentaciones tuviera el producto**. Con una, por el `PUT`, que emitía; con tres, por
  `items/{itemId}`, que no. Nadie de fuera puede deducir esa diferencia, y no era una decisión
  de diseño: el `if (isDeactivating)` cubría el caso raro y dejaba fuera el frecuente —cambiar
  un precio.
- **Una precisión que abarata un problema hay que medirla antes de creérsela.** Se propuso emitir
  solo por los productos «cuya principal se desactiva y tienen otra activa», suponiendo un
  conjunto pequeño. Medido con la regla real de `ChooseTarget` (`Breadcrumb.cs:29`) contra los
  veinte productos de demostración, **cambian su categoría efectiva casi todos los de la
  categoría**: 4 de 4 en Oficina, 3 de 3 en Cuadernos. Faltaban dos casos —quien la tiene de
  principal y **no** tiene otra activa pasa a no tener ninguna, que también es un cambio; y quien
  la tiene de secundaria siendo la elegida porque su principal está inactiva.
- **Antes de arreglar lo que un detector señala, comprobar que el detector mira donde debe.** Un
  detector de desbordamiento listó cuatro pantallas rotas a 390 px por su tabla: eran falsos
  positivos, porque una tabla dentro de una caja con `overflow-x: auto` **no desborda la
  página**, se desplaza. Y el mismo día, un detector de ejemplos de Swagger dio cero con los
  dieciséis ejemplos ya puestos, porque los buscaba en el `requestBody` y con `$ref` viven en
  `components.schemas`. Las dos veces la lista tenía muy buena pinta. **Un detector mal
  parametrizado da el mismo rojo que uno bueno**, igual que daba el mismo verde.
- **Una búsqueda en vivo enseña el catálogo entero hasta que llega su respuesta, y la URL
  cambia antes que la respuesta.** Afirmar «esta tarjeta está» justo después de teclear el
  filtro puede estar mirando el render de antes: con la suite llena, una de las dos tarjetas
  buscadas aparecía en el listado sin filtrar y la otra no. Y esperar a que la URL lleve el `q`
  **no arregla nada**, porque la URL se actualiza al teclear y la petición va detrás —el
  recuento seguía en 12, una página entera sin filtrar, durante diez segundos.
  Lo que sí vale: **entrar ya filtrado** cuando lo que se afirma es «esto está en la tienda», y
  dejar el teclear para la prueba que va de teclear. El backend estaba bien: `q` con un número
  que no existe devuelve 0, comprobado contra el API antes de tocar nada.
- **Una carrera se mide esperando, no muestreando.** «Tras navegar el foco no está en el
  contenido» falló una vez en la suite entera: `toHaveURL` pasa en cuanto cambia el historial y
  `RouteFocus` mueve el foco en un efecto, que corre después. Entre las dos cosas hay un hueco
  que crece con la máquina cargada, y `page.evaluate` lo miraba una sola vez ahí dentro. **Un
  fallo intermitente en una aserción de estado casi siempre es esto**, y la primera hipótesis
  —que el `main` se remontaba— era falsa: vive en `AdminShell.tsx:90` y no se remonta al
  navegar. Comprobarlo antes de arreglar nada ahorró tocar cuatro páginas por una suposición.
- **Una aserción que da cero también hay que verla fallar una vez.** Corolario de «afirma la
  propiedad, no el elemento», y el tercer caso del mismo día:
  `expect(getByRole('radiogroup')).toHaveCount(0)` sobre un `fieldset`, que no toma ese rol
  solo, contaba cero hubiera radios o no. Una aserción de ausencia es indistinguible de una mal
  escrita **mientras pase**: la única forma de saber cuál es cuál es romperla a propósito y ver
  si el mensaje sale.

### Una barrera que calla no se distingue de una barrera que funciona

La entrada de arriba —la aserción de ausencia— resultó ser un caso de algo más grande. **Van
tres, y las tres tenían la misma forma:** algo escrito, en su sitio, que no podía disparar
nunca, y que por eso no se distinguía de algo escrito, en su sitio, que sí funcionaba.

| Qué estaba escrito | Por qué no podía disparar | Cómo se supo |
|---|---|---|
| El inhibidor de suspensión de la puerta | La receta envolvía con `kde-inhibit`, que **no propaga el código de salida** de su hijo: cualquier rojo salía como cero | Midiendo el código de salida de una puerta que se sabía roja, de las tres formas |
| La detección de suspensión del veredicto | `toISOString()` da UTC y `journalctl --since` lee local: pedía el diario **cinco horas en el futuro** y no volvía nada nunca | Comparando la cadena generada con `date` antes de fiarse de ella |
| Las dos pruebas de `ReactivacionRedSocialTests` | Exigían una base de datos que en su etapa todavía no existía: no podían correr | — |

Ninguna de las tres **fallaba**. Las tres **callaban**, que se parece mucho a estar bien.

**La pregunta que lo reconoce**, y sirve para cualquier barrera —una prueba, una aserción de
ausencia, un `CHECK`, un guard de arranque, un aviso de la puerta—:

> ¿Alguna vez he visto a esta barrera decir que no?

Si nunca ha disparado, lo que se sabe de ella no es que funcione: es que compila.

**La regla que sale de ahí.** Una barrera nueva **se provoca una vez a propósito y se observa
disparar**, antes de darla por puesta. Con una entrada sintética si hace falta; no vale
razonar que debería.

**Y donde se pueda, no se deja provocable: se provoca sola.** Es el paso que faltaba, y lo
señaló el líder: una barrera que solo dispara cuando alguien se acuerda de invocarla es
indistinguible de una que no funciona. Dejar la autoprueba como comando aparte habría
contradicho esta misma entrada en el commit que la introduce.

Así que las siete ramas del veredicto **se provocan dentro de la puerta**, antes de la etapa 1,
y si alguna calla la puerta no arranca. Cuestan unos milisegundos: son sintéticas y no hacen
entrada ni salida. Es la misma idea que `SILLAR_VERIFY_FORCE_FAIL=1`, que ya provocaba la
limpieza de la base efímera para verla ocurrir.

El comando sigue existiendo para lo que dentro no cabe —enseñar lo que escribe cada rama y
ejercitar las sondas reales—:

```bash
SILLAR_VERIFY_AUTOPRUEBA_VEREDICTO=1 node scripts/verificar.mjs
```

**Que la puerta compruebe su propio instrumental y no el producto es deliberado, y no es
nuevo:** `OMITIDAS_ESPERADAS` ya comprueba la contabilidad de la propia puerta, y
`SILLAR_VERIFY_FORCE_FAIL` existe para provocar su propia limpieza.

**El corolario, que es lo que cambió el código.** Una barrera que no puede mirar tiene que
decirlo, y decirlo distinto de «miré y no había nada». Las sondas del veredicto devolvían
`null` en los dos casos, así que el aparato que existe para decir por qué la puerta está rota
era indistinguible de estar averiado — y ahí fue exactamente donde se escondió el fallo de la
zona horaria. Ahora responden una de tres: lo vi, miré y no había, **no pude mirar y éste es
el motivo**. Callar sobre la máquina está bien; callar sobre la propia incapacidad de mirar,
no.

#### Y el reverso: una barrera que para en falso es la misma enfermedad

Al día siguiente de escribir todo lo anterior, la cuarta barrera de la serie apareció por el
otro extremo. La guarda de `e2e/.media-e2e` **bloqueaba una carpeta que funcionaba**: daba por
hecho que un `chmod` denegado significaba «la creó docker como `root`», cuando lo único que
significa es «no soy el dueño». Y si el dueño es el UID de la API, la carpeta está *mejor* que
si fuera nuestra — el proceso que escribe dentro es su propietario.

**El detalle técnico que lo hace no obvio, y que conviene tener a mano:** `chmod` exige ser el
dueño **con independencia del modo**. Una carpeta `drwxrwxrwx` que no es tuya sigue negándote
el `chmod`. Por eso el 777 de la worktree del otro frente no la habría salvado: la guarda le
habría caído igual en cuanto sincronizara.

Las dos formas son la misma enfermedad, y la enfermedad no es el sentido del error:

> **No haberla provocado antes de darla por puesta.**

La que calla te deja seguir con algo que no protege; la que para en falso te para con algo que
no está roto. En los dos casos lo que faltó fue verla decir que sí y verla decir que no.

**La corrección de fondo no fue el arreglo, fue poder provocarla.** La decisión salió a
`e2e/setup/medios.ts` como función pura —sin disco, sin docker, sin arnés—, y ahí los cuatro
estados se provocan en un segundo. Porque la razón real de no haberla provocado era que **no se
podía sin levantar el stack**, y una barrera que solo se puede provocar levantando medio
sistema es una barrera que nadie va a provocar. Si al escribir una guarda cuesta trabajo
provocarla, eso ya es el hallazgo: sepárala hasta que sea barato.

**Y una consecuencia para quien integra**, que sale de que este defecto pasara la revisión: se
comprobaron forma y territorio, no comportamiento. Una rama que introduce una barrera nueva no
se integra sin que la barrera **se haya observado disparar y dejar pasar**. Las dos mitades:
verla decir que no es la mitad que se recuerda; verla dejar pasar lo que debe es la que faltó
aquí.

#### Y el método que las cazó las tres: preguntar por otra vía

Las tres —el diario que no devolvía nada, la guarda que paraba en falso, y un
`find -newermt "today"` que dio **cero** archivos de un día en el que se habían escrito 67— no
fallaron. **Contestaron.** Sin error, sin excepción, con código de salida cero, y contestaron
mal. Ninguna herramienta avisó de nada.

El parecido no es que se equivocaran igual —la primera preguntaba por una ventana imposible, la
segunda leía bien un `EPERM` y lo interpretaba mal, la tercera filtró mal una fecha—. El
parecido es **la forma de la respuesta**:

> Un resultado demasiado limpio. Cero líneas. Cero archivos. Una negativa rotunda.

Un cero es una respuesta perfectamente válida y por eso no levanta sospecha, y es justo la que
da una herramienta a la que le has preguntado mal.

**Lo que las destapó fue siempre lo mismo, y no fue releer el código:** ir a por el mismo hecho
por una segunda vía, una que no compartiera el error.

| Lo que respondía mal | La segunda vía |
|---|---|
| `journalctl --since` con hora UTC | comparar la cadena generada con lo que imprime `date` |
| `chmod` denegado leído como «lo creó `root`» | mirar quién es el dueño de verdad, y contra qué UID corre la API |
| `find -newermt "today"` → 0 archivos | **enumerar** por fecha en vez de filtrar por fecha |
| un comentario que afirmaba que `globalTeardown` solo corre si `globalSetup` terminó | **ejecutarlo** y ver que también corre cuando lanza |

La cuarta fila añade un caso que no es una herramienta sino **un comentario del propio
repositorio**, y no cambia nada: una afirmación escrita sobre cómo se comporta el código es una
respuesta como cualquier otra, y se comprueba igual. Ésa además llevaba meses ahí.

**La regla, que es barata:** cuando una comprobación devuelva justo lo que hacía falta para no
tener que hacer nada —cero resultados, nada que revisar, todo en orden—, consíguelo una segunda
vez de otra manera antes de creértelo. Y si las dos vías no pueden equivocarse igual, mejor:
**fíate del que enumera antes que del que filtra**, porque enumerar enseña lo que hay y filtrar
solo enseña lo que sobrevivió a una condición que puede estar mal escrita.

#### Una guarda pertenece a la operación que protege, no a quien la llama

La barrera que impide destruir el stack e2e de otra worktree se escribió primero en
`global-setup`, que es donde estaba el problema *a la vista*: es lo que se ejecuta al arrancar
la suite. **Y no servía.** `globalTeardown` llamaba a la misma operación destructiva sin pasar
por ahí, y remataba el trabajo un segundo más tarde.

> Poner la guarda en un llamador protege de ese llamador. Ponerla en la operación protege de
> todos, **incluidos los que todavía no existen**.

Es fácil de razonar al revés, porque el llamador es donde se entiende la intención y la
operación es donde solo se ve el mecanismo. Pero la intención se duplica y el mecanismo no.

**Y no se descubrió razonándolo: se descubrió provocándola.** La guarda estaba escrita, era
correcta en su sitio, y el stack ajeno moría igual. Sin la regla de provocar en las dos
direcciones habría entrado en `main` como una barrera que no protege — la segunda en dos días.

#### Un pariente pequeño de lo mismo: citar de memoria

En el mismo tramo, un informe dio el identificador de un commit como `76e60b6` cuando era
`d2197bf`. Es la misma familia que las citas de `ENTORNO.md` que se habían desplazado once
líneas al editar el fichero que citaban: **una afirmación sobre el árbol escrita sin volver a
mirarlo**. `CLAUDE.md` ya lo dice para archivo y línea; vale igual para un hash, un recuento o
un nombre de rama. Si no lo acabas de leer, no lo escribas.

#### La tercera forma: una barrera que habla con seguridad y se equivoca

*6 de septiembre de 2026*

Esta sección empezó con barreras que **callan** y creció con barreras que **se detienen en
falso**. Falta la tercera, y es la peor de las tres.

La puerta murió en la suite e2e y el veredicto dijo:

```
ES DEL ENTORNO (probable) — algo del stack no llegó a levantarse.
  Coincide con /Connection refused .*5\d{4}|ECONNREFUSED/i.
  Antes de mirar el código, mira docs/ENTORNO.md.
```

Era falso. Los `ECONNREFUSED` eran líneas `[WebServer] AggregateError [ECONNREFUSED]` del proxy
de Vite a partir de la 398 del registro; la línea de resultado de Playwright —`1 failed`,
`126 passed`— estaba en la 375. El ruido llegó **después** de que la suite hubiera terminado de
correr. El stack se levantó, el navegador arrancó y las specs se ejecutaron, y **la prueba de
que la firma era imposible estaba dentro del mismo texto que la firma estaba leyendo**.

**Por qué es peor que callar.** Una barrera que calla te deja donde estabas: sin ayuda, pero
mirando. Una que se detiene en falso te para, y al menos te para delante del problema. Ésta te
manda a otro sitio: dice «antes de mirar el código, mira el entorno» justo cuando el código es
lo único que hay que mirar. Convierte el aparato que existe para ahorrar media hora en el que
la gasta.

**Y el mecanismo es el que hay que retener, porque no es de esta firma.** Las firmas se
recorrían primero y sin condición: la primera que coincidía ganaba, aunque la salida contuviera
la prueba de que no podía ser. Una firma que significa «el stack no llegó a levantarse» no
puede hablar sobre un texto que dice `N passed`.

> **Una firma habla solo si su desmentido calla.**

Así que el desmentido no se escribió como un caso especial de esa firma, sino como un campo de
la tupla —`[patrón, explicación, desmentido]`, `scripts/verificar.mjs`—: cualquier afirmación
sobre el entorno puede toparse con la prueba de que no ocurrió, y quien la escriba tiene ahora
dónde ponerla.

**Cómo se supo, que es la parte que se repite.** No razonando sobre la expresión regular: se
buscó en el registro **dónde** aparecía cada coincidencia y **en qué línea** estaba el
resultado. Es otra vez preguntar por otra vía —la firma decía «hay un ECONNREFUSED», que era
cierto; la pregunta útil era «¿dónde, respecto a lo que ya había pasado?»—. Y también es otra
vez enumerar en vez de filtrar: `grep -c` habría dado un número que confirmaba el veredicto.

**La provocación correspondiente se comprueba por ausencia**, y es la única del conjunto que lo
hace: se le da al veredicto un texto con `ECONNREFUSED` *y* con la línea de resultado, y se
exige que **no** atribuya al entorno. Lo que dice entonces es «Sin veredicto», que es la
respuesta correcta: no sabe. Una barrera nueva se provoca una vez a propósito y se observa
disparar; ésta se provoca una vez a propósito y se observa **callar**.

---

## 5. Pendientes

**Se mudaron a `docs/PENDIENTES.md`, y con ellos el criterio de que cada uno lleve su disparador.**

Estaban aquí, y aquí no se leían: cuatro pendientes vivos enterrados en la línea 457 de un documento
de novecientas, cuya propia cabecera dice que sirve para saber **con qué criterio** se decide y **qué
toca ahora** — narrativa, no lista de tareas. Uno llevaba desde el 18 de agosto sin que nadie lo
mirara, y se redescubrió por un `test.fail` en la salida de la suite, no leyéndolo.

Esta sección conserva su número porque hay referencias que apuntan aquí —§4 la nombra— y romperlas
al mudarse habría sido cambiar un problema por otro.

**La §6 de abajo no se mudó**, y es deliberado: no es trabajo aplazado, son unos cinco minutos de
juicio humano que ninguna prueba puede dar.

## 6. Verificación manual pendiente

Está en **`VERIFICACION-VISUAL-CORE.md`**, que es su único sitio: aquí solo se resumía qué
mirar y allí se dice cómo. Quedan **unos cinco minutos** de trabajo humano —tres juicios que un
modelo no puede afirmar— y dos de los tres se hacen sobre `e2e/screenshots/index.html` sin
levantar nada. El arnés absorbió todo lo demás el 18 de agosto: 24 pruebas, dos ejecuciones
seguidas limpias.

---

## 7. Registro

**19 ago · los tres criterios huérfanos, y lo que el armazón nunca tuvo.** 74 pruebas, dos vueltas limpias. **Nueve criterios de cierre marcados**: entran el del schema y el de la idempotencia.

**Los tres se comprueban haciéndolos**, que es la única forma que vale: el schema se desinstala de verdad —y se comprueba fila por fila que `core` sigue entero, porque las cuatro FK de M01 apuntaban a `core.media_assets`— y **se vuelve a crear**, que es la otra mitad del criterio. La idempotencia se prueba corriendo el seed dos veces y **comparando estados**, no la ausencia de excepciones. La prueba vive en `zz-instalacion.spec.ts`, con el prefijo puesto a propósito: Playwright ordena por nombre y desinstalar el catálogo antes de tiempo dejaría sin base a todas las specs de M01.

**Swagger queda a medias y se dice cuál mitad.** Se afirma que las 18 rutas están documentadas y que **ninguna operación se queda sin resumen**. Lo que no se afirma es la calidad de los ejemplos: que un cuerpo de ejemplo sea representativo es juicio, no comparación.

**Y lo que la tienda no heredó resultó que el armazón tampoco tenía.** `main` lo cazó `axe`; enumerando lo que `axe` no mira aparecieron **tres más, y faltaban en las dos mitades**: el título del documento era el mismo estático en las trece pantallas, el foco se quedaba en el menú al cambiar de ruta, y no había enlace de salto. Resueltos en sitio compartido — el título lo pone `PageContainer`, que ya recibía uno, así que el panel entero quedó cubierto sin tocar ninguna pantalla.

**El arreglo del foco tenía un fallo que solo se ve ejecutando:** con una bandera booleana de «primera vez», `StrictMode` invoca el efecto dos veces en desarrollo, la primera la consume y la segunda cree que hubo navegación — así que robaba el foco nada más cargar y rompía el recorrido con Tab desde el principio. Lo destaparon dos pruebas de otras specs, no una relectura. Se corrigió comparando **la ruta anterior**, que sobrevive a la doble invocación.


**19 ago · M01 entrega 04E: la tienda pública.** Las tres rutas —`/catalogo`, `/catalogo/:categoria`, `/producto/:slug`— con 65 pruebas de extremo a extremo en dos proyectos, dos vueltas limpias. **Suben a siete los criterios de cierre marcados**: entran el del cono y el de la búsqueda, que cierra la mitad que le faltaba al de `ARTESCO`.

**Estrena los tres componentes de 04D-bis, y encajaron los tres.** `FilterChip` para los filtros envueltos, `NoResults` para «no hay resultados para *tornillo*» —sin acción principal, porque el arreglo ya está en pantalla— y la nota de `EmptyState` para la categoría vacía. Ninguno pidió cambios al montarlo, que era la pregunta.

**Un hallazgo real de accesibilidad:** las páginas públicas **no tenían landmark `main`**. El panel sí lo tiene desde el armazón; la tienda nace fuera de él y nadie lo había puesto. Lo cazó `axe-core` con `landmark-one-main` al montar la primera pantalla, no una revisión.

**Tres frases que salen del dato y no de una cadena escrita a mano**, que es lo que evita que mientan al cambiar los datos: la nota del precio de las opciones —«todas cuestan lo mismo» solo si de verdad coinciden—, la miga que cae a otra categoría activa cuando la principal se desactiva, y la versión larga de la miga, que **solo aparece si hay origen y no coincide** con lo que se muestra.

**Y dos fallos míos en las pruebas, del mismo tipo que ya tienen regla:** conté `.ti-nophoto` sin esperar a que la rejilla cargara —medir el hueco—, y la prueba del precio se fiaba de que sus productos estuvieran en la primera página, cosa que dejó de ser cierta en cuanto otra spec llenó el catálogo. Las dos pasaban solas y fallaban en la suite completa.


**19 ago · M01 entrega 04C: productos.** 54 pruebas de extremo a extremo en dos proyectos, dos ejecuciones seguidas limpias. **Cinco criterios de cierre del SPEC quedan marcados**, cada uno con la prueba que lo respalda; los otros doce siguen abiertos y se dice por qué.

**La regla que gobierna la pantalla, y dónde vive.** «La variante es invisible mientras haya una sola» se resuelve **en la capa de servicios**, no en el formulario. Al crear, el API ya lo tenía pensado: `code` y `barcode` viajan como campos del producto y el servidor los pone en la variante que crea solo. Al **editar** no —el contrato del producto no los lleva— así que hay dos peticiones. Esa costura la absorbe `productsService.update`, y si la absorbiera la pantalla, **cada pantalla futura tendría que volver a saber que existe una variante**.

**La forma admite 04D sin rehacerse.** Los tres campos de la variante única viven juntos en su propio bloque y el formulario ya distingue una variante de varias: con más de una enseña una frase y no los toca. Cuando llegue la tabla, sustituye ese bloque y nada de alrededor se mueve.

**Lo que arrastraba el sistema de diseño, aplicado:** la altura de los controles pasa a ser **token declarado** (`--alto-control-sm/md/lg`) en vez de aritmética de relleno y tipo — un botón medía 38,5 y un campo 46 por un `line-height` que solo tenía uno de los dos. Y `Pagination` deja de fijar `sm` por dentro: la navegación del catálogo estaba en botones de 26,8 px, imposibles de acertar en móvil.

**La regla que lo explica, y que sola habría cazado la paginación:** *`sm` vale para un control repetido en fila densa con ratón, **y solo cuando existe otra manera de hacer lo mismo**.* «Siguiente» no cumple ninguna de las dos: no hay segunda vía para llegar a la página 2.

**Y la prueba de la altura no afirma un número mágico**, afirma la propiedad: que el campo y el botón de la misma fila midan lo mismo. Falló a la primera —39 contra 36— porque el relleno del campo se comía el mínimo, que era exactamente el desajuste que el token venía a quitar.


**18 ago · M01 entrega 04B: categorías, y el detector de traducción.** 39 pruebas de extremo a extremo, dos ejecuciones seguidas limpias. 221 de backend.

**Lo primero fue contar, no arreglar.** `brands` llevaba días devolviendo 500 y `categories` tenía el mismo defecto: dos casos y ninguna idea de cuántos más había. La respuesta es **27 endpoints en M01, 26 sanos, 1 roto** — el ya conocido. No había una tercera sorpresa.

De ahí sale **`e2e/tests/api-traduccion.spec.ts`**, que no es una suite: llama a cada endpoint una vez y afirma que no devuelve 500. Cubre el punto ciego exacto de «las pruebas de lógica no tocan la base» — **lo que solo se rompe cuando EF traduce a SQL es invisible para ellas**. Dos detalles que lo hacen valer:

- **Llama a los listados con sus filtros puestos**, no pelados. `category`, `brand`, `q`, `page`, `pageSize`: el `.Where(métodoDeInstancia)` se cuela justo ahí, que es la familia que motivó el detector. Sin parámetros, esas ramas no se ejecutarían nunca y el verde sería falso.
- **Una segunda prueba afirma que la lista tiene 27 rutas distintas**, para que no envejezca en silencio cuando alguien añada un endpoint y no lo vigile.

Escribiéndolo apareció otro despiste del mismo tipo: `lookup` recibe `codigo`, no `code`, así que la primera versión caía en la guarda de vacío sin ejecutar la consulta. Un detector mal parametrizado da el mismo verde que uno bueno.

**Categorías es el segundo caso real, y por eso aquí se extrae.** `services/media.ts` y `LogoPicker` salieron de M01 a `src/shared/media/` como `gallery.ts` e `ImagePicker`. Se miraron de cerca antes: la única diferencia era la etiqueta del campo —«Logotipo» contra «Imagen»—, que vive en el formulario. Eran la misma cosa.

**Dónde categorías se aparta de marcas, a propósito:** aquí **sí** se cuenta. La regla 9 pide avisar cuántos productos se quedan sin la categoría, y en marcas se decidió no contar. No es incoherencia: el SPEC pide una cosa en un sitio y la contraria en el otro, y las dos tienen su motivo escrito.

**Confirmado que la baja NO promueve otra categoría como principal** (`CategoryService.DeactivateAsync` solo cambia `IsActive`; nada toca `Product.PrimaryCategoryId` en `Product.cs:52`, y nadie escucha `CategoriaDesactivada`). Design había propuesto promover a la siguiente: contradice la regla 9 y, sobre todo, cambiaría la miga de pan de N productos en silencio — lo mismo que la regla 3 prohíbe para el slug, y por el mismo motivo.

**Dos correcciones que salieron de revisar lo de 04A:** `useDelayedFlag` no garantizaba permanencia mínima, así que una respuesta de 1010 ms enseñaba el indicador 10 ms — el umbral solo movía el parpadeo a la ventana siguiente. Y al añadirla **bajé el umbral a 200 ms sin darme cuenta de que la ENTREGA-04A §4 dice «por debajo de un segundo, nada»**; lo destapó la prueba que ya cubría esa conducta, no una relectura.

**18 ago · M01 paso 4, entrega 04A: marcas.** Primer módulo aparte de CORE que se monta a sí mismo en el frontend. 7 pruebas nuevas en `e2e/`, 31 en total, dos ejecuciones seguidas limpias.

**Lo que importa no es la pantalla, son los cuatro defectos que destapó**, y tres de ellos llevaban semanas ahí:

- **`GET /api/admin/catalog/brands` devolvía 500 desde el paso 3.** `BrandService.ListAsync` proyectaba con `.Select(Project)`, un método de **instancia**, y EF Core aborta la consulta. Nunca se vio porque **las pruebas del módulo son de lógica pura y no tocan la base**: la primera pantalla que llamó al endpoint lo encontró en el primer intento. La lección ya estaba escrita —«verificar el efecto observable»— y esta vez el efecto observable era *que la pantalla cargue*.
- **`CategoryService.cs:147` tiene el mismo defecto, idéntico.** No se tocó: categorías está fuera del alcance de esta entrega y nada de ella depende del endpoint. Se arregla con su entrega, y con su prueba.
- **La fila atenuada de la tabla diluía el texto hasta 2.14:1.** `opacity: .55` sobre `tr[data-dimmed]`. **Es el mismo fallo que ya obligó a quitar el `opacity` de `.mod.is-off`**, cometido en otro componente. Afectaba también a usuarios y medios; nadie lo había visto porque ninguna prueba había atenuado una fila con `axe` mirando. Ahora la fila se marca con un borde y el estado lo dice la insignia, que lleva texto.
- **El `<header>` del Drawer era un segundo landmark `banner`.** Un `<header>` que no cuelga de `article`/`aside`/`main`/`nav`/`section` se mapea a `banner`, y el armazón ya tiene el suyo. Afectaba a cualquier panel lateral, incluido el de usuarios de CORE.

**Un cambio de mensaje decidido con JP**, no incidental: el 409 de marca repetida distinguía nombre de slug, pero **repetía la grafía que la persona acababa de teclear**. Ahora consulta la que ya existe y las enseña las dos: *«Ya existe una marca llamada «Faber-Castell». Los nombres no distinguen mayúsculas, así que «FABER-CASTELL» y «Faber-Castell» son la misma marca.»* Sin ver la otra, no se entiende qué choca — en pantalla no hay dos nombres iguales.

**Lo que faltaba en `src/shared/`: `useDelayedFlag`.** El indicador de carga no debe aparecer por debajo del segundo. Un spinner que entra y sale hace que una respuesta rápida se perciba como lenta, y además mueve el contenido dos veces.

**18 ago · el arnés cierra la verificación de CORE, y lo que encontró al escribirlo.** De 6 pruebas a 24. La guía manual baja de 30–40 minutos a unos cinco, y CORE queda **verificado de punta a punta** — el pendiente más viejo del proyecto, abierto desde el 14 de agosto.

Tres defectos reales, ninguno visible sin ejecutar:

- **El `<input type="file">` de la galería no tenía etiqueta.** Impacto **crítico** en axe-core. Al ser `sr-only` está oculto a la vista pero **no al lector de pantalla**, así que quien navega con uno llegaba a un campo mudo. Una línea: `aria-label`.
- **`--danger` de noche rompía el botón de peligro.** Se lo di como color de *texto* al arreglar el contraste en oscuro, pero `.ui-button--danger` lo usa de *fondo* bajo texto blanco: 2.68:1. **Es el mismo error de doble uso que ya había obligado a partir `--primary` en `--link`, cometido otra vez tres días después.** De ahí sale `--on-danger`, y la regla general: antes de dar tono oscuro a un semántico, mirar si alguien lo usa de fondo.
- **La auditoría enseña identificadores.** Ver §5: es el único que queda abierto, porque lo que falta es una decisión de producto, no un arreglo.

Y un cuarto que era del propio arnés y es el que más conviene recordar: **tres pruebas transversales estaban pasando sin mirar nada.** Esperaban a que `main` fuera visible, que se cumple con el spinner todavía puesto y la tabla vacía, y escaneaban el hueco. Solo se notó porque la de auditoría pasaba unas veces sí y otras no — si hubiera sido consistentemente verde, habría seguido mintiendo. **Una prueba intermitente no es un incordio: es la única señal de que otra prueba estable puede estar vacía.** Corregido esperando a `networkidle` y a que no quede spinner.

Dos decisiones de forma que conviene imitar. **`test.fail` para el defecto conocido**, en vez de exentar la pantalla del recorrido: exentarla lo habría escondido, y así queda escrito en código, sin rojo permanente, y avisa si alguien lo arregla. Y **los ficheros de apoyo de medios no existen**: se pasan como buffers en memoria a `setInputFiles`, así que el binario de 5 MB no entra al historial de git ni hay que limpiar nada del disco.

**18 ago · se deshace el trabajo en dos chats, dos días después de montarlo.** Lo que importa no es que se fusionaran, es **por qué se probó y por qué no funcionó**, que es lo que evita repetirlo dentro de tres módulos.

**Por qué se montó, y sigue siendo una razón buena.** Dos chats daban un **segundo lector**. No era jerarquía: una decisión de datos tomada mirando una pantalla concreta optimiza para esa pantalla, y el módulo tiene que servir a dos productos y a clientes que no existen todavía. Quien validaba veía lo que desde dentro no se ve, porque no había estado en la conversación donde se decidió.

**Por qué se deshizo: el cartero era el cuello de botella.** No fue una molestia de proceso, produjo daño medible:

- **Dos lecturas incompatibles del mismo `Dockerfile`**, sobre qué excluye `.dockerignore` en los módulos de demostración. Ninguno de los dos podía preguntarle al otro: solo escribirle a JP y esperar. De ahí salió la regla que sí se conserva —**toda afirmación sobre código cita archivo y línea**— pero el problema de fondo era estructural, no de rigor.
- **Mensajes truncados dos veces** al copiar bloques largos entre chats. Trabajo perdido sin que nadie se enterara en el momento, que es la peor forma de perderlo.

**Por qué la mensajería directa entre agentes no lo arregla**, aunque exista y sea tentadora. Dos razones, y la segunda es la que decide: los agentes **viven dentro de la sesión que los creó y mueren con ella**; y sobre todo, **SILLAR no es dos equipos paralelos, es uno en serie con validación** — se decide, se reporta, se valida reversibilidad, pasa el testigo. La mensajería directa resuelve «dos equipos que no se pisan». Aquí el problema era el contrario: no sobraba coordinación, faltaba inmediatez en una cadena que ya era secuencial.

> **El criterio para la próxima vez.** Partir el trabajo en dos cabezas paga cuando hay **dos flujos que avanzan a la vez y se estorban**. No paga cuando hay uno solo que avanza por pasos: ahí cada frontera entre cabezas es una espera, y las esperas se pagan en mensajes copiados a mano.

**Lo que se pierde y no se sustituye solo:** ese segundo lector. Queda en su lugar algo más frágil —el mismo agente revisándose— y por eso el `REVERSIBLE No` pasa a ser lo único que protege, se escribe **primero**, y la pregunta del validador hay que hacérsela en voz alta: *¿esto lo necesita el módulo, o lo necesita esta pantalla?* Está en `CLAUDE.md`, «El lector que ya no está». Conviene recordar que los tres casos de los que este proyecto se salvó por poco —colación, claves primarias, nivel de variante— los cazó alguien mirando desde fuera de donde se decidió.

**Seis pendientes heredados** quedaron sin registrar porque Frontend no escribía en esta bitácora. Están en la §5.

**14 ago · F-08 y entrega 4a.** Decidida la identidad del panel (`MARCA.md` §6) y la regla de que `installation_key` no sale del servidor — se detectó que la fase 5 tendería a meterla en el archivo de licencia, poniendo la clave del CSRF en manos del cliente.

De Claude Code se aprobaron: el estado de reconexión fuera de React, la recarga completa al reconectar, las tres barreras de `Sillar.Modules.Demo` —dos de compilación— y `describe()` reutilizando la frase del servidor.

**Consecuencias anotadas:**

- La recarga completa pierde un formulario a medias en otra pestaña. Cuando haya formularios largos, avisar antes de recargar.
- `describe()` convirtió los mensajes del API en texto de interfaz. Y mostró un código donde 4a pedía nombre y enlace: por eso el 409 pasa a llevar `blockedBy` estructurado, corregido en el §0 de 4b antes de que el patrón se repita.

**15 ago · corregida la topología del ERP (ADR-017).** Internet pasa a ser casi obligatorio y el trabajo sin conexión queda como modo degradado. Con eso cae el modelo de satélites con proyección parcial y entra **mando y copia**.

La aportación que hay que conservar: **«respaldo» estaba nombrando dos cosas distintas** —la réplica en caliente, que protege contra «el mando no responde ahora», y el volcado, que protege contra «el mando se perdió»— y ninguna sustituye a la otra. Y una segunda: **la copia de la web no rescata al mostrador**, porque si el mostrador pierde internet tampoco alcanza la nube. Al mostrador lo rescata su base local. Son dos protecciones para dos caídas distintas.

Segunda vez que una premisa sobre el ERP resulta falsa —la ADR-013 murió por lo mismo—. Por eso la 017 deja lo abierto marcado como abierto en vez de completarlo por simetría.

**Añadido el conteo global sobre las existencias por sucursal**, y con él **M17 Sucursales** (`branches`). Suma visible de todos los locales, para que cuando aquí se acabe se sepa que la solución está en otro sitio.

Yo había propuesto arrastrar la antigüedad de cada réplica y reservar en cada consulta. JP corrigió las dos, y las dos correcciones son mejores:

- **Solo se suma lo conectado**, con un aviso que dice qué falta. Más simple, y sobre todo **el error va siempre hacia abajo**: el sistema puede quedarse corto, nunca prometer de más. Es el criterio de fallar ruidosamente aplicado a un número.
- **Preguntar no es comprar.** La mayoría de quien pregunta no lleva. Reservar en cada consulta llenaría los otros locales de apartados fantasma. La consulta es libre; separar y trasladar nacen de la intención del comprador y son documentos explícitos.

Y quedó resuelto lo que estaba abierto: el concepto de sucursal **no va en CORE ni en M09, va en su propio módulo**. La formulación que lo hace desmontable: *no aporta «sucursal», aporta «más de una»*. La dependencia va de M17 a M09 y nunca al revés — un negocio de un solo local no debe ver la palabra en ninguna pantalla.

**18 ago · el arnés `e2e/` en pie, y lo que encontró en su primera vuelta.** Playwright con puerta de cero errores de consola y `axe-core` en los dos temas. Seis pruebas verdes, dos ejecuciones seguidas limpias.

**Lo que justifica el esfuerzo entero está en lo que encontró al primer intento**, y son defectos reales que nadie podía haber visto antes: el tema oscuro **nunca había sido alcanzable**, así que su contraste jamás se había podido comprobar. Salieron cuatro:

- `.mod.is-off` bajaba la opacidad al 62% y con eso el texto caía por debajo de 4.5:1.
- `--success` y `--warning` estaban justos en claro y **rotos en oscuro**: solo sus variantes de fondo tenían anulación oscura, el color de primer plano no.
- `--primary` se usaba a la vez como fondo de botón y como color de enlace en texto — 8.4:1 en un sitio, **1.88:1** en el otro. Se partió en un rol nuevo, `--link`.
- Un salto de jerarquía de encabezados, `h3` bajo `h1`.

Dos decisiones suyas que conviene imitar. **`GET /api/setup/status` pasa a responder siempre**, en vez de filtrar su 404 en la prueba: ese 404 no era ruido del arnés, es lo que recibe el navegador de cualquier usuario en cada carga de página. Filtrarlo en el test habría escondido un problema real. Y **`duringExpectedOutage()`** como única válvula al cero-errores, en lugar de relajar la regla: un reinicio real y un 409 provocado no se pueden observar sin que el navegador anuncie el fallo de red. Es física, no descuido.

**Consecuencia que hay que atender antes de construir nada:** los tokens cambiaron **después** de que Claude Design produjera las pantallas de M01. Hay que resincronizar el sistema de diseño antes de implementarlas.

**16 ago · paso 3 de M01 cerrado.** Contrato, seis eventos, API pública y de administración, todo con CSRF y auditoría, barrera en `Editor`. 221 pruebas, 0 advertencias.

Dos piezas de CORE salieron a `Sillar.Core.Contracts` porque M01 fue **su segundo caso real**: `IAuditWriter` con sus tipos y `AdminRole`, más el filtro de CSRF. Una de ellas llevaba el comentario que lo predecía —«se mueve al contrato en cuanto M01 lo necesite»—, que es la regla del segundo caso funcionando como debe: se anota dónde va a hacer falta y se mueve cuando pasa, no antes.

La lógica pura vive aparte y se prueba sin base: generación de slug, detección de ciclos, precio efectivo, el mensaje de la regla 8 y la miga de pan con su respaldo.

**Verificado en vivo contra imagen reconstruida y base limpia**, no solo con pruebas unitarias: el caso del restaurante, el del plumón, el del cuaderno, el del cono, la unicidad de la regla 4 con mensajes por restricción, la 6, la 8 bloqueando y desbloqueando, la 9 contando sin cascada, el respaldo de la miga, `lapiz` → `LÁPIZ` por el endpoint real, el tope de `pageSize`, la colisión de marca por mayúsculas, el 403 sin CSRF y el rechazo de un medio inexistente.

**16 ago · paso 2 de M01 cerrado, y la ADR-018 aplicada.** `core.media_assets` replica con clave `uuid` v7 acuñada una sola vez en `MediaStorage.SaveAsync` —el mismo valor en la fila y en el disco—, las cuatro FK del catálogo pasan a `Guid`, y las migraciones de CORE se refundieron en una sola, que es lo que la ADR-018 autorizaba por no haber instalación desplegada. Las 181 pruebas siguen en verde (132 + 49).

Dos aciertos de Claude Code que conviene imitar:

- **`TryAddNodeIdentity` en `Sillar.Shared.Replication`**, creado solo cuando CORE se convirtió en el segundo módulo que lo necesitaba. Es la regla del segundo caso real aplicada bien: no existía cuando solo lo usaba el catálogo.
- **Verificó ejecutando, no aplicando.** Base desde cero, migraciones, e `INSERT` reales dentro de una transacción revertida para comprobar que el `CHECK` del slug rechaza `Faber-Castell` y acepta `artesco`. «La migración se aplicó sin error» no demuestra que una restricción haga lo que dice: hay que intentar violarla.

**15 ago · paso 2 de M01 al 80%, y el error que destapó (ADR-018).** El proyecto, las seis entidades, las seis configuraciones y la migración inicial están escritos y compilan sin advertencias. Faltan `02_seed.sql`, `99_drop.sql`, diccionario y ER.

Al revisar la migración apareció que las cuatro FK hacia `core.media_assets` eran `integer` — correctas según la ADR-016 y **rotas** según la ADR-017: el catálogo se replica y los medios no, así que el catálogo llegaría a la web sin fotos y sin error. **El fallo era de mi tabla de clasificación**, no de la implementación. De ahí sale la regla que faltaba, ya en la §3.

Se resolvió con algo que ya existía sin verse: los nombres de archivo que genera CORE **ya son `uuid` v7**, así que la clave entera de la fila era un segundo identificador para lo mismo. Ahora son el mismo valor.

Dos consecuencias anotadas: **M16 tendrá que mover archivos además de filas** —una fila de medios sin sus bytes es una imagen rota, peor que una ausente—, y **`core.admin_users` cae bajo la misma regla** en cuanto las ventas registren quién vendió. Se decide antes de M13, no en M16.

De Claude Code se aprueba todo, y una aportación que no era mía: **PostgreSQL no admite expresiones regulares sobre colaciones no deterministas**. El `CHECK` del formato del slug se crea sin protestar y después ningún `INSERT` funciona. Resuelto con `COLLATE "C"` dentro del propio `CHECK`. Eso se descubre ejecutando, no leyendo.

**15 ago · revisión del repositorio completo.** Higiene correcta: `.env` ignorado, `/media/` ignorado y anclado a la raíz, nada sensible rastreado, ningún archivo de cliente. Se corrigieron tres desfases reales:

- El `CLAUDE.md` había **perdido dos reglas del frontend** —prohibición de `localStorage`/`sessionStorage` y colores solo desde `tokens.css`— que estaban decididas en F-08 y no llegaron al archivo. Recuperadas, junto con la de «ningún error genérico, ningún botón Aceptar».
- El catálogo de módulos y el roadmap **no conocían el ERP**: faltaban M13 a M17 y M09 seguía en fase 4.
- Aplicada la regla de claves `uuid` v7 de la ADR-016, que es lo que bloqueaba la primera migración de M01.

**15 ago · SPEC de M01, y las dos decisiones estructurales que trajo.** Yo había propuesto una sola categoría por producto y variantes fuera de alcance. Los dos casos que dio JP tumbaron las dos:

- **Conos = deporte y juguete; calculadora = tecnología y curso de matemáticas.** Segundo y tercer caso real, así que **N:M entra ahora**, con categoría principal para la ruta y la miga de pan. Anotado para no forzarlo después: «curso de matemáticas» no es una categoría del mismo tipo que «deporte», y una lista de útiles por grado y colegio **no es una categoría** sino un conjunto con dueño y vigencia — va a M07.
- **Plumón verde y azul: todo igual salvo el código.** JP propuso un producto con varios códigos y característica elegida en la venta. Correcto en la intención, incompleto en un punto: **con un solo nivel, M09 cuenta un número y la tienda con 3 verdes y 0 azules diría «hay 3»** — justo lo que la ADR-017 prohíbe. Se resuelve con `product_items`: el producto guarda lo compartido, la variante guarda lo que varía. Nada se duplica.

La pregunta que separa las dos cosas y que hay que reusar: **¿puedo quedarme sin esta variante teniendo las otras?** Sí → variante, con código y existencia propios. No → característica de venta, un texto en la línea, y eso sí se aplaza a M13 porque no cambia ninguna clave.

Se aplica el mismo patrón que M17, y conviene que se note: **la tabla de variantes no aporta «variante», aporta «más de una»**. Todo producto nace con una, sin nombre e invisible; la palabra no aparece en pantalla hasta que existe la segunda.

**Entrega 4b cerrada, y con ella CORE.** Un solo patrón nuevo, la galería. Claude Code encontró al verificar que la marca de «cuenta eliminada» en auditoría se apoyaba en `admin_user_id` nulo, que también es lo que llega en un acceso fallido con correo inexistente: la auditoría habría acusado de cuenta borrada a quien solo escribió mal su correo. Corregido.

**20 ago · 04D cerrada, y el paso 4 con ella.** La tabla de presentaciones, el control N:M de
categorías y el precio de la tarjeta. Catorce de diecisiete criterios del SPEC marcados; los
tres que quedan son de cierre —la asociación de imágenes, los ejemplos de Swagger y el repaso
de móvil y teclado.

Lo que encontró la entrega no estaba en su alcance, y es lo que más valió:

- **El armazón llevaba roto en móvil desde que existe.** Una media query escrita antes de su
  regla base no aplica: el CSS declaraba esconder la barra lateral a 860 px y no escondía nada.
  Lo cazó la comprobación de 390 px de la tabla de presentaciones, que no iba a eso. Y el
  arreglo no fue aplicar lo que el CSS decía, porque **no hay menú en la barra superior**:
  esconderla habría dejado el panel sin ninguna forma de navegar. Pasa a fila envuelta.
- **`Button` era `type="submit"` por defecto**, que es el defecto del HTML y nadie lo había
  declarado. «Añadir presentación», dentro del `<form>`, guardaba el producto entero: el
  síntoma era un producto chocando consigo mismo por su propio código.
- **La galería devolvía filas de archivos dados de baja con la `url` vacía.** Un `?? ""` que
  parecía defensivo y pintaba un hueco.

Los tres tienen la misma forma: **algo que estaba escrito y no se ejecutaba nunca**. Es la
misma familia que el `GET /brands` con 500 desde el 16, y la razón de que el detector de
traducción exista. Lo que no se ejecuta no está probado, aunque esté escrito con cuidado.

**20 ago · el MVP, y lo que encontró recorrerlo entero.** Dos días para enseñar SILLAR
funcionando. Nada de módulos nuevos: CORE + M01, que es lo que hay.

Lo que faltaba no era una pantalla, era **la costura entre pantallas**, y solo apareció al hacer
el camino seguido:

- **En la ficha pública, las presentaciones no se podían elegir.** Eran una lista de solo
  lectura, y el precio grande era el de la primera: tres importes distintos debajo y un número
  arriba que no se movía. La entrega 04E daba por hecho que «el precio grande sigue a la
  selección» y **no había selección**. Ahora son botones de radio de verdad —flechas, estado
  leído en voz alta y foco visible sin escribir ninguna de las tres cosas— y el importe la
  sigue.
- **Ninguna prueba lo cazaba, y ninguna estaba mal.** `tienda.spec.ts` afirmaba que el bloque se
  titula con lo que varía y que cada opción muestra su importe, que es lo que 04E pedía. Nadie
  había escrito «y se puede elegir una», porque nadie lo había intentado. **Un recorrido no es
  la suma de sus pantallas**: `e2e/tests/recorrido.spec.ts` existe para eso, y es la única
  prueba de la suite que vale por lo que enlaza y no por lo que aísla.

Y una decisión sobre los datos: **el catálogo de demostración no va en el seed del módulo.**
`database/modules/catalog/02_seed.sql` está vacío a propósito (SPEC §6.9) y tiene que seguir
estándolo — un producto de ejemplo dentro del seed acaba instalado en casa de un cliente. Va en
`scripts/demo/seed-demo.mjs`, que siembra **por API**: pasa por la validación, por el CSRF, por
la generación del slug y por la comprobación de contenido de las imágenes, así que además
verifica el camino en vez de esquivarlo. Las veinte imágenes **se generan en memoria**, que es
la misma regla que ya seguía el arnés: un binario commiteado por una demostración entra al
historial para siempre.

**20 ago · M01 Catálogo terminado.** Los diecisiete criterios del SPEC, cerrados con su prueba.
Es el primer módulo del árbol comercial que se cierra entero.

**M01 Catálogo queda terminado — se instala y se desinstala sin romper nada del resto del
sistema.**

Los tres que faltaban, y lo que costó cada uno:

- **La asociación de imágenes.** Faltaba la mitad contraria: que quitar la asociación **no**
  borre el archivo. `imagenes-asociadas.spec.ts` lo prueba con dos productos sobre la misma foto,
  que es la condición en que el defecto dolería — el segundo se quedaría sin imagen sin que nadie
  tocara nada suyo.
- **Los ejemplos de Swagger.** No había **ninguno**: 39 rutas, 16 cuerpos, cero ejemplos, y el
  generador rellenando cada campo con `"string"`. Swashbuckle **no lee `<example>` de un `record`
  posicional** —comprobado poniéndolo y viendo que seguía en cero—, así que hizo falta un filtro.
  Y una decisión: **el módulo declara datos (`ISchemaExamples`), Api construye el filtro.** Un
  módulo de dominio no tiene por qué conocer Swashbuckle, y si mañana se cambia de generador no
  se toca ningún módulo. Api los recoge por reflexión, sin nombrar a nadie, igual que ya hacía
  con los XML.
- **El repaso de móvil y teclado.** Encontró dos defectos reales que no eran de ninguna pantalla:
  **la portada pública no tenía `<main>`** —así que el enlace de salto apuntaba a un
  `#contenido` inexistente— y **`main` solo recibía `tabindex` cuando `RouteFocus` actuaba**, que
  a propósito no actúa en la carga inicial: el salto no funcionaba justamente la primera vez, que
  es cuando se usa. Ahora el `tabindex` está en el marcado.

**Y un hallazgo que no es de M01, anotado para que no se pierda:** visitar la tienda **sin
sesión** deja cuatro 401 en la consola. La aplicación pide `/admin/auth/me` y `/admin/auth/csrf`
al arrancar en cualquier ruta (`SessionProvider.tsx:45` y `:53`), los maneja a propósito con
`allowUnauthorized`, y no se ve nada roto. Nadie lo había visto porque **ninguna prueba visitaba
la tienda sin sesión**. Un visitante anónimo no debería provocar peticiones a `/api/admin/`, pero
quitarlas es tocar el arranque, que es de CORE.

Sobre el contrato: **`ICatalogService` sigue sin un solo consumidor real.** Mirado con ojos de
M02, no le falta nada para el mostrador ni para el inventario, y le faltan dos cosas para
contenido — el `slug`, que es lo único con lo que se enlaza, y la imagen. **No se han añadido**:
la regla del segundo caso sigue en pie y M02 va a ser el primer caso. Queda escrito en
`docs/modules/catalog/README.md` §2 para que se decida con él delante.

**21 ago · la puerta, su primer día.** `scripts/verificar.mjs` corrió seis veces y **falló cuatro**:

| Corrida | Qué la puso roja |
|---|---|
| 2 | El filtro de `homeSections`, roto a propósito para comprobar que la costura se afirma |
| 3 | Tres aserciones de `aa-vacios` que **no habrían pasado nunca sobre una tabla pintada** |
| 4 | Los cuatro 401 del visitante anónimo, en una prueba nueva |
| 5 | Los mismos 401, ya sin las válvulas que los descontaban |

**Una puerta que nunca se pone roja no está vigilando nada** — es la misma vacuidad de las
aserciones, un piso más arriba. Este registro queda escrito para el día que lleve dos semanas en
verde: entonces dirá si es que ya no hay fallos o si es que dejó de mirar.

**21 ago · la pared de sillares y la puerta de animaciones: no existen en este repositorio.**
Buscadas por nombre en `frontend/src`, `e2e/`, `docs/` y **en todo el historial**
(`git log -S "sillares"` no devuelve nada). No es que estén sin verificar: es que nunca entraron.
Vienen de otra conversación, igual que la doctrina de animaciones, que también hubo que escribir
desde cero cuando se pidió.

**Lo que sí existe y sí corre**: el proyecto `chromium-movimiento-reducido`, 9 pruebas sobre
`transversal.spec.ts`, en **cada** corrida de la puerta. Y afirma algo: quitando
`animation: none` de la regla global (`base.css:87`), se pone roja con el motivo escrito —«el
anillo sigue animándose con movimiento reducido: 0.7s»—. Restaurada y verde.

**2 sep · la reconciliación de `fase-a-b2b-m18` y `fx-eval`, y el conflicto que Git no marcó.**
Las dos ramas salieron del mismo commit (`82e39a6`) y trabajaron once días sin verse: una cerró
M04 Clientes, la otra arregló la portada, documentó M07 y metió M02 en el arnés. Git marcó tres
conflictos —la bitácora de M04 y los dos archivos de `e2e/setup/`— y los tres se resolvieron
conservando las dos intenciones, no eligiendo una rama.

**El que importaba no llevaba marcadores.** `fx-eval` adaptó dos pruebas para que, con M01
apagado, la portada se comprobara por la sección de M04 en vez de por el aviso «Todavía no hay
contenido publicado.». Es correcto. Pero se escribió contra la portada vieja, que decidía
contando módulos activos, y en `fase-a-b2b-m18` esa decisión pasó a tomarla el registro de
contribuciones (`homeContributions.tsx`): **el aviso sale si nadie declaró contenido, no si no
hay módulos**. `crmHome` estaba en `HOME_SECTIONS` sin declarar nada, así que al juntar las dos
ramas la portada habría pintado la sección de M04 **y encima el aviso de que no hay nada**. Dos
pruebas verdes, una portada que se contradice.

El arreglo es una línea —`useHomeContribution('con-contenido')` en `crmHome`, igual que
`catalogHome`— y el hallazgo es que **ninguna de las dos ramas estaba equivocada**: el defecto
nace de juntarlas. Un merge sin conflictos no significa que el resultado afirme algo cierto.

**Y el canario cantó, que es para lo que estaba.** `contenido.spec.ts` apaga M01 para llegar a
la portada vacía, porque `catalogHome` pinta siempre y la tapaba. Con M04 —que también pinta
siempre— el caso volvía a ser inalcanzable. **No se rebajó la afirmación: se apagan dos
módulos.** Cambiarla por «se ve la sección de M04» habría dejado sin cubrir el agujero que ese
archivo existe para vigilar, y la prueba habría seguido verde diciendo cada vez menos.

**Y la primera puerta se puso roja por el arnés, no por la reconciliación.** Con tres módulos
activos en vez de dos, el reinicio que provoca activar el último ya no cabía en los cuatro
segundos de reintento del login, y la primera prueba de la suite se comía el 500 del proxy de
Vite. `global-setup` declaraba «entorno listo» inmediatamente después de activar el módulo, sin
esperar a que el host volviera. **Se arregló esperando de verdad —`waitApiReady()` tras la última
activación— y no ampliando los reintentos de `auth.ts`**, que habría dejado a cada prueba
absorbiendo el arranque del arnés y la carrera intacta para el día que M03 sea el cuarto módulo.

**Y la primera versión de ese arreglo no servía, lo que enseñó dónde iba de verdad.** Se añadió
un `waitApiReady()` en `global-setup` sin mirar que `activateModule()` **ya lo llamaba**: la
segunda puerta falló exactamente igual, misma prueba y misma línea. El defecto no era que
faltara la espera, era que `waitApiReady()` **no distingue el proceso viejo del nuevo** —da por
buena la API en cuanto un `fetch` no lanza, y el host anterior sigue aceptando conexiones
mientras Docker no lo tumba—. Lo mismo que `global-setup` ya advertía sobre `/api/setup/status`,
tres líneas más arriba de donde se puso el parche.

La espera ahora **le pregunta a Docker qué ejecución está corriendo**, antes y después de
activar: `<container-id>:<State.StartedAt>` (`docker.ts`). Y vive dentro de `activateModule()`,
que es quien promete devolver el control con el host nuevo arriba, así que M03 la hereda sin
tener que acordarse de pedirla.

**Comprobado por separado antes de gastar otra puerta**, y la medición cambió el diseño: el
identificador del contenedor es **el mismo** antes y después —Docker reinicia el contenedor, no
lo recrea—, así que una identidad basada solo en él no habría detectado nada. Lo que cambia es
la marca de arranque, y entre una y otra pasaron **12,3 segundos**: el triple de los cuatro que
`auth.ts` reintentaba.

---

### El cajón que se reabría solo (pendiente 12, cerrado el 3 sep 2026)

Llevaba abierto desde el 20 de agosto con un disparador explícito —**la tercera aparición**—
porque dos veces no bastaban para arreglar una carrera que no se sabía reproducir. La tercera
salió en la puerta de la reconciliación, y con ella la causa entera.

**Lo que se veía.** Tras asociar una imagen a un producto y pulsar «Guardar cambios», el cajón
seguía abierto. El guardado **sí ocurría** y el aviso de éxito salía, así que el síntoma no
apuntaba al guardado: apuntaba a que el cajón no se cerraba. Intermitente, una de cada dos o
tres vueltas de la suite entera, nunca a voluntad.

**Lo que pasaba.** Asociar una imagen recarga la ficha con el cajón abierto, y esa recarga es un
`GET` que puede seguir en vuelo cuando el usuario guarda. La secuencia:

```
ImageList.add()  → onChanged()  → onSaved('')  → abrirFicha(id)  → GET en vuelo
                                    «Guardar cambios» → PUT → cerrar → setEditing(null)
                                                              ← llega el GET → setEditing(product)
```

El guardado cerraba, y la recarga vieja **volvía a abrir**. No es que el cierre fallara: es que
alguien escribía después.

**Por qué no se veía leyendo.** `ProductsPage` ya distinguía las dos ramas de `onSaved` y ambas
eran correctas por separado. Lo que no existía era el orden entre ellas.

**El arreglo.** Cada carga de la ficha se numera al empezar y solo la más reciente puede escribir
`editing`; las rutas que cierran el cajón para siempre —`onClose` y el guardado— invalidan lo que
esté en vuelo **antes** de cerrar. El contador es un `ref` y no un estado a propósito:
**comprobar `editing !== null` dentro de la promesa no habría servido**, porque esa closure ve el
`editing` del render en que se creó, que es justamente el viejo.

Lo que **no** cambió: asociar o quitar una imagen se sigue guardando en el acto, el cajón sigue
abierto y la ficha se sigue recargando. Lo único que desaparece es que una recarga vieja gane.

**La prueba provoca la carrera, no la espera.** `e2e/tests/imagenes-asociadas.spec.ts` retiene la
recarga con `page.route()` hasta después de que el guardado haya cerrado, y entonces la suelta.
Se comprobó que **falla contra el código anterior** —en esa aserción y solo en esa, con la
asociación, el guardado, el aviso y el cierre ya pasados— y que pasa tres veces seguidas con el
arreglo, junto a tres vueltas del `recorrido` completo.

**El hábito que deja.** El `waitForLoadState('networkidle')` que se había puesto en
`recorrido.spec.ts` quitaba la carrera **de la prueba** y dejaba intacta la del producto; su
propio comentario lo decía por escrito. Una espera añadida a una prueba para que deje de fallar
es una hipótesis sin verificar, y sobrevive hasta que alguien la lee en voz alta.

---

### La portada que prometía un catálogo vacío (pendiente 1, cerrado el 3 sep 2026)

**El síntoma.** Con M01 activo y cero productos públicos, la portada decía «Nuestra tienda —
Mira todo lo que tenemos publicado» y enlazaba al catálogo. El visitante llegaba a una lista
vacía. Y había un segundo daño, menos visible: esa sección declaraba `'con-contenido'` pasara lo
que pasara, así que **la portada no podía llegar nunca a su estado vacío** mientras M01
estuviera instalado.

**La causa.** `CatalogHomeSection` no consultaba nada. Era un `EmptyState` fijo con un
`useHomeContribution('con-contenido')` fijo debajo. Una sección que no pregunta no puede
responder.

**Por qué M02 lo volvió observable pero no lo creó.** Mientras hubo **un solo módulo publicable**
y ese módulo pintaba pasara lo que pasara, el caso «activo y sin publicar» era inalcanzable: no
existía una portada en la que M01 estuviera y no aportara. M02 trajo cuatro bloques que sí
dependen de datos, y con ellos la pregunta «¿y si nadie aporta?» — que es la que destapó que uno
de los aportes era una afirmación sin comprobar. El defecto llevaba ahí desde que se escribió la
sección; lo que faltaba era un segundo módulo que hiciera visible la diferencia entre *poder*
aportar y *aportar*.

**La solución.** La sección pregunta al **mismo endpoint público que usa `/catalogo`**
(`publicCatalog.products`), con `pageSize: 1`: `totalItems` dice si existe alguno sin traerse el
catálogo a la portada. Ni endpoint nuevo, ni servicio administrativo en la web pública. Y declara
lo que pinta:

| Estado | Declara | Pinta |
|---|---|---|
| Cargando | `'cargando'` | nada |
| Listo, sin productos | `'vacio'` | nada |
| Listo, con productos | `'con-contenido'` | la invitación |
| Error | `'con-contenido'` | la invitación |

**El estado de carga no necesitó ampliar ningún contrato.** `EstadoAporte` ya tenía `'cargando'`
y `useHomeState()` no afirma que la portada esté vacía mientras alguien siga esperando: el aviso
no puede parpadear. Es exactamente el agujero para el que se diseñó ese tercer valor, usado ahora
por segunda vez.

**El error cuenta como contenido**, por la regla que M02 ya había fijado: lo que se declara tiene
que coincidir con lo que se pinta. Si la consulta falla no sabemos si hay catálogo —lo normal es
que sí—, la sección se sigue pintando, y decir «todavía no hay contenido publicado» porque no
pudimos *preguntar* sería una segunda explicación del mismo hueco, con la falsa debajo.

**El armazón no se enteró.** `PublicSite` sigue componiendo contribuciones sin saber que existe
un módulo llamado catálogo. Quien sabe si tiene algo que aportar es M01, que es donde estaba el
dato.

**Las pruebas.** Los dos casos vacíos viven en `e2e/tests/aa-vacios.spec.ts`, que es el único
momento de la suite en que el catálogo está de verdad vacío —afirmarlo después de que alguien
publique un producto no lo comprueba, lo hace imposible—: que la portada no invita a un catálogo
que no existe, y que **con M01 activo** llega a su estado vacío cuando nadie más aporta. Esa
segunda es la única que cazaría un `catalogHome` que declarase contenido sin pintarlo: el canario
de `contenido.spec.ts` no puede, porque apaga el módulo y entonces la sección ni se monta. El
caso positivo está en `tienda.spec.ts`, que publica productos.

**Lo que no se tocó, y por qué.** `crmHome` también declara `'con-contenido'` fijo, y está bien:
lo que promete —«entra o crea una cuenta»— es cierto siempre, sin listado detrás que pueda venir
vacío. La diferencia es esa, no el patrón.

---

### La auditoría dejó de enseñar identificadores (pendiente 10, cerrado el 3 sep 2026)

**El problema.** La columna «Entidad» pintaba `entityType · entityId` en crudo, y desde la ADR-018
el identificador de un medio o de una sesión es un `uuid`. Como **cada acceso** deja una entrada
con el `uuid` de su sesión, la pantalla estaba llena de `01a016da-5b2e-722b-…`, contra la regla de
que los identificadores nunca se muestran al usuario. Y el filtro «Usuario» pedía un número, con
la ayuda «Su identificador numérico»: para buscar lo que había hecho alguien había que averiguar
antes su `adminUserId`. Un dato interno convertido en requisito para trabajar.

**La decisión de producto.** No se crea una excepción a la regla. Lo que se separa son dos cosas
que se estaban confundiendo: **presentar** es poner un identificador delante de quien no lo pidió;
**responder** es dárselo a quien despliega la fila que está investigando. La regla prohíbe lo
primero. La tabla no presenta ninguno; el detalle responde con el identificador entero, sin
acortar ni transformar. En la base, en la entrada y en el API no cambia nada.

**Y había una segunda fuga, que solo apareció al tapar la primera.** `MediaService` escribía
«Archivo subido para el módulo 'catalog': 019fff83-….png (image/png)». Ese nombre no es el que la
persona subió: es el identificador generado más la extensión (`MediaStorage.cs:56`), porque la
clave de un medio **es** el nombre del archivo. Así que arreglar la columna «Entidad» habría
dejado el mismo `uuid` a la vista por la columna «Resumen», y la prueba transversal habría seguido
en rojo señalando un sitio distinto del que se acababa de arreglar.

**Es la lección, más que el arreglo.** El defecto tenía dos puertas y el `test.fail` que lo
documentaba solo nombraba una. Mientras la prueba estuvo marcada, la segunda no podía descubrirla
nadie: una prueba que se sabe roja no informa de por qué está roja. Se buscaron todos los
resúmenes del backend que interpolan un identificador —evidencia conservada antes y después del
cambio— y `MediaService` era el único con un `uuid`.

**Traducción de tipos, y su honestidad.** `entityType` se traduce en el frontend de la pantalla,
con las palabras **que el panel ya usa**: `social_link` es «Red social» porque el menú dice «Redes
sociales», y `media_asset` es «Archivo» porque la pantalla se llama «Archivos». Inventar un
segundo vocabulario obligaría a traducir dos veces al leer. Un tipo desconocido se muestra **con
su código técnico tal cual**: ni «Desconocido», ni una traducción inventada. Lo feo y cierto avisa
de que falta algo; lo bonito y falso hace que nadie venga a arreglarlo.

**El mapa nació ya pasado de su umbral, y está medido.** Se inventariaron los tipos que hoy se
escriben de verdad: **20**. El criterio era «más de un puñado y la etiqueta pertenece a la
escritura». Veinte no es un puñado. No se movió porque implica tocar `Sillar.Core.Contracts`, una
costura compartida que no cabía aquí — pero se registró como **disparador cumplido**, no como
previsión futura (`PENDIENTES.md` §17).

**El filtro.** Un `<select>` con «nombre — correo», y `(inactivo)` para los dados de baja.
**Vienen todos**, y tiene que ser así: `AdminUserService.ListAsync` no filtra por `IsActive`, y lo
que alguien hizo antes de que le dieran de baja **sigue en el registro** — es justo lo que se va a
buscar. Si la lista falla, el desplegable se queda con «Todos»: no se vuelve al campo numérico,
porque un fallo al cargar una ayuda no es motivo para pedirle a nadie que se sepa un
identificador. El `adminUserId` sigue viajando en la consulta; lo que desaparece es la obligación
de conocerlo.

**Sin tocar `Table`.** `Column.render` ya devuelve `ReactNode`, así que el `<details>` cabe dentro
de la celda. Extender la costura compartida por una columna habría costado dos gates y no habría
comprado nada. `<details>` y no un botón propio: trae plegado, foco y teclado del navegador, y su
contenido plegado **no está en el texto renderizado** — la regla se cumple de verdad, no ocultando
con CSS.

**Por qué no se tocó el contrato.** `AuditEntry.entityId` y `AuditQuery.adminUserId` siguen igual,
el API igual, la base igual, sin migración y sin endpoint nuevo. Lo único que cambió del backend
es el texto de un resumen, y solo porque ese texto era otra vía de la misma fuga.

**Las pruebas.** `transversal.spec.ts` perdió su `test.fail` y afirma las dos mitades juntas:
ningún `uuid` en el texto de **toda la pantalla** —no solo de la columna—, la etiqueta legible en
«Entidad», y luego el identificador exacto al desplegar esa fila y su desaparición al replegarla.
Por separado cada mitad tiene una forma barata y falsa de pasar: esconder el dato del todo cumple
la primera, y no arreglar nada cumple la segunda. `medios.spec.ts` afirma que la entrada se sigue
registrando, que `entityId` sigue completo, que el resumen ya no lleva el identificador y que
sigue diciendo módulo y tipo. `auditoria.spec.ts` cubre el filtro, creando y dando de baja a su
propio administrador para no depender del orden de las specs.

**Y había una tercera puerta, encontrada auditando antes del gate.** `ContactMessageService`
escribía «Baja del mensaje de contacto **#42**.». No es un `uuid`: es la clave primaria entera de
la fila, repetida dentro del texto que se lee.

Que fuera un entero es justo lo que la hacía peligrosa. La regla de producto no habla de `uuid`,
habla de **identificadores internos**, y un `#42` es tan interno como un `019fff83-…` — solo que
**invisible para la prueba que vigila**: `transversal.spec.ts` busca la forma de un `uuid`, y un
número le pasa por delante sin que salte nada.

**Y no se puede arreglar ampliando la regex.** «Cualquier número» daría falsos positivos con
fechas, cantidades, precios y teléfonos, que son números legítimos y frecuentes en estas
pantallas. Convertir una heurística en definición de producto acabaría o con una prueba que grita
por todo, o —peor— con la regla recortada a lo que la regex sabe reconocer. Así que quedan
repartidas:

- **La regla de producto cubre todos los identificadores internos**, del tipo que sean.
- **La prueba transversal cubre la familia `uuid`**, que es la que puede reconocer sin
  ambigüedad, y no pretende reconocer todas las claves primarias posibles.
- **Cada productor con identificadores numéricos necesita su propia prueba semántica** cuando se
  detecta. La de éste vive en `crm-contact.spec.ts`, sobre el flujo de baja que ya existía:
  la entrada se sigue escribiendo, `entityId` sigue siendo el correcto, el resumen ya no lo
  contiene y sigue diciendo qué pasó.

La fila sigue identificándose por `EntityType` y `EntityId` y se consulta desplegando el detalle,
igual que en el caso de los medios. **Esto no cierra el pendiente §16**: aquel pide que el resumen
nombre la fila —«Baja del mensaje de Ana Quispe»—, y esto solo quita un identificador que no
debería haber estado. Direcciones distintas.


**5 sep · el sellado de replicación se extrae, y se extrae antes de tiempo a propósito.**
`StampReplicationColumns` estaba copiado **tres veces** —`CoreDbContext.cs`,
`CatalogDbContext.cs`, `CrmDbContext.cs`— con los cuerpos idénticos salvo el nombre del campo
inyectado (`clock` / `_clock`). El pendiente §3 le había puesto disparador: «la cuarta copia, **o**
la primera vez que dos copias discrepen». **Ninguna de las dos mitades se había cumplido**, y aun
así se extrae.

**Esto es un adelanto explícito, no un disparador cumplido**, y conviene que quede escrito con su
motivo porque el motivo es lo único que lo justifica: aquel disparador se escribió cuando un solo
equipo escribía las tres copias. Con dos frentes en paralelo la divergencia pasa de eventual a
probable —dos equipos en dos `DbContext` no se ven— y a la vez la extracción se vuelve imposible
de programar, porque toca `Sillar.Shared`, CORE y Catalog a la vez. El día que el disparador
saltara, ya no habría hueco para arreglarlo. Es el mismo patrón de los tres casos de los que este
proyecto se salvó por poco: baratos el día antes, imposibles el día después.

**Y al ir a extraerlo apareció que la divergencia ya había empezado.** El §3 hablaba de tres
copias del sellado, y son tres; pero del **mapeo** hay dos copias iguales —`Catalog` y `Crm`— y
una tercera de otra forma: CORE no tenía `MapReplication`, sino dos columnas a mano en
`MediaAssetConfiguration` y las otras dos delegadas en `AsCreatedAt`/`AsUpdatedAt`. El resultado
era el mismo, así que no rompía nada y por eso nadie lo vio. Discrepar en la forma es el paso
anterior a discrepar en el fondo.

**Dónde vive ahora, que no es donde se dijo.** No en `Sillar.Shared`. Ese proyecto declara en su
propio `.csproj` que «aquí no entra lógica de negocio ni acceso a datos» y no referencia EF Core;
meterlo allí obligaría a añadírselo, y con él lo heredarían los cinco proyectos que hoy lo
referencian sin tenerlo —entre ellos los tres `*.Contracts`, que son justo lo que un módulo puede
referenciar de otro—. EF Core acabaría cruzando el grafo entero de módulos por una utilidad de
cuatro columnas. Tampoco cabía en `Sillar.Core`: un módulo nunca referencia el `Data` de otro
(regla 3). Así que hay un proyecto nuevo, **`Sillar.Shared.Data`**, para infraestructura de
persistencia que es de la plataforma y no de ningún módulo.

**Comprobado que no cambia el esquema**, que es lo único que podía convertir un refactor en una
migración: `dotnet ef migrations has-pending-model-changes` responde «No changes have been made to
the model since the last migration» en los tres contextos.

**Y el sellado tiene por fin prueba propia.** De las tres copias, solo una estaba cubierta —la de
CRM, y por una prueba que toca la base—. Ahora hay cinco pruebas de lógica en
`Sillar.Shared.Data.Tests` que no abren ninguna conexión: el alta pone nodo, versión 1 y las dos
fechas; la modificación sube la versión y **no** reescribe origen ni fecha de alta; y ni una fila
sin cambios ni una borrada suben nada.

---

### 5 sep 2026 · Registros de superficie: comprobación estructural

Tras revisar el retoque del pie se comprobó, **sin convertirlo en una prueba**,
la colocación de las dos fábricas de estado de superficie. Dos `grep` sobre
`homeState.tsx` y `footerState.tsx` muestran exactamente dos llamadas a
`crearRegistroDeSuperficie()`: `const portada` y `const pie`, ambas a nivel de
módulo. Un segundo `grep` muestra que esos dos registros son los que alimentan
las exportaciones `AportesDePortada` / `useAporteDePortada` / `useHomeState` y
`AportesDeFooter` / `useAporteDeFooter` / `useFooterState`.

**Esto es una comprobación, no una prueba de comportamiento.** En esta forma el
error temido —crear el registro dentro de un render y luego exportar sus hooks—
no es representable: las exportaciones salen del ámbito del módulo. No se añade
Vitest ni un segundo runner. El disparador para decidir una infraestructura
unitaria de frontend será el primer comportamiento de frontend que no pueda
alcanzarse y observarse desde el navegador.

La regresión observable se coloca donde estaba el defecto real: `PublicLayout`.
La prueba E2E navega dentro de la SPA entre `/`, `/catalogo` y `/`, mantiene el
pie con contenido y cuenta las cargas de `/api/cms/social-links`. El arnés usa
Vite en desarrollo y la aplicación usa `StrictMode`, por lo que el doble ciclo
inicial de Effects puede producir más de una carga antes de navegar. Por eso la
prueba guarda esa cifra como línea base y exige **delta cero** durante los
cambios de ruta: lo que vigila es que cambiar de hijo no remonte al
contribuyente. **No** afirma que no haya rerenders, no fija cuántos Effects
ejecuta el entorno y no pretende probar la construcción interna del registro.

---

### 5 sep 2026 · Dos frentes, dieciséis segundos, y una escopeta apuntando al de al lado

**Incidente de coordinación, no de ejecución.** Los dos frentes recibieron a la vez el encargo
de traer `main` y relanzar. El aviso que se dio fue sobre el conflicto previsible en
`docs/BITACORA.md`; el que costó una corrida entera fue otro, y no se vio venir.

**La secuencia, leída del reloj:**

```
17:24:56  arranca la puerta del frente A
17:25:13  arranca el Vite del frente B en 55173
17:25:16  se crea sillar_e2e_db          (frente B)
17:27:20  se crea sillar_e2e_api         (frente B)
~17:32    la etapa 6 de A pide el 55173, lo encuentra ocupado y aborta
```

**Lo que se vio** fue `http://localhost:55173 is already used`: la corrida de A perdida, la de
B intacta. **Lo que no llegó a pasar por dieciséis segundos** es lo que importa: Playwright
arranca su `webServer` antes del `globalSetup`, así que A murió en el puerto **sin llegar a
tocar docker**. Si el orden hubiera sido el contrario, el `composeDown -v` de A —incondicional
hasta ese día— habría destruido el stack de B a mitad de suite, contenedores y volumen, y la
corrida de B habría muerto con un fallo que no se parece en nada a su causa.

**Tres cosas salieron de ahí, y solo una es el arreglo:**

1. **La guarda.** `composeDown()` mira de quién es el stack antes de destruirlo, por la
   etiqueta que docker compose ya pone en cada contenedor. No hizo falta inventar un marcador.
2. **Dónde iba la guarda.** La primera versión estaba en `global-setup` y **no servía**:
   `globalTeardown` se ejecuta igual cuando `globalSetup` lanza —medido, no supuesto— y
   remataba el trabajo un segundo más tarde. La guarda va en la operación destructiva, no en
   uno de sus llamadores. Se descubrió provocándola, que es la única razón por la que se
   descubrió.
3. **El defecto de fondo, que sigue abierto.** La identidad E2E de cada worktree vive **sin
   commitear a propósito**, para que no viaje a `main` — y por eso se pierde sola con cualquier
   `checkout`, `stash` o limpieza. `ENTORNO.md` §5 describía ese mecanismo con precisión y aun
   así se quedó falso: afirmaba que una worktree tenía identidad propia, que la tuvo y la
   perdió. **El documento caducó por lo que el documento describe.** Queda propuesto como
   pendiente 20; la guarda mitiga la consecuencia, no el defecto.

**Y una que no es de máquinas.** El aviso previo iba al fichero compartido que se veía venir.
El daño estaba en el recurso compartido que no se nombró: los puertos. Dos frentes en la misma
máquina comparten más de lo que comparte su código, y el inventario de lo que comparten no
existe en ninguna parte.

---

### 9 sep 2026 · El turno lo da la máquina, y el verde que llegó a `main`

El problema de concurrencia deja de ser un pendiente. No se cerró porque existiera una
rama que prometiera arreglarlo: se cerró cuando el mecanismo llegó a `main` después de
una puerta canónica completa.

La evidencia tiene tres piezas. El 5 de septiembre hubo una primera observación concurrente
mala, con dos puertas arrancadas con dieciséis segundos de diferencia y 46 falsos fallos.
El 8/9 de septiembre se repitió la medición sobre el mismo commit `75f9316`, con identidad
e2e derivada y separada: **las dos corridas concurrentes terminaron rojas**. Después hubo
un único control serial sobre ese mismo commit y pasó 6/6.

Ese control es `n=1`: no demuestra que lo serial siempre sea verde. Sí demuestra que el
segundo rojo concurrente no estaba obligado por el árbol probado.

La decisión es deliberadamente más pequeña que una teoría de hardware: **en esta máquina
la señal de gates simultáneos no es fiable, así que la puerta se serializa**. El cerrojo
común da el turno. Para futuras mediciones existe
`SILLAR_VERIFY_PERMITIR_CONCURRENCIA`, cuyo valor es el motivo obligatorio.

El preflight quedó además fail-safe: una enumeración inesperadamente vacía, un fichero que
no se puede leer o una provocación rota hacen roja la puerta en vez de hacer desaparecer
la comprobación.

**Verde que autorizó la integración.** El 9 de septiembre de 2026 a las 11:21 (-05:00),
`a8a307e` pasó la puerta canónica real: tipos frontend, tipos e2e, build backend,
migraciones sobre base efímera, pruebas backend y suite e2e —**6/6**—, con
`systemd-wrapper=0`, `verificar.mjs=0`, sin bypass de concurrencia y sin stack e2e
residual. Ese mismo commit entró a `main` por fast-forward.

Desde aquí cada integración registra commit, fecha y resultado. No se repite el gate
únicamente porque el mismo árbol cambió de nombre de rama.

**La identidad dejó de ser pendiente.** La worktree deriva proyecto, bases y puertos;
el antiguo §20 se disuelve: ya no existe una identidad crítica que dependa de recordar
cambios locales.

**Limpieza C/D/F.**

- §14 ya vive en `ANTES-DE-EMPEZAR-UN-MODULO.md` §1;
- §16 ya vive allí en §5, incluida la regla de **no hacer barrido**;
- las seis bibliotecas descartadas ya viven en §6 y no son pendientes;
- §11 se disuelve como contenedor heredado;
- las filas cerradas de §13 salen de la lista;
- `BUILD_CONFIGURATION` se cierra: `backend/Dockerfile:30` usa
  `ARG BUILD_CONFIGURATION=Release` y `docker-compose.yml:60` usa
  `${BUILD_CONFIGURATION:-Release}`; Debug solo aparece si se fija explícitamente;
- `MultipleCollectionIncludeWarning` se **descarta**, no se aplaza: la medición dejó una
  cota realista de 6 presentaciones × 3 categorías = 18 filas frente a 9, con los datos
  actuales en 3 y `Take(50)` acotando el conjunto. Solo se reabre si esa cota deja de
  describir el caso real;
- panel, Swagger y `:focus-visible` se revisan juntos por JP antes de cerrar Fase 1;
- Bsale se pregunta en la misma visita al mostrador que decide M05a;
- `docs/BITACORA-SESION-2026-08-14.md` se retira porque lo durable ya está en los
  documentos vigentes.

El pendiente `42P01` **permanece abierto**. Existe una rama que lo arregla, pero una rama
no resuelve un pendiente: se cerrará cuando el arreglo esté en `main` y haya pasado la
prueba contra una base realmente vacía.

---

### 9 sep 2026 · El sellado de replicación entra a `main`

El pendiente §3 se cierra por efecto, no por existencia de una rama. La rama
`refactor/sellado-replicacion` incorporó el `main` vigente y su commit final
`0c45aca224f4685bd1ff0c0cd3ac139db3c49438` fue verificado antes de entrar.

El cambio extrae las dos mitades de la regla compartida: el sellado vive en
`Sillar.Shared.Data/Replication/ReplicationStamping.cs` y el mapeo en
`ReplicationMapping.cs`. CORE, Catalog y CRM consumen esas piezas sin introducir
migraciones nuevas. La comprobación de modelo respondió **sin cambios pendientes**
en los tres contextos.

La verificación focal independiente pasó **11/11, 0 omitidas**. Antes, las pruebas
se habían falsificado deliberadamente rompiendo incremento de versión, conservación
del origen y tres propiedades del mapeo; cada rotura produjo el rojo esperado y,
tras restaurar, las 11 volvieron a verde.

La puerta canónica completa sobre `0c45aca` pasó:

- tipos del frontend;
- tipos del arnés e2e;
- compilación del backend;
- migraciones sobre base efímera;
- pruebas del backend;
- suite e2e.

Resultado: **6/6**, `systemd-wrapper=0`, `verificar.mjs=0`, sin bypass de
concurrencia, sin procesos residuales y sin stack e2e restante.

Integración: fast-forward de `main`
`8d075bfaaa7ee55422d482801c50df9624e3a25e` →
`0c45aca224f4685bd1ff0c0cd3ac139db3c49438`.

No entró el arreglo de base vacía ni otro alcance de #2. Tampoco entró ningún
`.env`: la identidad local usada para la verificación quedó fuera del commit.

Con esto, **§3 deja de ser pendiente**. La entrada histórica del 5 de septiembre
que explica por qué se adelantó la extracción se conserva: una cosa registra la
decisión y su origen; ésta registra que el trabajo ya llegó a `main` y pasó su
puerta.

---

### 10 sep 2026 · Una tabla ausente no demuestra que falten migraciones

El pendiente de arranque contra una base vacía se cerró cuando el arreglo dejó de ser una rama y llegó a `main`.

La distinción que faltaba era pequeña pero operativamente importante: PostgreSQL `42P01` demuestra que una relación no existe **en la base a la que la aplicación se conectó**; no demuestra por sí solo que falten migraciones. La misma señal aparece si `ConnectionStrings__Default` apunta a otra base.

La lectura de host, puerto y base que ya usaba el arranque por el pendiente §9 se extrajo a `Sillar.Shared/Configuration/DestinoDeConexion.cs`. `ModuleBootstrapper` y el diagnóstico de instalación consumen ahora la misma lógica; solo se conservan host, puerto y base, nunca la contraseña ni la cadena completa.

Cuando `core.installation` no existe, el diagnóstico del `POST /api/setup/` identifica la tabla esperada y el destino real de la conexión, explica las dos causas posibles —migraciones ausentes o conexión a otra base— y ordena **comprobar primero la conexión**. El comando `dotnet ef database update` aparece únicamente después de esa advertencia.

La detección continúa cerrada sobre `PostgresErrorCodes.UndefinedTable`; una `UndefinedColumn` y cualquier otro error PostgreSQL no se convierten en `MigrationsPending`.

**Verificación que autorizó la integración.** Sobre `2d22ecf221f9fc8439007489e799295cb0a0a7cf`:

- focal de base vacía: **8/8**, 0 fallos, 0 omitidas;
- proyecto `Sillar.Core.Tests`: **148/148**, 0 fallos, 0 omitidas;
- puerta canónica: **6/6**;
- `systemd-inhibit=0`;
- `verificar.mjs=0`;
- sin bypass de concurrencia;
- sin procesos, stack e2e ni bases temporales residuales.

Integración: fast-forward de `main`
`d409c0eb02fb5e9db6036d8ee4f6ffea2f7e347a` →
`2d22ecf221f9fc8439007489e799295cb0a0a7cf`.

Con eso, **arranque con base vacía deja de ser pendiente**.

---

### 10 sep 2026 · El vocabulario de auditoría vuelve a tener dueño

El vocabulario legible de auditoría dejó de vivir dentro de `AuditPage.tsx`. La propiedad quedó distribuida en **cuatro contribuciones frontend**:

- CORE: 7 asociaciones;
- M01 catálogo: 5;
- M02 CMS: 5;
- M04 CRM: 3.

`product_item → Presentación` pertenece a M01. Con los cuatro módulos activos el resultado conserva exactamente las veinte asociaciones anteriores; el SHA-256 canónico antes y después es
`f660a26fd16ccfee327d7157af173ca3f3f9bc64b2a4b48473834bd6f8b7714a`.

Un módulo desactivado deja de aportar su vocabulario y las filas históricas correspondientes muestran el código técnico. Un `entityType` desconocido hace lo mismo. Los duplicados, incluso dentro de una sola contribución, se conservan como declaraciones individuales durante la composición, no tienen ganador silencioso y la clave conflictiva se omite. En desarrollo el conflicto se hace visible; en producción no rompe la pantalla.

La cobertura quedó convertida en barrera permanente. `frontend/package.json` expone `test:audit-vocabulary` y `scripts/verificar.mjs` la ejecuta dentro de `[1/6]` **antes** del `typecheck`; una regresión en el vocabulario deja roja la primera etapa y corta antes de compilar los tipos.

Después de integrar el nuevo `main` del arreglo `42P01`, el candidato final fue
`576fc7f3e843c0ce061ae72d030a8ce0781f3cd0`. El merge tuvo como padres la costura verificada de §17 y `2d22ecf`, sin conflictos ni resolución manual.

**Verificación que autorizó la integración.**

- `test:audit-vocabulary`: **14/14**;
- `typecheck` frontend: código 0;
- build frontend: código 0, 178 módulos;
- puerta canónica: **6/6**;
- `verificar.mjs=0`;
- `systemd-inhibit=0`;
- sin bypass de concurrencia;
- árbol limpio y sin procesos, cerrojo, stack e2e ni bases temporales residuales.

Integración: fast-forward de `main`
`2d22ecf221f9fc8439007489e799295cb0a0a7cf` →
`576fc7f3e843c0ce061ae72d030a8ce0781f3cd0`.

Con esta entrada también se satisface el antiguo §19: **el verde que autorizó cada movimiento reciente de `main` ya está registrado**.

### 19 sep 2026 · El contacto del negocio se enseña, y la puerta se queda con la barrera que ya estaba escrita

Cinco commits cierran la Fase 1 por el lado del producto público y de la puerta. Se registran
juntos porque son el tramo que va del último verde anotado —`576fc7f3e843c0ce061ae72d030a8ce0781f3cd0`—
al canon con el que se cierra: `294bb7944252f0b52d5c1873e54c76b16bb3157d`.

| SHA | Qué cierra |
|---|---|
| `5cf1dea87a4dc0250e49e7fe424d08ffc9f9e6f9` | **H29 · navegación estrecha.** En ancho estrecho el armazón del panel deja la barra lateral por una topbar compacta y agrupa los destinos en grupos plegables; en escritorio no cambia nada (`frontend/src/layout/AdminShell.tsx:16`) |
| `b45c3ecd277ace6b6985796457ad53f19f86c698` | Las pruebas de teclado y móvil se adaptan a esa navegación, en vez de quedarse describiendo la anterior |
| `9b4e45cb4bcece8685e39143cb0c4385fb9bdb2a` | **`test:frontend-hygiene` entra en la puerta**, dentro de `[1/6]` y antes del `typecheck` (`scripts/verificar.mjs:2035`) |
| `f2188376338b1f33c7b03e105ffdb59464a99c4a` | **H05 · coherencia de contraseña.** Un preflight rechaza un `.env.example` donde `POSTGRES_PASSWORD` y el `Password=` de `ConnectionStrings__Default` no coincidan (`scripts/coherencia-env.mjs:70-83`, enganchado en `scripts/verificar.mjs:2170`) |
| `294bb7944252f0b52d5c1873e54c76b16bb3157d` | **§18 · el contacto público de CORE se publica**, en el pie y en `/contacto` |

**La higiene del frontend llevaba diez días escrita y no la ejecutaba nadie.** Existía desde el 9
de septiembre y no había script `test`, ninguna etapa la invocaba, y `tsconfig.app.json` solo
incluye `src`, así que tampoco se le comprobaban los tipos: pasaba cuando alguien se acordaba.
Es la definición exacta de **una barrera escrita y no puesta**, que es la §4 otra vez y por
tercera vez: no calla por romperse, calla por no haberse conectado. Ahora una regresión de
presentación deja roja la primera etapa antes de compilar los tipos del frontend
(`frontend/package.json:16`).

**§18 — lo que se publica y lo que no.** CORE es la fuente principal del contacto público, y lo
aporta al pie como contribución de módulo, no como código de la plataforma
(`frontend/src/modules/core/coreFooter.tsx:10-30`). Se enseñan **WhatsApp, teléfono, correo,
horario, dirección, referencia y mapa**, en ese orden, con un único componente compartido por el
pie y por `/contacto` (`frontend/src/platform/PublicContactDetails.tsx`).

Tres reglas, y las tres tienen la misma forma — *no publicar lo que no se sabe*:

- **`whatsapp_number` de CORE es la autoridad.** Si está configurado, el enlace de WhatsApp
  heredado de `cms.social_links` deja de publicarse (`frontend/src/modules/cms/cmsFooter.tsx:69-76`).
  No compite: desaparece. Dos destinos publicados que pueden discrepar no son redundancia, son un
  número equivocado esperando su turno.
- **WhatsApp aparece dos veces y son dos cosas distintas**: un botón que nombra la acción
  —«Escribir por WhatsApp» en `/contacto`— y un dato de contacto junto al teléfono. Es lo que
  pedía el punto 2 de la 18: lleva a escribir, no a visitar.
- **Un valor vacío o `PENDIENTE_DEFINIR` no se publica**, y si no queda ninguno la sección entera
  no se pinta (`frontend/src/platform/publicContact.ts:16-24` y `:52-62`). Un dato de contacto a
  medias es peor que ninguno: el vacío se nota, el marcador de plantilla se lee como si fuera el
  dato.

**Verificación que autorizó la integración**, según el registro de Integración: focal
`e2e/tests/public-contact.spec.ts` **2/2** —una prueba para lo que se publica y la precedencia
sobre el CMS (`:47`), otra para que los pendientes y los vacíos no se publiquen (`:130`)— y
**puerta canónica 6/6** antes de mover `main`. H29 y H05 entraron verificados por sus propios
frentes.

**Dos decisiones de JP del 20 de septiembre**, que cierran pendientes sin escribir código:

- **El selector de categorías N:M se aprueba tal cual está.** Hace lo que la 18 pedía: varias
  categorías, una principal elegible solo entre las marcadas, promoción automática **y anunciada**
  al quitar la principal (`frontend/src/modules/catalog/components/CategoryAssigner.tsx:60-85`) y
  validación en el backend (`backend/Sillar.Modules.Catalog/Services/ProductService.cs:297`).
  Deja de ser prerrequisito del paso 4 de M01; una sustitución visual futura es mejora, no
  bloqueo.
- **`PROTOCOLO-DISENO.md` gana una forma de encargar superficies de plataforma** (§3, «Superficies
  de plataforma»). El §3 solo sabía encargar pantallas del §9 de un SPEC, y el pie no está en el
  §9 de ninguno. Durante meses eso se leyó como diseño que faltaba y era el protocolo el que no
  tenía cómo pedirlo. Se corrige la regla, no el caso.

**H23 no se cierra: se difiere, y se dice por qué.** Una discrepancia entre el estado efectivo del
sistema y lo que decían los registros, no reproducida y sin causa medida. Queda como
**INCIERTO / DIFERIDO** en `PENDIENTES.md` §21, con disparador explícito: reabrir en cuanto vuelva
a aparecer una discrepancia de esa naturaleza, sea cual sea el síntoma. Llamarlo «no reproducible»
habría sido cerrarlo con otro nombre.

**Lo que este registro no puede afirmar, y se anota en vez de suponerse.** Entre
`576fc7f3e843c0ce061ae72d030a8ce0781f3cd0` y este canon hay más commits que los cinco de la tabla
—entre ellos `22ed79c9ec27e34f3b58f3dd8939986dd7da2213`, que fue canon de auditoría—, y de esos
intermedios no hay aquí el verde que autorizó cada movimiento de `main`. La regla de la antigua
§19 pide ese registro por movimiento; esta entrada cubre el tramo por su extremo, que es lo que
consta. Completarlo es de Integración, que es quien fusiona y quien tiene las corridas.

### 20 sep 2026 · El host se niega a arrancar, y ahora se ve

La ADR-019 prometía que **un módulo marcado activo en la base y ausente del binario impide
arrancar**. Estaba probada la función que compara las dos listas
(`ModuleActiveButUndeclaredTests`), y esa prueba era buena; pero entre una función que devuelve
el nombre correcto y un proceso que se cae hay un `catch`, un código de salida y un puerto que
podría abrirse igualmente. **La afirmación pendiente era sobre el host**, y un host solo se
observa arrancándolo.

Su disparador era «la próxima vez que se toque el instalador». Se tocó —H-27— así que tocaba.

**El escenario, contra una base que la prueba crea y destruye.** Se instala por el camino real:
el host arranca en modo instalación, `POST /api/setup` aplica las migraciones de los cuatro
módulos y el propio host se detiene al completarla. Se arranca otra vez y se comprueba que
sirve. Y solo entonces se marca activo `sales` —código que ningún binario declara; los de
mentira se llaman `demo_*`— y se arranca por tercera vez. **Entre el arranque que funciona y el
que aborta cambia una fila.**

**El contraste positivo va antes que el caso incoherente, y no es un detalle de orden.** Si
fuera después, un rojo del caso incoherente podría deberse a cualquier causa anterior —una
conexión mal, un binario sin compilar— y la prueba lo contaría como la ADR-019 funcionando. Es
el mismo defecto que ya nos costó una vez: una prueba que se pone roja por el motivo equivocado
afirma algo que no ha comprobado.

**Lo observado**, con el binario tal cual está en `main`:

```
warn: ModuleSynchronizer[0] El módulo 'sales' figura en core.modules pero no existe en esta
      versión del producto. Se conserva la fila y se ignora. Activación actual: activo.
crit: Sillar.Arranque[0] SILLAR no puede arrancar. Módulo(s) marcados activos en la base pero
      ausentes de este binario: sales. Es un despliegue incompleto: reconstruye la imagen
      [...]. No lo resuelvas desactivando el módulo en la base: eso convertiría el despliegue
      roto en una instalación sin ese módulo.
código de salida: 1
```

El aviso del sincronizador es justamente lo que la ADR-019 existe para no dejar solo: **un
`warn` entre otros, que exige que alguien lo lea.** Lo que se afirma es que después de ese aviso
el proceso termina con 1, que **no llega a escuchar**, que no llega a registrar módulos activos,
y que el mensaje nombra al que falta y lo clasifica como despliegue incompleto.

**La barrera, provocada en las dos direcciones.** Con la condición del aborto desactivada a mano
—`missingActive.Count > 99` en lugar de `> 0`— el host **abre el puerto y sirve** con `sales`
activo: exactamente el funcionamiento degradado que la decisión prohíbe. La prueba lo dice en el
instante en que se abre el puerto, no esperando a un tiempo límite: preguntar por *lo primero que
ocurra* —puerto o salida— es lo que convierte un rojo tardío y disfrazado de cancelación en un
rojo que se explica solo. El fichero se restauró por copia y se comprobó por `sha256`
(`af455689…`), no con `git checkout`.

**Dónde vive.** `backend/Sillar.Api.Tests`, el primer proyecto de pruebas del host. No cabía en
`Sillar.Core.Tests`: CORE no conoce a su anfitrión, así que desde allí la ruta del binario sería
una suposición sobre dónde compiló otro proyecto. El `ProjectReference` a `Sillar.Api` es
`ReferenceOutputAssembly="false"` —basta el orden de compilación; traer sus ensamblados dejaba
más de cien avisos MSB3277— y el proceso se lanza desde la carpeta de salida del host, con su
`runtimeconfig.json` y su `appsettings.json`, que es como se despliega.

**Entra sola en la puerta**: el proyecto está en `backend/Sillar.sln` y la etapa 5 ejecuta
`dotnet test backend/Sillar.sln` (`scripts/verificar.mjs:2105`). No hay ningún comando aparte que
haya que acordarse de lanzar, que es la forma que tiene una barrera de existir sin proteger.

**Verificación de este frente**, con un PostgreSQL propio de la corrida en un puerto efímero:

- focal ADR-019: **1/1**, 41 s;
- `Sillar.Shared.Tests`: **54/54**, 0 omitidas;
- `Sillar.Core.Tests`, arranque y modularidad: **43/43**, 0 omitidas;
- `dotnet build backend/Sillar.sln`: 0 errores, y 0 avisos atribuibles al proyecto nuevo;
- `git diff --check`: limpio.

Commit: `91793fa9dc4565ba7789d6d2889c46745870431f`. **La puerta canónica completa no se ha ejecutado en este frente**: la decide
Integración, y este árbol comparte offset con otra worktree viva (`identidad.mjs` lo detectó al
empezar), así que levantar aquí un stack habría escrito en la base de al lado.

### 2 oct 2026 · M04 Clientes queda cerrado en 1.2.0

El cierre formal está en `docs/modules/crm/CIERRE-M04.md`. Reúne tres hitos sin reescribir
ninguno de los registros de su momento:

- **Original:** candidato `9f9015b`, 19/19 criterios y doble puerta canónica 6/6 + 6/6. Se
  registró en `711bfba` como **propuesta** de cierre, y `CIERRE-M04-PROPUESTA.md` se conserva
  así.
- **1.1.0:** `ICustomerSnapshotReader.GetForOrderAsync(customerId, ct)`, la instantánea para un
  pedido de recojo. No vuelve opcional la dirección del contrato con entrega, que sigue siendo
  otro método. Certificada en local sobre `37c0fbf`, con la evidencia en `aa3852d`: puerta 6/6,
  E2E 166/166, 0 omitidas y `[M04-CICLO]` en verde.
- **1.2.0:** `ICustomerIdentityReader` (`GetAsync`, `GetManyAsync`). La candidata `defebaf`
  lleva contrato, implementación, pruebas, registro y versión en un solo commit; la evidencia
  integrada es `c1dcc5b`. Resultado: puerta 6/6, backend 479/479, E2E 166/166, **645 PASS,
  0 FAIL, 0 SKIPPED**, y los tres métodos nuevos ejecutados contra PostgreSQL real en esa
  misma corrida.

**El hueco que se cerró por el camino (27/09/2026).** El cierre propuesto había aceptado, para el
criterio 16, evidencia de un ciclo de **esquema** —borrar y recrear las tablas— cuando el
criterio pedía un ciclo de **módulo**: desactivar, desinstalar, reinstalar y activar mirando lo
que ve una persona. `PENDIENTES.md` §28 registró la diferencia, D escribió
`e2e/tests/zz-z-m04-ciclo.spec.ts`, B lo acreditó en local y la suite final volvió a pasar
completa. **Lo que estaba incompleto era la evidencia, no necesariamente el producto**: cuando
el ciclo real se ejecutó, el módulo lo superó. Ningún «cerrado» histórico se reescribió para
contarlo.

**Qué cambia ahora.** M03 deja de estar bloqueado por M04: el contrato que pidió está en `main`
y certificado. Lo que sigue abierto fuera de M04 —C15 en M01, las costuras de M03 y M07, y la
corrección de CORE— sigue en su cola y no se toca con este cierre.
