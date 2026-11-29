import { Route } from 'react-router-dom';
import type { ModuleNavigation } from '../../layout/navigation';
import { RequireModuleOperation, RequireRole } from '../../session';
import { CheckoutSettingsPage } from './pages/CheckoutSettingsPage';
import { OrdersPage } from './pages/OrdersPage';
import { OrderDetailPage } from './pages/OrderDetailPage';
import { CartPage, ChooseProductPage } from './pages/CartPage';
import { CustomerOrderPage, CustomerOrdersPage } from './pages/CustomerOrdersPage';
import { useAporteDePortada } from '../../platform/homeState';
import type { HomeSection } from '../../platform/homeSections';
import { Link } from 'react-router-dom';
import './sales.css';
export { SalesProductAction } from './pages/CartPage';
export const salesNavigation: ModuleNavigation = {
  moduleCode: 'sales', group: 'Ventas', items: [{ to: '/admin/pedidos', label: 'Pedidos en línea', minimumRole: 'editor', operation: 'read' }, { to: '/admin/compra-y-pago', label: 'Compra y pago manual', minimumRole: 'admin', operation: 'configure' }],
};
export const salesAdminRoutes = <Route element={<RequireRole minimum="editor" />}>
  <Route element={<RequireModuleOperation module="sales" operation="read" />}>
    <Route path="pedidos" element={<OrdersPage />} /><Route path="pedidos/:code" element={<OrderDetailPage />} />
  </Route>
  <Route element={<RequireModuleOperation module="sales" operation="configure" />}><Route path="compra-y-pago" element={<CheckoutSettingsPage />} /></Route>
</Route>;

export const salesPublicRoutes = <>
  <Route path="carrito" element={<CartPage />} />
  <Route path="carrito/elegir" element={<ChooseProductPage />} />
  <Route path="mis-pedidos" element={<CustomerOrdersPage />} />
  <Route path="mis-pedidos/:code" element={<CustomerOrderPage />} />
</>;
function SalesHome() {
  useAporteDePortada('con-contenido');
  return <section className="sa-stack"><h2>Compra para recoger en tienda</h2><p>Prepara tu selección y revisa el estado de tus pedidos.</p><div className="sa-row"><Link to="/carrito">Mi carrito</Link><Link to="/mis-pedidos">Mis pedidos</Link></div></section>;
}
export const salesHome: HomeSection = { moduleCode: 'sales', Component: SalesHome };
