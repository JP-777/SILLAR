import { randomUUID } from 'node:crypto';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { loginAsE2eAdmin } from '../fixtures/auth.js';
import { expect, test } from '../fixtures/ciclo.js';
import { capacidadesActivas, cambiarModulo } from '../fixtures/grafoDeModulos.js';
import { psql, psqlArchivo } from '../setup/docker.js';
import { ROOT } from '../setup/env.js';
import { migrate } from '../setup/migrate.js';

test.use({ aislamientoDeNavegador: import.meta.url });

// El bloque interior se revierte incluso si una guarda defectuosa permite el DROP.
async function rechazoSeguro(script: string, motivo: string): Promise<void> {
  await psql(`DO $probe$ DECLARE causa text; BEGIN
    BEGIN EXECUTE $script$${script}$script$;
    EXCEPTION WHEN OTHERS THEN
      GET STACKED DIAGNOSTICS causa = MESSAGE_TEXT;
      IF position('${motivo}' IN lower(causa)) = 0 THEN RAISE EXCEPTION 'Rechazo equivocado: %', causa; END IF;
      RETURN;
    END;
    RAISE EXCEPTION 'La guarda permitió el desmontaje; se revierte el probe';
  END $probe$;`);
}

test('[M18-CICLO] campaña, desactivación, retirada física y reinstalación sin dañar catálogo', async ({ page }, info) => {
  test.setTimeout(900_000);
  await loginAsE2eAdmin(page);
  const inicial = [...await capacidadesActivas(page)].sort();
  const drop = readFileSync(path.join(ROOT, 'database/modules/school_campaign/99_drop.sql'), 'utf8');
  const inventario = () => psql(`SELECT n.nspname || '.' || c.relname FROM pg_class c
    JOIN pg_namespace n ON n.oid=c.relnamespace WHERE c.relkind='r'
    AND n.nspname NOT IN ('pg_catalog','information_schema','school_campaign')
    AND n.nspname NOT LIKE 'pg_toast%' ORDER BY 1`);
  const ajenos = await inventario();
  const productos = await psql('SELECT count(*) FROM catalog.products');
  const id = randomUUID();
  try {
    if (!inicial.includes('catalog')) await cambiarModulo(page, 'catalog', 'Activar');
    if (!inicial.includes('school_campaign')) await cambiarModulo(page, 'school_campaign', 'Activar');
    const csrf = await page.request.get('/api/admin/auth/csrf');
    expect(csrf.ok()).toBe(true);
    const headers = { 'X-CSRF-Token': ((await csrf.json()) as { csrfToken: string }).csrfToken };
    const guardar = await page.request.put(`/api/admin/school-campaign/seasons/${id}`, {
      headers, data: { title: 'Campaña centinela M18', description: 'Descuento documentado',
        startsOn: '2026-01-01', endsOn: '2030-12-31', discountPercent: 10, published: true, expectedVersion: 0 }
    });
    expect(guardar.status(), await guardar.text()).toBe(204);
    expect(await psql(`SELECT count(*) FROM school_campaign.season_changes WHERE season_id='${id}'::uuid`)).toBe('1');
    await page.goto('/admin/campana-escolar');
    await expect(page.getByRole('heading', { level: 1, name: 'Campaña Escolar' })).toBeVisible();
    await page.goto('/campana-escolar');
    await expect(page.getByLabel('Campaña', { exact: true })).toBeVisible();
    await expect(page.getByLabel('Campaña', { exact: true })).toContainText('Campaña centinela M18');
    await rechazoSeguro(drop, 'desactiva');

    await cambiarModulo(page, 'school_campaign', 'Desactivar');
    expect((await page.request.get('/api/school-campaign/seasons')).status()).toBe(404);
    expect((await page.request.get('/api/admin/school-campaign/seasons')).status()).toBe(404);
    await page.goto('/admin');
    await expect(page.getByRole('navigation', { name: 'Secciones del panel' })).toBeVisible();
    await expect(page.locator('a[href="/admin/campana-escolar"]')).toHaveCount(0);
    await page.goto('/');
    await expect(page.getByRole('main')).toBeVisible();
    await expect(page.locator('a[href="/campana-escolar"]')).toHaveCount(0);
    expect(await psql(`SELECT count(*) FROM school_campaign.seasons WHERE id='${id}'::uuid`)).toBe('1');

    // Dependencia externa artificial solo en el stack desechable: debe impedir la retirada.
    await psql(`CREATE SCHEMA centinela_m18;
      CREATE TABLE centinela_m18.enlace (season_id uuid REFERENCES school_campaign.seasons(id));`);
    try { await rechazoSeguro(drop, 'relaciones'); }
    finally { await psql('DROP TABLE centinela_m18.enlace; DROP SCHEMA centinela_m18;'); }
    await psqlArchivo('/scripts/modules/school_campaign/99_drop.sql');
    await psqlArchivo('/scripts/modules/school_campaign/99_drop.sql');
    expect(await psql("SELECT count(*) FROM pg_namespace WHERE nspname='school_campaign'")).toBe('0');
    expect(await inventario()).toBe(ajenos);
    expect(await psql('SELECT count(*) FROM catalog.products')).toBe(productos);
    const token = await page.request.get('/api/admin/auth/csrf');
    const activar = await page.request.post('/api/admin/modules/school_campaign/activate', {
      headers: { 'X-CSRF-Token': ((await token.json()) as { csrfToken: string }).csrfToken }
    });
    expect(activar.status(), await activar.text()).toBe(409);
    expect(await psql("SELECT count(*) FROM pg_namespace WHERE nspname='school_campaign'")).toBe('0');
    await migrate();
    expect(await psql('SELECT count(*) FROM school_campaign.season_changes')).toBe('0');
    expect(await inventario()).toBe(ajenos);
    await cambiarModulo(page, 'school_campaign', 'Activar');
    expect((await page.request.get('/api/school-campaign/seasons')).status()).toBe(200);
    await page.goto('/admin/campana-escolar');
    await expect(page.getByRole('heading', { level: 1, name: 'Campaña Escolar' })).toBeVisible();
  } finally {
    // Reinstalar recupera también una ejecución interrumpida tras el DROP.
    await migrate();
    if (!inicial.includes('school_campaign') && (await capacidadesActivas(page)).includes('school_campaign'))
      await cambiarModulo(page, 'school_campaign', 'Desactivar');
    if (!inicial.includes('catalog') && (await capacidadesActivas(page)).includes('catalog'))
      await cambiarModulo(page, 'catalog', 'Desactivar');
  }
  expect([...await capacidadesActivas(page)].sort()).toEqual(inicial);
  await info.attach('m18-ciclo.json', { body: JSON.stringify({ retiradaFisica: true, reinstalacion: true,
    tablasAjenasConservadas: ajenos.split('\n').length, productosConservados: productos }), contentType: 'application/json' });
});
