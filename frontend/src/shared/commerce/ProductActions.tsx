import { createContext, useContext, type ComponentType } from 'react';

/** Punto de aporte público: Catálogo declara la selección y la app monta sus acciones disponibles. */
export interface ProductSelection {
  productSlug: string; productName: string; variantValue: string | null; price: number | null;
}
export const ProductActionsContext = createContext<readonly ComponentType<ProductSelection>[]>([]);
export function ProductActions(props: ProductSelection) {
  const contributions = useContext(ProductActionsContext);
  return <>{contributions.map((Action, i) => <Action key={i} {...props} />)}</>;
}
