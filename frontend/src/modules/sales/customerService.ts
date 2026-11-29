import { customerHttp } from '../../shared/http/client';

export interface CartLine {
  lineKey: number; productSlug: string | null; productName: string; variantValue: string | null;
  quantity: number; unitPrice: number | null; available: boolean;
}
export interface Cart {
  attemptKey: string; reviewToken: string | null; currencyCode: string | null;
  lines: CartLine[]; totalAmount: number | null;
}
export interface CheckoutAttempt { attemptKey: string; reviewToken: string }
export interface PaymentNotice { reference: string | null; reportedAt: string; wasLate: boolean; reportedBy: string }
export interface PaymentNoticeInput { requestId: string; reference: string | null }
export interface OwnOrder {
  paymentNotices: PaymentNotice[];
  orderCode: string; status: string; totalAmount: number; currencyCode: string | null;
  placedAt: string; paymentDueAt: string;
  lines: { productName: string; variantValue: string | null; saleUnit: string | null; quantity: number; unitPrice: number; subtotal: number }[];
}
export const customerSales = {
  cart: (signal: AbortSignal) => customerHttp.get<Cart>('/sales/cart', { signal }),
  choose: (productSlug: string, variantValue: string | null, quantity: number) =>
    customerHttp.put<void>('/sales/cart/selection', { productSlug, variantValue, quantity }),
  quantity: (lineKey: number, quantity: number) => customerHttp.put<void>(`/sales/cart/lines/${lineKey}`, { quantity }),
  confirm: (attempt: CheckoutAttempt) => customerHttp.post<{ orderCode: string }>('/sales/cart/confirm', attempt),
  orders: (page: number, signal: AbortSignal) => customerHttp.get<Pick<OwnOrder, 'orderCode' | 'status' | 'totalAmount' | 'currencyCode' | 'placedAt'>[]>('/sales/my-orders', { query: { offset: page * 20 }, signal }),
  informPayment: (code: string, input: PaymentNoticeInput) => customerHttp.post<{ success: boolean; replayed: boolean }>(`/sales/my-orders/${encodeURIComponent(code)}/payment-notices`, input),
  own: (code: string, signal: AbortSignal) => customerHttp.get<OwnOrder>(`/sales/my-orders/${encodeURIComponent(code)}`, { signal }),
};
