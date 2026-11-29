import { customerHttp, http } from '../../shared/http/client';

export interface CheckoutInformation {
  paymentDueHours: number; yapePhone: string | null; yapeHolder: string | null; paymentInstructions: string | null;
}
export interface CheckoutSettings extends CheckoutInformation { version: string }
export interface CheckoutChange extends CheckoutSettings { actorName: string; changedAt: string }
export const checkout = {
  information: (signal: AbortSignal) => customerHttp.get<CheckoutInformation>('/sales/checkout-information', { signal }),
  settings: (signal: AbortSignal) => http.get<CheckoutSettings>('/admin/sales/checkout-settings', { signal }),
  history: (signal: AbortSignal) => http.get<CheckoutChange[]>('/admin/sales/checkout-settings/history', { signal }),
  save: (value: CheckoutSettings) => http.put<void>('/admin/sales/checkout-settings', value),
};
