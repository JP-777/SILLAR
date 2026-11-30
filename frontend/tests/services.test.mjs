import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { dirname, resolve } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { reorderedIds } from '../src/modules/services/state/reorder.ts';
import { validateServiceDraft } from '../src/modules/services/state/validation.ts';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const source = (path) => readFileSync(resolve(root, path), 'utf8');

test('S3 cubre carga, vacío, datos, error y reordenamiento accesible', () => {
  const page = source('src/modules/services/pages/ServicesAdminPage.tsx');
  assert.match(page, /loading=\{showLoading\}/);
  assert.match(page, /Todavía no hay servicios/);
  assert.match(page, /state\.status === 'error'/);
  assert.match(page, /formatServicePrice/);
  assert.match(page, /aria-label=\{`Subir/);
  assert.deepEqual(reorderedIds([{ id: 1 }, { id: 2 }, { id: 3 }], 2, 0), [3, 1, 2]);
  assert.throws(() => reorderedIds([{ id: 1 }], 0, 1), RangeError);
});

test('S4 conserva datos y muestra validación y conflictos reales sin concurrencia ficticia', () => {
  const form = source('src/modules/services/components/ServiceForm.tsx');
  const allServices = ['src/modules/services/components/ServiceForm.tsx', 'src/modules/services/pages/ServicesAdminPage.tsx', 'src/modules/services/routes.tsx'].map(source).join('\n');
  assert.match(form, /fieldErrors/);
  assert.match(form, /slug/);
  assert.match(form, /imageAltText/);
  assert.match(form, /setFailure\(describe/);
  assert.doesNotMatch(allServices, /otra persona editó|ver versión actual|ETag|rowVersion|concurrenc/i);
});

const validDraft = {
  name: 'Anillado', slug: '', shortDescription: 'Terminación resistente',
  description: '', price: '', imageId: null, imageAltText: '',
};

test('S4 asocia las reglas editoriales con sus campos', () => {
  assert.equal(validateServiceDraft({ ...validDraft, name: '' }).name, 'El nombre del servicio es obligatorio.');
  const descriptions = validateServiceDraft({ ...validDraft, shortDescription: '', description: '' });
  assert.ok(descriptions.shortDescription);
  assert.ok(descriptions.description);
  assert.ok(validateServiceDraft({ ...validDraft, price: '-0.01' }).price);
  assert.ok(validateServiceDraft({ ...validDraft, imageId: '018f', imageAltText: '  ' }).imageAltText);
  assert.deepEqual(validateServiceDraft(validDraft), {});
});

test('S4 valida la dirección resultante y conserva el mapeo del slug duplicado', () => {
  assert.ok(validateServiceDraft({ ...validDraft, name: '---', slug: '' }).slug);
  const form = source('src/modules/services/components/ServiceForm.tsx');
  assert.match(form, /Ya existe un servicio con esa dirección\./);
  assert.match(form, /fieldErrors: \{ slug: error\.message \}/);
  assert.match(form, /focusField\('slug'\)/);
});

test('la navegación y las rutas dependen de la capacidad services', () => {
  const routes = source('src/app/routes.tsx');
  const navigation = source('src/layout/navigation.ts');
  assert.match(routes, /has\('services'\) && servicesPublicRoutes/);
  assert.match(routes, /has\('services'\) && servicesAdminRoutes/);
  assert.match(navigation, /servicesNavigation/);
});

test('la portada sitúa Servicios entre Catálogo y CRM y solo aporta con publicados', () => {
  const home = source('src/platform/homeSections.ts');
  const services = source('src/modules/services/routes.tsx');
  // Lo que se protege es el ORDEN que dice el título, no que sean vecinos:
  // la regex literal anterior exigía adyacencia y se rompió al insertarse
  // salesHome entre Servicios y CRM, sin que Servicios dejara de estar «entre
  // Catálogo y CRM» (revisión del líder técnico, 30/11/2026).
  const declared = /HOME_SECTIONS[^=]*=\s*\[([^\]]*)\]/.exec(home);
  assert.ok(declared, 'no se encontró HOME_SECTIONS');
  const order = declared[1].split(',').map((item) => item.trim()).filter(Boolean);
  const at = (name) => {
    const index = order.indexOf(name);
    assert.notEqual(index, -1, `${name} no está en HOME_SECTIONS`);
    return index;
  };
  assert.ok(
    at('catalogHome') < at('servicesHome') && at('servicesHome') < at('crmHome'),
    `Servicios debe ir entre Catálogo y CRM; orden actual: ${order.join(', ')}`,
  );
  assert.match(services, /state\.data\.length > 0/);
  assert.match(services, /hasContent \? 'con-contenido' : 'vacio'/);
  assert.match(services, /return hasContent \?/);
});

test('la superficie pública cubre vacío, error recuperable, 404 y fallo de imagen', () => {
  const list = source('src/modules/services/pages/ServicesPage.tsx');
  const detail = source('src/modules/services/pages/ServicePage.tsx');
  const image = source('src/modules/services/components/ServiceImage.tsx');
  assert.match(list, /Todavía no hay servicios publicados/);
  assert.match(list, /Volver a intentar/);
  assert.match(detail, /Este servicio no está disponible/);
  assert.match(detail, /Volver a intentar/);
  assert.match(image, /onError/);
  assert.match(source('src/modules/services/services/services.ts'), /'Precio a consultar'/);
});
