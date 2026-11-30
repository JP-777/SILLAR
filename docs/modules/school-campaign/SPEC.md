# M18 · Campaña Escolar

**Fecha de creación:** 2026-11-29 18:26 -05:00 (America/Lima).
**Última verificación:** 2026-11-30 00:15 -05:00 (America/Lima).
**Commit contrastado:** `e7650978ad0b1711c4a329659a03afd553c509e9`.

## Decisiones del MVP

Las listas son texto libre: el cliente no necesita identificar productos. El personal puede vincular cada línea a una variante real del catálogo o describir manualmente lo ofrecido. M01 es dependencia dura; CRM y Ventas no son necesarias para recibir una solicitud. No se instala inventario ni se registra dinero en este módulo.

El panel `/admin/campana-escolar` permite configurar temporadas, fechas inclusivas en America/Lima, descripción y descuento porcentual. La portada solo aporta la campaña cuando está publicada y vigente. El cliente envía nombre de contacto, teléfono o correo, colegio y grado opcionales, y hasta 100 líneas. Recibe un código visible y un enlace privado de 256 bits; solo se conserva su hash en la base. El mismo intento no duplica la solicitud.

El personal conserva la petición original y prepara cantidades, precios, productos y notas. Una línea no disponible se distingue de una gratuita; una línea sin cotizar no vale cero. El descuento se congela al recibir la lista y la moneda se toma de la autoridad CORE al cotizar. La aceptación requiere la versión visible de la cotización.

Estados: recibida → revisión → cotizada → aceptada → lista → entregada; cancelación antes de entrega. Puede cotizarse directamente desde recibida; el personal puede registrar una aceptación coordinada. El cliente acepta por su enlace privado. Ningún estado reserva existencias ni acredita un pago. Las notas y la cotización se ven desde el enlace privado.

CORE controla `read`, `manage` y `configure`. Las acciones del personal guardan nombre, id local y nodo congelados en `events`; la aceptación por enlace no inventa una identidad administrativa. El esquema `school_campaign` es local en WEB y no referencia cuentas administrativas.

## Persistencia e instalación

Migración `20261129232328_CampanaEscolarInicial`: temporadas, solicitudes y eventos. Referencias internas restringidas; identificación y reintentos únicos. Módulo descubierto por el host, migrado por el instalador y montado solo si tiene licencia y está activo. La retirada tiene script propio y exige desactivación.

## Trazabilidad de campañas — continuación del 30/11

La migración `20261130174229_HistorialDeCampanas` añade `season_changes`. Cada creación o cambio conserva la fotografía anterior (nula al crear), la posterior, la versión resultante, el instante y el trío humano completo. Comparte el contexto y la transacción del cambio: si falla el historial, no se cambia la campaña. El historial no referencia cuentas administrativas ni cambia al editar sus nombres. Las campañas anteriores a esta migración no reciben una autoría inventada; su primer cambio posterior captura el estado anterior conocido.

Se utiliza historial local porque el contrato público de auditoría CORE no recibe la transacción del módulo. No se publica un nuevo tipo de entidad en la auditoría central. La retirada explícita incluye este historial y conserva la prohibición de retirar un módulo activo o con referencias externas.

La certificación vuelve a ser obligatoria por el encargo del 30/11. Las primeras trece pruebas de `SchoolCampaign.Tests` se ejecutaron contra PostgreSQL real con base propia y retirada automática, sin omisiones. Las autoridades de permiso y moneda son dobles controlados en estas pruebas; el catálogo es su implementación real. La composición HTTP con CORE corresponde al ciclo E2E. Los controles negativos y el ciclo físico están en ejecución/preparación: no se acredita aún su cierre ni una puerta 6/6.

## Estado y límites

Implementación de backend y frontend compilada. Observado por API: temporada publicada, recepción sin duplicado ante reintento, cotización con descuento y moneda, aceptación privada, lista para recoger y entrega. El recorrido visual sigue pendiente por bloqueo del control del navegador. El MVP recibe listas escritas; reconocimiento de fotografías, IA, inventario, pagos y conversión automática a pedido no forman parte de este recorrido. Certificación integral aplazada por JP el 29/11/2026.
