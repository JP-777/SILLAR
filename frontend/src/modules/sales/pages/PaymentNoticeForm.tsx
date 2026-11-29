import { useRef, useState, type FormEvent } from 'react';
import { Button } from '../../../shared/ui';
import { describe } from '../../../shared/errors/messages';
import { isApiError } from '../../../shared/http/errors';
import { customerSales, type PaymentNoticeInput } from '../customerService';

export function PaymentNoticeForm({ code, reload }: { code: string; reload: () => void }) {
  const [reference, setReference] = useState('');
  const [attempt, setAttempt] = useState<PaymentNoticeInput | null>(null);
  const [busy, setBusy] = useState(false); const [message, setMessage] = useState('');
  const flight = useRef(false);
  async function submit(event: FormEvent) {
    event.preventDefault(); if (flight.current) return;
    flight.current = true; setBusy(true); setMessage('');
    const input = attempt ?? { requestId: crypto.randomUUID(), reference: reference.trim() || null };
    setAttempt(input);
    try { await customerSales.informPayment(code, input); reload(); }
    catch (error) {
      if (isApiError(error) && error.status >= 400 && error.status < 500) {
        setAttempt(null); setMessage(describe(error, 'informar el pago').message);
      } else setMessage('No pudimos confirmar si llegó el aviso. Reintenta el mismo aviso para evitar duplicarlo.');
    } finally { flight.current = false; setBusy(false); }
  }
  return <section className="sa-panel sa-stack"><h2>Informar que pagué</h2>
    <p>Envía este aviso después de hacer el pago. El personal comprobará el abono; enviarlo no confirma el pago ni reserva productos.</p>
    <form className="sa-stack" onSubmit={event => void submit(event)}>
      <label>Referencia de tu pago (opcional)<input className="ui-input" maxLength={200} value={reference}
        disabled={busy || attempt !== null} onChange={event => setReference(event.target.value)} /></label>
      <p className="sa-note">Indica el número de la operación, si lo tienes.</p>
      {message && <p role="alert">{message}</p>}
      <Button type="submit" loading={busy}>{attempt ? 'Reintentar el mismo aviso' : 'Enviar aviso de pago'}</Button>
    </form>
  </section>;
}
