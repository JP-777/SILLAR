import { useCallback, useRef, useState, type FormEvent } from 'react';
import { PageContainer } from '../../../layout/PageContainer';
import { Button } from '../../../shared/ui';
import { useSession } from '../../../session';
import { describe } from '../../../shared/errors/messages';
import { checkout, type CheckoutSettings } from '../checkoutService';
import { useSalesResource } from '../useSalesResource';
import { date } from '../format';

export function CheckoutSettingsPage() {
  const { user } = useSession();
  const load = useCallback(async (signal: AbortSignal) => ({ settings: await checkout.settings(signal), history: await checkout.history(signal) }), []);
  const { state, reload } = useSalesResource(`configuracion-compra:${user?.id}`, load);
  return <PageContainer title="Compra y pago manual" description="Define el plazo y las instrucciones que verán tus clientes.">
    {state.status === 'loading' && <p role="status">Cargando configuración…</p>}
    {state.status === 'error' && <div role="alert"><p>{state.message}</p><Button onClick={reload}>Reintentar consulta</Button></div>}
    {state.status === 'ready' && <div className="sa-stack">
      <SettingsForm key={state.data.settings.version} initial={state.data.settings} onSaved={reload} />
      <section className="sa-panel"><h2>Últimos cambios</h2>
        {state.data.history.length === 0 ? <p>Todavía no se cambió la configuración inicial.</p> : <ul>{state.data.history.map(change => <li key={change.version}>
          {date(change.changedAt)} · {change.actorName} · Plazo de {change.paymentDueHours} horas · {change.yapePhone ? `Yape: ${change.yapePhone}, ${change.yapeHolder}` : 'Yape sin configurar'}
          {change.paymentInstructions && <p className="sa-preserve">{change.paymentInstructions}</p>}
        </li>)}</ul>}
        {state.data.history.length === 50 && <p>Se muestran los últimos 50 cambios; los anteriores se conservan.</p>}
      </section>
    </div>}
  </PageContainer>;
}
function SettingsForm({ initial, onSaved }: { initial: CheckoutSettings; onSaved: () => void }) {
  const [value, setValue] = useState(initial); const [hours, setHours] = useState(String(initial.paymentDueHours)); const [busy, setBusy] = useState(false); const flight = useRef(false);
  const [error, setError] = useState<string | null>(null);
  async function save(event: FormEvent) {
    event.preventDefault(); if (flight.current) return; flight.current = true; setBusy(true); setError(null);
    try { await checkout.save({ ...value, paymentDueHours: Number(hours) }); onSaved(); }
    catch (caught) { setError(describe(caught, 'guardar la configuración').message); }
    finally { flight.current = false; setBusy(false); }
  }
  return <form className="sa-panel sa-stack" onSubmit={save}>
    <p>El plazo se cuenta en horas naturales desde la confirmación. Los pedidos existentes mantienen su vencimiento. No se reservan existencias.</p>
    <label className="sa-stack">Horas para pagar<input className="ui-input" type="number" min={1} max={720} step={1} required disabled={busy} value={hours} onChange={e => setHours(e.currentTarget.value)} /></label>
    <fieldset disabled={busy} className="sa-stack"><legend>Yape con verificación manual</legend>
      <p>Estos datos se mostrarán a los clientes. Déjalos vacíos si todavía no están definidos.</p>
      <label className="sa-stack">Celular de Yape<input className="ui-input" type="tel" inputMode="numeric" pattern="9[0-9]{8}" maxLength={9} required={Boolean(value.yapeHolder)} value={value.yapePhone ?? ''} onChange={e => setValue(v => ({ ...v, yapePhone: e.target.value }))} /></label>
      <label className="sa-stack">Nombre del titular de Yape<input className="ui-input" maxLength={200} required={Boolean(value.yapePhone)} value={value.yapeHolder ?? ''} onChange={e => setValue(v => ({ ...v, yapeHolder: e.target.value }))} /></label>
    </fieldset>
    <label className="sa-stack">Instrucciones de pago y recojo<textarea className="ui-input" rows={5} maxLength={4000} disabled={busy} value={value.paymentInstructions ?? ''} onChange={e => setValue(v => ({ ...v, paymentInstructions: e.target.value }))} /></label>
    {error && <p role="alert">{error}</p>}
    <div className="sa-row"><Button type="submit" disabled={busy}>Guardar configuración</Button><Button variant="secondary" disabled={busy} onClick={onSaved}>Recargar valores guardados</Button></div>
  </form>;
}
