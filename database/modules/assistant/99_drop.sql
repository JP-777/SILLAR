-- Retirada de assistant: solo desactivado y sin dependencias externas.
DO $retirada$ BEGIN
 IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname='assistant') THEN RETURN; END IF;
 IF EXISTS(SELECT 1 FROM core.modules m JOIN core.module_activations a USING(module_id) WHERE m.code='assistant' AND a.is_active) THEN
  RAISE EXCEPTION 'Desactiva el módulo antes de desinstalarlo.';
 END IF;
 IF EXISTS(SELECT 1 FROM pg_constraint c JOIN pg_class r ON r.oid=c.confrelid JOIN pg_namespace n ON n.oid=r.relnamespace JOIN pg_class d ON d.oid=c.conrelid JOIN pg_namespace dn ON dn.oid=d.relnamespace WHERE c.contype='f' AND n.nspname='assistant' AND dn.nspname<>'assistant') THEN
  RAISE EXCEPTION 'Otro módulo conserva relaciones con este esquema.';
 END IF;
 -- RESTRICT conserva también vistas u otros objetos ajenos, no solo FK.
 -- La lista explícita impide borrar objetos desconocidos del propio esquema.
 DROP TABLE IF EXISTS assistant.editorial_changes, assistant.knowledge_revisions,
   assistant.knowledge_articles, assistant.quota_reservations,
   assistant.quota_accounts, assistant.__migrations RESTRICT;
 DROP FUNCTION IF EXISTS assistant.conservar_cambio_editorial() RESTRICT;
 DROP SCHEMA assistant RESTRICT;
END $retirada$;
