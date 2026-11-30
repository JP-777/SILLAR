import { schoolAdminRoutes, schoolPublicRoutes } from '../modules/school-campaign/routes';
import { Navigate, Route, Routes } from 'react-router-dom';
import { useCapability } from '../capabilities/useCapability';
import { AdminShell } from '../layout/AdminShell';
import { HomePage } from '../platform/HomePage';
import { LoginPage } from '../platform/LoginPage';
import { PublicLayout } from '../platform/PublicLayout';
import { PublicSite } from '../platform/PublicSite';
import { RequireAuth } from '../session';
import { b2bRoutes } from '../modules/b2b/routes';
import { catalogPublicRoutes, catalogRoutes } from '../modules/catalog/routes';
import { cmsRoutes } from '../modules/cms/routes';
import { coreRoutes } from '../modules/core/routes';
import { crmAdminRoutes, crmPublicRoutes, RequireCustomerAuth } from '../modules/crm/routes';
import { portalPublicRoutes } from '../modules/portal/routes';
import { servicesAdminRoutes, servicesPublicRoutes } from '../modules/services/routes';
import { serviceOrdersAdminRoutes } from '../modules/service-orders/routes';
import { trackingRoutes } from '../modules/tracking/routes';
import { salesAdminRoutes, salesPublicRoutes, SalesProductAction } from '../modules/sales/routes';
import { ProductActionsContext } from '../shared/commerce/ProductActions';
import { assistantAdminRoutes, assistantPublicRoutes } from '../modules/assistant/routes';
import { reportingRoutes } from '../modules/reporting/routes';

/**
 * Rutas de la aplicación.
 *
 * Cada módulo con interfaz exporta sus rutas y **solo se montan las de los
 * módulos activos**. Un módulo desactivado no deja una ruta muerta que
 * responda con una pantalla rota: la ruta sencillamente no existe, y quien
 * llegue escribiéndola cae en la redirección de abajo.
 *
 * CORE va sin condición porque siempre está activo — es la base sobre la que
 * se enchufa todo lo demás.
 *
 * **El sitio público va dentro de `PublicLayout`**, que es quien pone el pie:
 * un pie que estuviera solo en la portada desaparecería al abrir una ficha de
 * producto. `/login` queda fuera porque es la puerta del panel y chrome de
 * plataforma. Las rutas públicas de cliente de M04 siguen siendo el sitio
 * público: entrar, registrarse o gestionar su cuenta no cambia de producto.
 */
export function AppRoutes() {
  const { has } = useCapability();

  return (
    <ProductActionsContext value={has('sales') ? [SalesProductAction] : []}>
    <Routes>
      <Route element={<PublicLayout />}>
        <Route path="/" element={<PublicSite />} />

        {/* La tienda. Pública y fuera del panel: sin RequireAuth. */}
        {has('catalog') && catalogPublicRoutes}
        {has('services') && servicesPublicRoutes}
        {has('assistant') && assistantPublicRoutes}
        {has('school_campaign') && schoolPublicRoutes}

        {/* M04 también pertenece a esta superficie pública. */}
        {has('crm') && crmPublicRoutes}
        {has('sales') && <Route element={<RequireCustomerAuth />}>{salesPublicRoutes}</Route>}

        {/* M08: rutas privadas del cliente, con la guarda existente M04. */}
        {has('portal') && (
          <Route element={<RequireCustomerAuth />}>
            {portalPublicRoutes}
          </Route>
        )}
      </Route>

      <Route path="/login" element={<LoginPage />} />

      <Route element={<RequireAuth />}>
        <Route path="/admin" element={<AdminShell />}>
          <Route index element={<HomePage />} />
          {coreRoutes}
          {has('catalog') && catalogRoutes}
          {has('cms') && cmsRoutes}
          {has('services') && servicesAdminRoutes}
          {has('service_orders') && serviceOrdersAdminRoutes}
          {has('crm') && crmAdminRoutes}
          {has('b2b') && b2bRoutes}
          {has('tracking') && trackingRoutes}
          {has('sales') && salesAdminRoutes}
          {has('reporting') && reportingRoutes}
          {has('assistant') && assistantAdminRoutes}
          {has('school_campaign') && schoolAdminRoutes}
        </Route>
      </Route>

      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
    </ProductActionsContext>
  );
}
