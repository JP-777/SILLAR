import { useCallback, useRef, useState, type FormEvent, type ReactNode } from 'react';
import { Link, useNavigate, useSearchParams } from 'react-router-dom';
import { useDocumentTitle } from '../../../shared/a11y/useDocumentTitle';
import { describe } from '../../../shared/errors/messages';
import { isApiError } from '../../../shared/http/errors';
import { Button, EmptyState } from '../../../shared/ui';
import type { ProductSelection } from '../../../shared/commerce/ProductActions';
import { customerSales, type CartLine, type CheckoutAttempt } from '../customerService';
import { amount } from '../format';
import { useSalesResource } from '../useSalesResource';

export function SalesProductAction(product: ProductSelection) {
  if (product.price === null) return null;
  const query = new URLSearchParams({ producto: product.productSlug });
  if (product.variantValue !== null) query.set('opcion', product.variantValue);
  return <p><Link to={`/carrito/elegir?${query}`}>Elegir para recojo en tienda</Link></p>;
}
export function ShopShell({ title, children }: { title: string; children: ReactNode }) {
  useDocumentTitle(title);
  return <main id="contenido" tabIndex={-1} className="sa-shop sa-stack">
    <nav className="sa-row" aria-label="Compras en línea"><Link to="/">Inicio</Link><Link to="/catalogo">Catálogo</Link><Link to="/carrito">Mi carrito</Link><Link to="/mis-pedidos">Mis pedidos</Link><Link to="/mi-cuenta">Mi cuenta</Link></nav>
    <h1>{title}</h1>{children}
  </main>;
}
export function ChooseProductPage() {
  const [query] = useSearchParams(); const navigate = useNavigate();
  const product = query.get('producto') ?? ''; const variant = query.get('opcion');
  const [quantity, setQuantity] = useState(1); const [busy, setBusy] = useState(false); const flight = useRef(false);
  const [error, setError] = useState<string | null>(null);
  async function choose(event: FormEvent) {
    event.preventDefault(); if (flight.current) return; flight.current = true; setBusy(true); setError(null);
    try { await customerSales.choose(product, variant, quantity); navigate('/carrito', { replace: true }); }
    catch (caught) { setError(describe(caught, 'guardar la selección').message); }
    finally { flight.current = false; setBusy(false); }
  }
  return <ShopShell title="Elegir cantidad">
    {product ? <form className="sa-panel sa-stack" onSubmit={choose}>
      <Link to={`/producto/${encodeURIComponent(product)}`}>Volver al producto</Link>
      {variant !== null && <p>Presentación: {variant}</p>}
      <p>El precio vigente se mostrará en tu carrito antes de confirmar. Esta selección reemplaza la cantidad anterior del mismo artículo.</p>
      <label className="sa-stack">Cantidad<input className="ui-input" type="number" min={1} max={999} step={1} required value={quantity} onChange={e => setQuantity(e.currentTarget.valueAsNumber)} disabled={busy} /></label>
      {error && <p role="alert">{error}</p>}<Button type="submit" disabled={busy}>Guardar en mi carrito</Button>
    </form> : <EmptyState title="Falta elegir un producto" description="Vuelve al catálogo para escoger una presentación." />}
  </ShopShell>;
}
export function CartPage() {
  const load = useCallback((signal: AbortSignal) => customerSales.cart(signal), []);
  const { state, reload } = useSalesResource('carrito', load); const navigate = useNavigate();
  const [attempt, setAttempt] = useState<CheckoutAttempt | null>(null); const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null); const [needsReview, setNeedsReview] = useState(false); const flight = useRef(false);
  async function confirm() {
    if (flight.current || state.status !== 'ready' || !state.data.reviewToken) return;
    const input = attempt ?? { attemptKey: state.data.attemptKey, reviewToken: state.data.reviewToken };
    flight.current = true; setBusy(true); setAttempt(input); setError(null);
    try { const result = await customerSales.confirm(input); navigate(`/mis-pedidos/${encodeURIComponent(result.orderCode)}`, { replace: true }); }
    catch (caught) {
      if (isApiError(caught, 'Conflict') || isApiError(caught, 'ValidationFailed')) {
        setAttempt(null); setNeedsReview(true); setError(describe(caught, 'confirmar el pedido').message);
      } else setError('No pudimos conocer el resultado de la confirmación. Reintenta este mismo pedido para comprobarlo sin duplicarlo.');
    } finally { flight.current = false; setBusy(false); }
  }
  function review() { setAttempt(null); setNeedsReview(false); setError(null); reload(); }
  return <ShopShell title="Mi carrito">
    <p>Solo recojo en tienda. No se reservan existencias; el personal confirma la atención del pedido.</p>
    {state.status === 'loading' && <p role="status">Cargando tu carrito…</p>}
    {state.status === 'error' && <div role="alert"><p>{state.message}</p><Button onClick={reload}>Reintentar consulta</Button></div>}
    {state.status === 'ready' && (state.data.lines.length === 0 ? <EmptyState title="Tu carrito está vacío" description="Elige productos del catálogo para preparar tu pedido." action={<Link to="/catalogo">Ver catálogo</Link>} /> : <>
      <ul className="sa-list">{state.data.lines.map(line => <CartRow key={`${state.data.attemptKey}:${line.lineKey}`} line={line} currency={state.data.currencyCode} locked={attempt !== null || busy || needsReview} onChanged={reload} />)}</ul>
      <section className="sa-panel sa-stack" aria-label="Confirmar el pedido">
        <strong>Total: {state.data.totalAmount === null ? 'No se puede calcular todavía' : amount(state.data.totalAmount, state.data.currencyCode)}</strong>
        {!state.data.reviewToken && <p>Revisa los artículos no disponibles. Si falta comprobar la moneda de la tienda, vuelve a consultar en unos minutos.</p>}
        {error && <p role="alert">{error}</p>}
        {needsReview ? <Button onClick={review}>Revisar carrito actualizado</Button> : <Button onClick={() => void confirm()} disabled={busy || !state.data.reviewToken}>{attempt ? 'Reintentar el mismo pedido' : 'Confirmar pedido para recojo'}</Button>}
        {!attempt && !needsReview && <Button variant="secondary" onClick={reload}>Actualizar precios y selección</Button>}
      </section>
    </>)}
  </ShopShell>;
}
function CartRow({ line, currency, locked, onChanged }: { line: CartLine; currency: string | null; locked: boolean; onChanged: () => void }) {
  const [quantity, setQuantity] = useState(line.quantity); const [busy, setBusy] = useState(false); const flight = useRef(false);
  const [error, setError] = useState<string | null>(null);
  async function save(value: number) {
    if (flight.current) return; flight.current = true; setBusy(true); setError(null);
    try { await customerSales.quantity(line.lineKey, value); onChanged(); }
    catch (caught) { setError(describe(caught, 'actualizar el carrito').message); }
    finally { flight.current = false; setBusy(false); }
  }
  return <li className="sa-panel sa-stack">
    <strong>{line.productSlug ? <Link to={`/producto/${encodeURIComponent(line.productSlug)}`}>{line.productName}</Link> : line.productName}</strong>
    {line.variantValue && <span>{line.variantValue}</span>}
    <span>{line.available && line.unitPrice !== null ? `${amount(line.unitPrice, currency)} por unidad` : 'No disponible para compra en línea'}</span>
    <form className="sa-row" onSubmit={e => { e.preventDefault(); void save(quantity); }}>
      <label>Cantidad de {line.productName}<input className="ui-input" type="number" min={1} max={999} step={1} required value={quantity} onChange={e => setQuantity(e.currentTarget.valueAsNumber)} disabled={locked || busy} /></label>
      <Button type="submit" variant="secondary" disabled={locked || busy || quantity === line.quantity}>Guardar cantidad</Button>
      <Button variant="secondary" onClick={() => void save(0)} disabled={locked || busy}>Retirar artículo</Button>
    </form>{error && <p role="alert">{error}</p>}
  </li>;
}
