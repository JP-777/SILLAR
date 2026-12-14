/** M03: pago tardío manual, permisos, autoría, estados y ciclo físico del esquema. */
import path from 'node:path';
import { randomUUID } from 'node:crypto';
import type { Page } from '@playwright/test';
import { test, expect, duringExpectedOutage } from '../fixtures/ciclo.js';
import { loginAsE2eAdmin } from '../fixtures/auth.js';
import { cambiarModulo, capacidadesActivas } from '../fixtures/grafoDeModulos.js';
import { login, waitApiReady } from '../setup/api.js';
import { psql, psqlArchivo, serviceRuntimeIdentity, waitServiceRestarted } from '../setup/docker.js';
import { API_URL, CONNECTION_STRING, ROOT } from '../setup/env.js';
import { run } from '../setup/shell.js';

test.use({ aislamientoDeNavegador: import.meta.url });
let actorId: number | null = null;
async function headers(page: Page) {
  const response = await page.request.get('/api/admin/auth/csrf'); expect(response.ok()).toBe(true);
  return { 'X-CSRF-Token': (await response.json()).csrfToken as string };
}
async function migrate() {
  await run('dotnet', ['ef', 'database', 'update', '--no-build', '--project', 'Sillar.Modules.Sales', '--startup-project', 'Sillar.Api'],
    { cwd: path.join(ROOT, 'backend'), env: { ConnectionStrings__Default: CONNECTION_STRING } });
  await psqlArchivo('/scripts/modules/sales/02_seed.sql');
}
async function restore() {
  await migrate();
  if (actorId !== null) {
    if (!Number.isSafeInteger(actorId) || actorId < 1) throw new Error('Identidad de prueba inválida.');
    await psql(`DELETE FROM core.module_operation_permissions WHERE admin_user_id=${actorId} AND module_code='sales'`);
  }
  await waitApiReady();
  const response = await fetch(`${API_URL}/api/capabilities`, { signal: AbortSignal.timeout(10_000) });
  if (!response.ok) throw new Error('No se pudo consultar la activación al restaurar Ventas.');
  const body = await response.json() as { modules: { code: string }[] };
  if (!body.modules.some(m => m.code === 'sales')) return;
  const session = await login(); const before = await serviceRuntimeIdentity('api');
  const changed = await fetch(`${API_URL}/api/admin/modules/sales/deactivate`, { method: 'POST',
    headers: { Cookie: session.cookie, 'X-CSRF-Token': session.csrfToken }, signal: AbortSignal.timeout(10_000) });
  if (!changed.ok) throw new Error('No se pudo desactivar Ventas al restaurar el ciclo.');
  await waitServiceRestarted('api', before); await waitApiReady();
}
test.afterEach(async ({ page }, info) => {
  if (info.status !== info.expectedStatus) await duringExpectedOutage(page, restore);
});

