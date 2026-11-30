import { randomUUID } from 'node:crypto';
import type { Page } from '@playwright/test';
import { expect, test } from '../fixtures/ciclo.js';
import { loginAsE2eAdmin } from '../fixtures/auth.js';
import { capacidadesActivas, cambiarModulo } from '../fixtures/grafoDeModulos.js';
import { themeRecorder } from '../fixtures/themes.js';

test.use({ aislamientoDeNavegador: import.meta.url });

test('MVP — pantallas reales a 390 px y escritorio, en claro y oscuro', async ({ page }, info) => {
  test.setTimeout(900_000);
  await loginAsE2eAdmin(page);
  const inicial = [...await capacidadesActivas(page)].sort();
  const modulos = ['catalog', 'crm', 'sales', 'portal', 'reporting', 'assistant', 'school_campaign'];
  const mediciones: Array<Record<string, unknown>> = [];
  const capture = themeRecorder(page, 'mvp-cierre');
  async function pantalla(nombre: string, ruta: string, lista: (page: Page) => Promise<void>) {
    for (const width of [390, 1440]) {
      await page.setViewportSize({ width, height: 900 });
      await page.goto(ruta);
      await lista(page);
      const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
      mediciones.push({ pantalla: nombre, ancho: width, desbordamientoHorizontal: overflow });
      expect(overflow, `${nombre} desborda la página a ${width}px`).toBeLessThanOrEqual(1);
      const controles = page.locator('main input, main textarea, main select, main button, main a[href]');
      for (let i = 0; i < await controles.count(); i++) {
        const control = controles.nth(i);
        if (!await control.isVisible() || !await control.isEnabled()) continue;
        await control.scrollIntoViewIfNeeded();
        const box = await control.boundingBox();
        expect(box, `${nombre}: control sin superficie visible`).not.toBeNull();
        expect(box!.width).toBeGreaterThan(0);
        expect(box!.x, `${nombre}: control fuera del borde izquierdo`).toBeGreaterThanOrEqual(-1);
        expect(box!.x + box!.width, `${nombre}: control fuera del borde derecho`).toBeLessThanOrEqual(width + 1);
      }
      await page.evaluate(() => window.scrollTo(0, 0));
      await capture(`${nombre}-${width}px`);
    }
  }
  try {
    for (const modulo of modulos) if (!(await capacidadesActivas(page)).includes(modulo))
      await cambiarModulo(page, modulo, 'Activar');
    const csrf = await page.request.get('/api/admin/auth/csrf');
    expect(csrf.ok()).toBe(true);
    const headers = { 'X-CSRF-Token': ((await csrf.json()) as { csrfToken: string }).csrfToken };
    const article = randomUUID();
    const respuesta = await page.request.put(`/api/admin/assistant/articles/${article}`, { headers,
      data: { question: '¿Cómo recojo mi compra?', answer: 'Te avisaremos cuando esté lista para recoger. Consulta el estado desde tu portal.', expectedVersion: 0 } });
    expect(respuesta.status(), await respuesta.text()).toBe(204);
    const publicar = await page.request.post(`/api/admin/assistant/articles/${article}/publish`, { headers, data: { expectedVersion: 1 } });
    expect(publicar.status(), await publicar.text()).toBe(204);
    const season = randomUUID();
    const campaign = await page.request.put(`/api/admin/school-campaign/seasons/${season}`, { headers,
      data: { title: 'Temporada escolar de demostración', description: 'Envía tus útiles y coordinaremos el recojo en tienda.',
        startsOn: '2026-01-01', endsOn: '2030-12-31', discountPercent: 10, published: true, expectedVersion: 0 } });
    expect(campaign.status(), await campaign.text()).toBe(204);
    const submit = await page.request.post('/api/school-campaign/requests', { data: {
      requestId: randomUUID(), seasonId: season, accessKey: randomUUID().replaceAll('-', '') + randomUUID().replaceAll('-', ''),
      contactName: 'Familia de demostración', contact: 'familia@example.test', school: 'Colegio de demostración', grade: 'Primero',
      lines: '2 cuadernos cuadriculados A4 de 100 hojas\n1 caja de doce colores'
    } });
    expect(submit.ok(), await submit.text()).toBe(true);

    const email = `visual-${randomUUID()}@example.test`;
    const password = randomUUID() + 'aA!7';
    const registro = await page.request.post('/api/customer/auth/register', { headers: { 'Sec-Fetch-Site': 'same-origin' },
      data: { fullName: 'Cliente de demostración', email, password, phone: null } });
    expect(registro.status(), await registro.text()).toBe(200);
    const login = await page.request.post('/api/customer/auth/login', { headers: { 'Sec-Fetch-Site': 'same-origin' }, data: { email, password } });
    expect(login.status(), await login.text()).toBe(200);

    await pantalla('asistente-publico', '/ayuda', async p => {
      await expect(p.getByRole('heading', { name: 'Ayuda de la tienda', exact: true })).toBeVisible();
      await expect(p.getByText('¿Cómo recojo mi compra?', { exact: true })).toBeVisible();
    });
    await pantalla('asistente-panel', '/admin/asistente', async p => {
      await expect(p.getByRole('heading', { name: 'Preguntas y respuestas', exact: true })).toBeVisible();
      await expect(p.getByText('¿Cómo recojo mi compra?', { exact: true })).toBeVisible();
    });
    await pantalla('campana-publica', '/campana-escolar', async p => {
      await expect(p.getByRole('button', { name: 'Enviar mi lista para cotizar' })).toBeVisible();
    });
    await pantalla('campana-configuracion', '/admin/campana-escolar', async p => {
      await p.getByRole('button', { name: 'Campañas y ofertas' }).click();
      await expect(p.getByRole('button', { name: 'Guardar campaña' })).toBeVisible();
    });
    await pantalla('campana-cotizacion', '/admin/campana-escolar', async p => {
      await p.getByRole('button', { name: /Familia de demostración/ }).click();
      await expect(p.getByRole('button', { name: 'Publicar cotización' })).toBeVisible();
    });
    await pantalla('portal', '/mi-portal', async p => {
      await expect(p.getByRole('heading', { name: 'Mi portal', exact: true })).toBeVisible();
      await expect(p.getByText('Cliente de demostración').first()).toBeVisible();
    });
    await pantalla('reportes', '/admin/reportes', async p => {
      await expect(p.getByRole('heading', { level: 1 })).toContainText('Reportes');
      await expect(p.getByRole('heading', { name: 'Pedidos creados', exact: true })).toBeVisible();
    });
  } finally {
    for (const modulo of [...modulos].reverse())
      if (!inicial.includes(modulo) && (await capacidadesActivas(page)).includes(modulo))
        await cambiarModulo(page, modulo, 'Desactivar');
    await info.attach('mediciones-visuales.json', { body: JSON.stringify(mediciones, null, 2), contentType: 'application/json' });
  }
  expect([...await capacidadesActivas(page)].sort()).toEqual(inicial);
});
