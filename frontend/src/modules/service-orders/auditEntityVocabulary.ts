import type { AuditEntityVocabulary } from '../../platform/auditEntityVocabulary';

/**
 * Vocabulario de auditoría que pertenece a M05b · Órdenes de servicio.
 *
 * `ServiceOrderTransitionService` escribe `service_order`; sin esta etiqueta la
 * pantalla de Auditoría mostraba el código técnico (revisión del 30/11/2026).
 */
export const serviceOrdersAuditEntityVocabulary: AuditEntityVocabulary = {
  moduleCode: 'service_orders',
  entries: [
    ['service_order', 'Orden de servicio'],
  ],
};
