# M12 · Asistente de la tienda

**Fecha de creación:** 2026-11-29 18:26 -05:00 (America/Lima).
**Última verificación:** 2026-11-30 00:15 -05:00 (America/Lima).
**Commit contrastado:** `e7650978ad0b1711c4a329659a03afd553c509e9`.

## MVP funcional

El personal mantiene preguntas y respuestas desde `/admin/asistente`. Editores consultan y guardan borradores; administradores publican y retiran. CORE conserva y evalúa las operaciones `read`, `edit` y `publish`. Cada cambio vuelve a autorizar dentro de la transacción y conserva una fotografía de nombre, identificador local y nodo en `assistant.editorial_changes`.

La tienda muestra `/ayuda` y cada respuesta publicada en `/ayuda/:id`. Una pregunta exacta normalizada devuelve el texto publicado; otras consultas presentan preguntas relacionadas o reconocen la ausencia de respuesta. No hay generación libre, proveedor de IA, consumo facturable ni afirmaciones sobre pedidos privados. Las fuentes son rutas de esta tienda, sin dominios ficticios.

Se reutilizan `knowledge_articles` y `knowledge_revisions`, con borradores y publicaciones separados y control de versión. Retirar conserva el texto editable y la revisión publicada histórica. La composición candidata de autorización por artículo y cuotas queda conservada fuera del recorrido WEB: el MVP utiliza la autoridad de operaciones CORE ya implementada. No se presenta esa candidata como acreditada.

M12 sale de cuarentena compilada; licencia y activación continúan rigiendo el montaje. El host proporciona la clave real de instalación. La migración editorial adicional crea la autoría local. El instalador aplica; el panel solo activa esquemas existentes.

## Estado

Backend y frontend compilados. Recorrido observado por API contra la instalación real: borrador privado, publicación, respuesta exacta, retirada y republicación con conservación del texto. La comprobación visual está pendiente por bloqueo del control del navegador; no se presenta el recorrido HTTP como visual. La certificación integral fue aplazada por JP el 29/11/2026.
