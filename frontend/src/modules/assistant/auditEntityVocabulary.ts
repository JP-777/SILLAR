import type { AuditEntityVocabulary } from '../../platform/auditEntityVocabulary';

/**
 * Vocabulario de auditoría que pertenece a M12 · Asistente.
 *
 * `EditorialAuditProjection` escribe `knowledge_article`; sin esta etiqueta la
 * pantalla de Auditoría mostraba el código técnico (revisión del 30/11/2026).
 */
export const assistantAuditEntityVocabulary: AuditEntityVocabulary = {
  moduleCode: 'assistant',
  entries: [
    ['knowledge_article', 'Artículo de ayuda'],
  ],
};