async function compraPublica(page: Page) {
  const currencyResponse = await page.request.get('/api/admin/settings/installation-currency');
  expect(currencyResponse.ok()).toBe(true);
  const currency = await currencyResponse.json() as { status: string; code: string | null };
  if (currency.status !== 'Accredited') {
    const established = await page.request.put('/api/admin/settings/installation-currency', { headers: await headers(page), data: { value: 'PEN' } });
    expect(established.status()).toBe(200);
  } else expect(currency.code).toBe('PEN');
  await page.goto('/admin/compra-y-pago');
  await expect(page.getByRole('heading', { name: 'Compra y pago manual', exact: true })).toBeVisible();
  await expect(page.getByLabel('Horas para pagar')).toHaveValue('48');
  await page.getByLabel('Horas para pagar').fill('24');
  await page.getByLabel('Celular de Yape').fill('987654321');
  await page.getByLabel('Nombre del titular de Yape').fill('Tienda de prueba M03');
  await page.getByLabel('Instrucciones de pago y recojo').fill('Presenta tu código al recoger.');
  await page.getByRole('button', { name: 'Guardar configuración', exact: true }).click();
  await expect(page.getByText(/Plazo de 24 horas/)).toBeVisible();
  expect(await psql('SELECT count(*) FROM sales.checkout_settings_changes')).toBe('1');

  // El slug es texto público: la unicidad del fixture no debe introducir un UUID visible.
  const slug = `cuaderno-m03-${Date.now()}`;
  const productResponse = await page.request.post('/api/admin/catalog/products', {
    headers: await headers(page), data: { name: 'Cuaderno de compra M03', slug, shortDescription: 'Producto del ciclo de compra',
      description: null, primaryCategoryId: null, categoryIds: [], brandId: null, listPrice: 4, saleUnit: 'unidad',
      variantLabel: null, code: null, barcode: null },
  });
  expect(productResponse.status()).toBe(201);
  const product = await productResponse.json() as { id: string; isPublic: boolean };
  expect(product.id).toMatch(/^[0-9a-f-]{36}$/i); expect(product.isPublic).toBe(true);
  const email = `compra-${randomUUID()}@ciclo.test`; const password = `${randomUUID()}aA!7`;
  await page.goto('/crear-cuenta');
  await page.getByLabel('Nombre completo').fill('Cliente de compra pública');
  await page.getByRole('textbox', { name: 'Correo', exact: true }).fill(email);
  await page.getByLabel('Contraseña').fill(password);
  await page.getByRole('button', { name: 'Crear cuenta', exact: true }).click();
  await expect(page.getByText('Solicitud procesada', { exact: true })).toBeVisible();
  // Se acredita el recorrido de compra; el envío del correo pertenece a las pruebas M04.
  await psql(`UPDATE crm.customer_accounts SET email_verified_at=now() WHERE customer_id=(SELECT customer_id FROM crm.customers WHERE email='${email}')`);
  await page.goto(`/producto/${slug}`);
  await page.getByRole('link', { name: 'Elegir para recojo en tienda', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Entrar a mi cuenta', exact: true })).toBeVisible();
  await page.getByRole('textbox', { name: 'Correo', exact: true }).fill(email);
  await page.getByLabel('Contraseña').fill(password);
  await page.getByRole('button', { name: 'Entrar', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Elegir cantidad', exact: true })).toBeVisible();
  await page.getByLabel('Cantidad', { exact: true }).fill('2');
  await page.getByRole('button', { name: 'Guardar en mi carrito', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Mi carrito', exact: true })).toBeVisible();
  await expect(page.getByText('Tienda de prueba M03', { exact: true })).toBeVisible();
  const quantityField = page.getByLabel('Cantidad de Cuaderno de compra M03', { exact: true });
  await quantityField.fill('3');
  await expect(page.getByRole('button', { name: 'Confirmar pedido para recojo', exact: true })).toBeDisabled();
  await quantityField.fill('2');
  await expect(page.getByRole('button', { name: 'Confirmar pedido para recojo', exact: true })).toBeEnabled();
  await quantityField.fill('02');
  await page.getByRole('button', { name: 'Guardar cantidad', exact: true }).click();
  await expect(quantityField).toHaveValue('2');
  await expect(page.getByRole('button', { name: 'Confirmar pedido para recojo', exact: true })).toBeEnabled();
  const cartBefore = await page.request.get('/api/sales/cart'); expect(cartBefore.ok()).toBe(true);
  const review = await cartBefore.json() as { attemptKey: string; reviewToken: string; totalAmount: number };
  expect(review.totalAmount).toBe(8);
  await psql(`UPDATE catalog.products SET list_price=6 WHERE id='${product.id}'`);
  const cookie = (await page.context().cookies()).find(c => c.name === 'sillar_tienda_csrf'); expect(cookie?.value).toBeTruthy();
  const customerHeaders = { 'X-CSRF-Token': cookie!.value };
  const changed = await page.request.post('/api/sales/cart/confirm', { headers: customerHeaders, data: { attemptKey: review.attemptKey, reviewToken: review.reviewToken } });
  expect(changed.status()).toBe(409); expect(await psql('SELECT count(*) FROM sales.orders')).toBe('0');
  await page.getByRole('button', { name: 'Actualizar precios y selección', exact: true }).click();
  await expect(page.getByText(/Total:.*12[.,]00/)).toBeVisible();
  const pending = page.waitForRequest(r => r.url().endsWith('/api/sales/cart/confirm') && r.method() === 'POST');
  await page.getByRole('button', { name: 'Confirmar pedido para recojo', exact: true }).click();
  const attempt = (await pending).postDataJSON() as Record<string, unknown>;
  await expect(page.getByRole('heading', { name: /^Pedido [0-9]{4}-[0-9]{4,}$/ })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Pendiente de pago', exact: true })).toBeVisible();
  const code = decodeURIComponent(new URL(page.url()).pathname.split('/').at(-1)!);
  expect(code).toMatch(/^[0-9]{4}-[0-9]{4,}$/);
  const retry = await page.request.post('/api/sales/cart/confirm', { headers: customerHeaders, data: attempt });
  expect(retry.ok()).toBe(true); expect((await retry.json()).orderCode).toBe(code);
  expect(await psql('SELECT count(*) FROM sales.orders')).toBe('1');
  expect(await psql('SELECT count(*) FROM sales.cart_items')).toBe('0');
  expect(await psql("SELECT count(*) FROM sales.orders WHERE total_amount=12 AND currency_code='PEN' AND checkout_request_id IS NOT NULL AND payment_due_at-created_at BETWEEN interval '23 hours 59 minutes' AND interval '24 hours 1 minute'")).toBe('1');
  const noticePath = `/api/sales/my-orders/${code}/payment-notices`;
  expect((await page.request.post(noticePath, { data: { requestId: randomUUID(), reference: null } })).status()).toBe(403);
  await page.getByLabel('Referencia de tu pago (opcional)', { exact: true }).fill('AVISO-YAPE-M03');
  const noticeRequest = page.waitForRequest(r => r.url().endsWith(noticePath) && r.method() === 'POST');
  await page.getByRole('button', { name: 'Enviar aviso de pago', exact: true }).click();
  const noticeAttempt = (await noticeRequest).postDataJSON() as Record<string, unknown>;
  await expect(page.getByRole('heading', { name: 'Pago por verificar', exact: true })).toBeVisible();
  await expect(page.getByText('Referencia: AVISO-YAPE-M03', { exact: true })).toBeVisible();
  const noticeRetry = await page.request.post(noticePath, { headers: customerHeaders, data: noticeAttempt });
  expect(noticeRetry.ok()).toBe(true); expect((await noticeRetry.json()).replayed).toBe(true);
  expect(await psql('SELECT count(*) FROM sales.order_payment_notices')).toBe('1');
  expect(await psql('SELECT count(*) FROM sales.order_payments')).toBe('0');
  expect(await psql("SELECT count(*) FROM sales.order_status_changes WHERE payment_notice_id IS NOT NULL AND changed_by IS NULL AND changed_by_admin_user_local_id IS NULL AND changed_by_admin_user_home_node IS NULL")).toBe('1');
  await page.goto(`/admin/pedidos/${code}`);
  await expect(page.getByRole('heading', { name: 'Avisos del cliente', exact: true })).toBeVisible();
  await expect(page.getByText('Referencia: AVISO-YAPE-M03', { exact: true })).toBeVisible();
  await expect(page.getByText('No hay pagos registrados.', { exact: true })).toBeVisible();
  await page.goto(`/mis-pedidos/${code}`);
  await page.setViewportSize({ width: 390, height: 844 });
  await expect(page.getByRole('heading', { name: /^Pedido / })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth)).toBe(true);
  const screenshot = await page.screenshot({ fullPage: true });
  await page.setViewportSize({ width: 1280, height: 720 });

  const other = `otro-${randomUUID()}@ciclo.test`; const otherPassword = `${randomUUID()}aA!7`;
  const origin = { 'Sec-Fetch-Site': 'same-origin' };
  expect((await page.request.post('/api/customer/auth/register', { headers: origin, data: { email: other, fullName: 'Otro cliente M03', password: otherPassword, phone: null } })).status()).toBe(200);
  await psql(`UPDATE crm.customer_accounts SET email_verified_at=now() WHERE customer_id=(SELECT customer_id FROM crm.customers WHERE email='${other}')`);
  expect((await page.request.post('/api/customer/auth/login', { headers: origin, data: { email: other, password: otherPassword } })).status()).toBe(200);
  expect((await page.request.get(`/api/sales/my-orders/${code}`)).status()).toBe(404);
  const otherCsrf = (await page.context().cookies()).find(c => c.name === 'sillar_tienda_csrf'); expect(otherCsrf?.value).toBeTruthy();
  expect((await page.request.post(noticePath, { headers: { 'X-CSRF-Token': otherCsrf!.value }, data: { requestId: randomUUID(), reference: null } })).status()).toBe(404);
  expect(await psql('SELECT count(*) FROM sales.order_payment_notices')).toBe('1');
  await page.goto('/mis-pedidos');
  await expect(page.getByText('Todavía no tienes pedidos', { exact: true })).toBeVisible();
  return screenshot;
}

test('[M03-CICLO] compra pública, configuración, pago vencido, permisos y reinstalación', async ({ page }, info) => {
  test.setTimeout(900_000); page.setDefaultTimeout(20_000); await loginAsE2eAdmin(page);
  const initial = (await capacidadesActivas(page)).sort(); expect(initial).not.toContain('sales');
  const response = await page.request.get('/api/admin/auth/me'); expect(response.ok()).toBe(true);
  const actor = await response.json() as { id: number; fullName: string }; actorId = actor.id;
  await cambiarModulo(page, 'sales', 'Activar');
  await info.attach('m03-compra-publica-movil.png', { body: await compraPublica(page), contentType: 'image/png' });
  const customer = 'f0300000-0000-7000-8000-000000000001';
  await psql(`INSERT INTO crm.customers (customer_id,full_name,email,origin_node)
    VALUES ('${customer}','Cliente de pago tardío','pago-tardio@ciclo.test','principal');
    INSERT INTO sales.orders (order_id,order_code,customer_id,customer_full_name,customer_email,status,payment_due_at,total_amount,currency_code,origin_node)
    VALUES ('f0300000-0000-7000-8000-000000000002','2026-9101','${customer}','Cliente de pago tardío','pago-tardio@ciclo.test','expired',now()-interval '1 hour',10,'PEN','principal'),
           ('f0300000-0000-7000-8000-000000000003','2026-9102','${customer}','Cliente de pago tardío','pago-tardio@ciclo.test','pending_payment',now()-interval '1 hour',20,'PEN','principal');`);
  const foreign = await psql("SELECT (SELECT count(*) FROM catalog.products)::text || ':' || (SELECT count(*) FROM crm.customers)::text");
  await page.goto('/admin/pedidos');
  await expect(page.getByRole('heading', { name: 'Pedidos en línea', exact: true })).toBeVisible();
  await page.getByRole('link', { name: 'Pedido 2026-9101', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Vencido', exact: true })).toBeVisible();
  await page.getByLabel('Referencia de la operación', { exact: true }).fill('YAPE-CICLO-M03');
  const requestPromise = page.waitForRequest(r => r.url().endsWith('/2026-9101/payments') && r.method() === 'POST');
  await page.getByRole('button', { name: 'Registrar pago verificado', exact: true }).click();
  const paymentRequest = (await requestPromise).postDataJSON() as Record<string, unknown>;
  await expect(page.getByText('El total del pedido ya está registrado.', { exact: true })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Vencido', exact: true })).toBeVisible();
  await expect(page.getByText('Referencia: YAPE-CICLO-M03', { exact: true })).toBeVisible();
  expect(await psql("SELECT count(*) FROM sales.order_payments WHERE was_late AND source='staff' AND registered_by_admin_user_local_id IS NOT NULL AND registered_by_admin_user_home_node IS NOT NULL AND external_settlement_id IS NULL AND manual_request_id IS NOT NULL")).toBe('1');
  await expect(page.getByText(new RegExp(`Registró ${actor.fullName}`))).toBeVisible();
  const duplicate = await page.request.post('/api/admin/sales/orders/2026-9101/payments', { headers: await headers(page), data: paymentRequest });
  expect(duplicate.ok()).toBe(true); expect((await duplicate.json()).replayed).toBe(true);
  expect(await psql('SELECT count(*) FROM sales.order_payments')).toBe('1');
  const deny = await page.request.put(`/api/admin/users/${actorId}/module-permissions/sales/pay`, { headers: await headers(page), data: { allowed: false } });
  expect(deny.status()).toBe(204);
  const refused = await page.request.post('/api/admin/sales/orders/2026-9101/payments', { headers: await headers(page), data: paymentRequest });
  expect(refused.status()).toBe(403);
  await page.goto('/admin/pedidos/2026-9101');
  await expect(page.getByRole('heading', { name: 'Registrar un pago verificado' })).toHaveCount(0);
  await page.getByRole('button', { name: 'Confirmar atención y preparar', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Preparando', exact: true })).toBeVisible();
  await page.getByRole('button', { name: 'Marcar listo para recoger', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Listo para recoger', exact: true })).toBeVisible();
  await page.getByRole('button', { name: 'Registrar entrega', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Entregado', exact: true })).toBeVisible();
  await info.attach('m03-pedido-entregado.png', { body: await page.screenshot({ fullPage: true }), contentType: 'image/png' });
  await page.goto('/admin/pedidos/2026-9102');
  await expect(page.getByRole('heading', { name: 'Vencido', exact: true })).toBeVisible();
  expect(await psql("SELECT count(*) FROM sales.order_status_changes WHERE order_id='f0300000-0000-7000-8000-000000000003' AND to_status='expired' AND changed_by IS NULL AND changed_by_admin_user_local_id IS NULL AND changed_by_admin_user_home_node IS NULL")).toBe('1');
  await page.getByLabel('Motivo de cancelación').fill('El cliente solicitó cancelar');
  await page.getByRole('button', { name: 'Cancelar pedido con este motivo', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Cancelado', exact: true })).toBeVisible();
  expect(await psql("SELECT reason FROM sales.order_status_changes WHERE order_id='f0300000-0000-7000-8000-000000000003' AND to_status='cancelled'")).toBe('El cliente solicitó cancelar');
  await cambiarModulo(page, 'sales', 'Desactivar');
  expect((await page.request.get('/api/admin/sales/orders')).status()).toBe(404);
  expect((await page.request.get('/api/sales/my-orders')).status()).toBe(404);
  expect((await page.request.post('/api/sales/my-orders/2026-0001/payment-notices', { data: { requestId: randomUUID(), reference: null } })).status()).toBe(404);
  expect((await page.request.get('/api/sales/cart')).status()).toBe(404);
  expect((await page.request.get('/api/sales/checkout-information')).status()).toBe(404);
  await expect(page.locator('nav a[href="/admin/compra-y-pago"]')).toHaveCount(0);
  await page.goto('/');
  await expect(page.getByRole('link', { name: 'Mi carrito', exact: true })).toHaveCount(0);
  await expect(page.locator('nav a[href="/admin/pedidos"]')).toHaveCount(0);
  await psqlArchivo('/scripts/modules/sales/99_drop.sql'); await psqlArchivo('/scripts/modules/sales/99_drop.sql');
  expect(await psql("SELECT count(*) FROM pg_namespace WHERE nspname='sales'")).toBe('0');
  expect((await page.request.post('/api/admin/modules/sales/activate', { headers: await headers(page) })).status()).toBe(409);
  expect(await psql("SELECT count(*) FROM pg_namespace WHERE nspname='sales'")).toBe('0');
  await migrate(); await migrate();
  await page.request.put(`/api/admin/users/${actorId}/module-permissions/sales/pay`, { headers: await headers(page), data: { allowed: null } });
  await cambiarModulo(page, 'sales', 'Activar'); await page.goto('/admin/pedidos');
  await expect(page.getByText('No hay pedidos para estos filtros', { exact: true })).toBeVisible();
  const fresh = await page.request.get('/api/sales/checkout-information'); expect(fresh.ok()).toBe(true);
  expect(await fresh.json()).toEqual({ paymentDueHours: 48, yapePhone: null, yapeHolder: null, paymentInstructions: null });
  expect(await psql('SELECT count(*) FROM sales.checkout_settings_changes')).toBe('0');
  await cambiarModulo(page, 'sales', 'Desactivar');
  expect((await capacidadesActivas(page)).sort()).toEqual(initial);
  expect(await psql("SELECT (SELECT count(*) FROM catalog.products)::text || ':' || (SELECT count(*) FROM crm.customers)::text")).toBe(foreign);
});
