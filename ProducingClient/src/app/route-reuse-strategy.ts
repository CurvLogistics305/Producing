import { ActivatedRouteSnapshot, DetachedRouteHandle, RouteReuseStrategy } from '@angular/router';

/**
 * Prevents Angular from reusing a route component when navigating between
 * the same route with different parameters (e.g. /orders/view/1 → /orders/view/2).
 *
 * Default Angular behavior: same route config → component instance is reused →
 * ngOnInit never fires again → stale data displayed.
 *
 * This strategy reuses the component only when BOTH the route config AND all
 * params are identical, which means navigating to a different record ID always
 * destroys and recreates the component so it loads fresh data.
 */
export class ParamAwareReuseStrategy implements RouteReuseStrategy {
  shouldDetach(_route: ActivatedRouteSnapshot): boolean { return false; }
  store(_route: ActivatedRouteSnapshot, _handle: DetachedRouteHandle): void { }
  shouldAttach(_route: ActivatedRouteSnapshot): boolean { return false; }
  retrieve(_route: ActivatedRouteSnapshot): DetachedRouteHandle | null { return null; }

  shouldReuseRoute(future: ActivatedRouteSnapshot, curr: ActivatedRouteSnapshot): boolean {
    const sameConfig = future.routeConfig === curr.routeConfig;
    const sameParams = JSON.stringify(future.params) === JSON.stringify(curr.params);
    return sameConfig && sameParams;
  }
}
