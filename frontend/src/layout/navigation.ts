import { schoolNavigation } from '../modules/school-campaign/routes';
import { assistantNavigation } from '../modules/assistant/routes';
import { b2bNavigation } from '../modules/b2b/routes';
import { catalogNavigation } from '../modules/catalog/routes';
import { cmsNavigation } from '../modules/cms/routes';
import { coreNavigation } from '../modules/core/routes';
import { crmNavigation } from '../modules/crm/routes';
import { servicesNavigation } from '../modules/services/routes';
import { serviceOrdersNavigation } from '../modules/service-orders/routes';
import { trackingNavigation } from '../modules/tracking/routes';
import { salesNavigation } from '../modules/sales/routes';
import { reportingNavigation } from '../modules/reporting/routes';
import type { Role } from '../session/SessionProvider';

/**
 * Una entrada del menú lateral.
 *
 * Las aporta cada módulo junto a sus rutas. La aplicación monta solo las de los
 * módulos activos, así que **no hay ninguna entrada escrita a mano** en el
 * armazón: un módulo inactivo no aparece deshabilitado ni tachado, sencillamente
 * no aparece.
 */
export interface NavItem {
  /** Ruta a la que lleva. */
  readonly to: string;
  /** Texto visible, en español. */
  readonly label: string;
  /** Rol mínimo para verla. Sin él, no se muestra. */
  readonly minimumRole?: Role;
  /** Operación del módulo requerida, además del rol. */
  readonly operation?: string;
}

/**
 * Lo que cada módulo exporta para integrarse en el panel.
 *
 * Cada módulo aporta su constante desde sus rutas y la aplicación la recoge
 * únicamente si está activo y el usuario tiene las operaciones necesarias.
 */
export interface ModuleNavigation {
  /** Código del módulo, el mismo que devuelve `/api/capabilities`. */
  readonly moduleCode: string;
  /** Título del grupo en el menú. */
  readonly group: string;
  readonly items: readonly NavItem[];
}

/**
 * Navegación aportada por los módulos.
 *
 * Cada módulo con interfaz añade aquí su entrada. La aplicación muestra solo la
 * de los módulos activos y, dentro de cada una, solo lo que el rol alcanza.
 *
 * El orden es el del menú. CORE va primero porque es el sistema; los módulos
 * de negocio van después, en el orden en que se contratan.
 */
export const MODULE_NAVIGATION: readonly ModuleNavigation[] = [
  coreNavigation,
  catalogNavigation,
  cmsNavigation,
  servicesNavigation,
  serviceOrdersNavigation,
  crmNavigation,
  b2bNavigation,
  trackingNavigation,
  reportingNavigation,
  salesNavigation,
  assistantNavigation,
  schoolNavigation,
];

/** Filtra la navegación por módulos activos y por rol. */
export function visibleNavigation(
  isActive: (code: string) => boolean,
  hasRole: (minimum: Role) => boolean,
  hasOperation: (module: string, operation: string) => boolean = () => false,
): ModuleNavigation[] {
  return MODULE_NAVIGATION.filter((entry) => isActive(entry.moduleCode))
    .map((entry) => ({
      ...entry,
      items: entry.items.filter((item) => (!item.minimumRole || hasRole(item.minimumRole)) && (!item.operation || hasOperation(entry.moduleCode, item.operation))),
    }))
    .filter((entry) => entry.items.length > 0);
}
