import { useCallback, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { Button, EmptyState } from '../../../shared/ui';
import { customerSales } from '../customerService';
import { amount, date, orderStates } from '../format';
import { useSalesResource } from '../useSalesResource';
import { PaymentInstructions } from './PaymentInstructions';
import { PaymentNoticeForm } from './PaymentNoticeForm';
import { ShopShell } from './CartPage';

export function CustomerOrderPage() {
  const { code = '' } = useParams();
  const load = useCallback((signal: AbortSignal) => customerSales.own(code, signal), [code]);
  const { state, reload } = useSalesResource(`pedido:${code}`, load);
  return <ShopShell title={`Pedido ${code}`}>
    <Link to="/mis-pedidos">Ver mis pedidos</Link>
    {state.status === 'loading' && <p role="status">Cargando tu pedido…</p>}
    {state.status === 'error' && <div role="alert"><p>{state.message}</p><Button onClick={reload}>Reintentar consulta</Button></div>}
    {state.status === 'ready' && <>
      <section className="sa-panel sa-stack">
        <h2>{orderStates[state.data.status] ?? 'Estado sin reconocer'}</h2>
        <strong>Total: {amount(state.data.totalAmount, state.data.currencyCode)}</strong>
        <p>Recibido: {date(state.data.placedAt)}</p><p>Plazo para pagar: {date(state.data.paymentDueAt)}</p>
        <p>Recojo en tienda. El pedido no reserva existencias. El personal confirmará cuándo está listo.</p>
        {state.data.status === 'expired' && <p>El plazo venció y tu pedido sigue abierto. Contacta con la tienda para coordinar la atención y el pago.</p>}

        <Button variant="secondary" onClick={reload}>Actualizar estado</Button>
      </section>
      {['pending_payment', 'payment_to_verify', 'expired'].includes(state.data.status) && <><PaymentInstructions /><PaymentNoticeForm key={code} code={code} reload={reload} /></>}
      <section className="sa-panel"><h2>Tus avisos de pago</h2>
        <p>Aquí se conservan tus avisos. Consulta arriba el estado actual del pedido.</p>
        {state.data.paymentNotices.length === 0 ? <p>Todavía no has enviado avisos para este pedido.</p> : <ul className="sa-list">{state.data.paymentNotices.map((notice, i) => <li key={i}>
          <strong>Aviso recibido</strong> · {date(notice.reportedAt)}{notice.wasLate && <span> · Después del plazo</span>}
          {notice.reference && <p>Referencia: {notice.reference}</p>}
        </li>)}</ul>}
      </section>
      <ul className="sa-list">{state.data.lines.map((line, i) => <li className="sa-panel" key={i}>
        <strong>{line.productName}</strong>{line.variantValue && <p>{line.variantValue}</p>}
        <p>{line.quantity} {line.saleUnit ?? 'unidades'} × {amount(line.unitPrice, state.data.currencyCode)} = {amount(line.subtotal, state.data.currencyCode)}</p>
      </li>)}</ul>
    </>}
  </ShopShell>;
}
export function CustomerOrdersPage() {
  const [page, setPage] = useState(0);
  const load = useCallback((signal: AbortSignal) => customerSales.orders(page, signal), [page]);
  const { state, reload } = useSalesResource(`pedidos:${page}`, load);
  return <ShopShell title="Mis pedidos">
    {state.status === 'loading' && <p role="status">Cargando tus pedidos…</p>}
    {state.status === 'error' && <div role="alert"><p>{state.message}</p><Button onClick={reload}>Reintentar consulta</Button></div>}
    {state.status === 'ready' && <>
      {state.data.length === 0 ? <EmptyState title={page === 0 ? 'Todavía no tienes pedidos' : 'No hay más pedidos'} description="Los pedidos confirmados aparecen en esta lista." /> : <ul className="sa-list">{state.data.map(order => <li key={order.orderCode} className="sa-panel">
        <Link to={`/mis-pedidos/${encodeURIComponent(order.orderCode)}`}>Pedido {order.orderCode}</Link>
        <p>{orderStates[order.status] ?? 'Estado sin reconocer'} · {amount(order.totalAmount, order.currencyCode)}</p><p>{date(order.placedAt)}</p>
      </li>)}</ul>}
      <nav className="sa-row" aria-label="Páginas de pedidos"><Button variant="secondary" disabled={page === 0} onClick={() => setPage(p => p - 1)}>Más recientes</Button><span>Página {page + 1}</span><Button variant="secondary" disabled={state.data.length < 20} onClick={() => setPage(p => p + 1)}>Más antiguos</Button></nav>
    </>}
  </ShopShell>;
}
