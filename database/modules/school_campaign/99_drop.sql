-- Retirada de school_campaign: solo desactivado y sin dependencias externas.
DO $retirada$ BEGIN
 IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname='school_campaign') THEN RETURN; END IF;
 IF EXISTS(SELECT 1 FROM core.modules m JOIN core.module_activations a USING(module_id) WHERE m.code='school_campaign' AND a.is_active) THEN
  RAISE EXCEPTION 'Desactiva el módulo antes de desinstalarlo.';
 END IF;
 IF EXISTS(SELECT 1 FROM pg_constraint c JOIN pg_class r ON r.oid=c.confrelid JOIN pg_namespace n ON n.oid=r.relnamespace JOIN pg_class d ON d.oid=c.conrelid JOIN pg_namespace dn ON dn.oid=d.relnamespace WHERE c.contype='f' AND n.nspname='school_campaign' AND dn.nspname<>'school_campaign') THEN
  RAISE EXCEPTION 'Otro módulo conserva relaciones con este esquema.';
 END IF;
 -- Toda la operación es transaccional: una dependencia ajena revierte la baja.
 DROP TABLE IF EXISTS school_campaign.events, school_campaign.requests, school_campaign.season_changes,
   school_campaign.seasons, school_campaign.__migrations RESTRICT;
 DROP SCHEMA school_campaign RESTRICT;
END $retirada$;
