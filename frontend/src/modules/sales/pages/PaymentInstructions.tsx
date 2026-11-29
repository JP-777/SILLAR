import { useCallback } from 'react';
import { Link } from 'react-router-dom';
import { Button } from '../../../shared/ui';
import { checkout } from '../checkoutService';
import { useSalesResource } from '../useSalesResource';

export function PaymentInstructions({ beforeOrder = false }: { beforeOrder?: boolean }) {
  const load = useCallback((signal: AbortSignal) => checkout.information(signal), []);
  const { state, reload } = useSalesResource('instrucciones-compra', load);
  return <section className="sa-panel sa-stack" aria-label="Instrucciones de pago">
    <h2>Pago y recojo en tienda</h2>
    {state.status === 'loading' && <p role="status">Consultando instrucciones…</p>}
    {state.status === 'error' && <div role="alert"><p>No se pudieron consultar las instrucciones de pago.</p><Button variant="secondary" onClick={reload}>Reintentar instrucciones</Button></div>}
    {state.status === 'ready' && <>
      {beforeOrder && <p>Tienes {state.data.paymentDueHours} horas naturales para pagar desde la confirmación del pedido. El vencimiento exacto aparecerá en su detalle.</p>}
      {state.data.yapePhone ? <p>Yape al <strong>{state.data.yapePhone}</strong>, a nombre de <strong>{state.data.yapeHolder}</strong>. Comprueba el titular antes de pagar e indica tu código de pedido.</p> : <p>La tienda todavía no publicó datos de Yape. <Link to="/contacto">Consulta cómo pagar</Link>.</p>}
      {state.data.paymentInstructions && <p className="sa-preserve">{state.data.paymentInstructions}</p>}
      <p>El personal verifica el pago manualmente. Guarda tu constancia hasta que la tienda lo confirme.</p>
    </>}
  </section>;
}
