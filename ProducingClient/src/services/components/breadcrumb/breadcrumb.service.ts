import { Injectable } from '@angular/core';
import { ActivatedRoute, Router, NavigationEnd } from '@angular/router';
import { BehaviorSubject } from 'rxjs';
import { filter } from 'rxjs/operators';

@Injectable({
  providedIn: 'root',
})
export class BreadcrumbService {
  private breadcrumbsSubject = new BehaviorSubject<
    { label: string; link: string }[]
  >([]);
  breadcrumbs$ = this.breadcrumbsSubject.asObservable();

  constructor(private router: Router, private activatedRoute: ActivatedRoute) {
    this.router.events
      .pipe(filter((event) => event instanceof NavigationEnd))
      .subscribe(() => {
        this.setBreadcrumbs(this.activatedRoute.root); // Generate breadcrumbs on route change
      });

    // Add the logic here to trigger breadcrumb update on refresh or initialization
    this.setBreadcrumbs(this.activatedRoute.root); // Manually trigger on page reload
  }

  private setBreadcrumbs(route: ActivatedRoute | null, url: string = '') {
    let breadcrumbs: { label: string; link: string }[] = [];

    while (route) {
      if (route.snapshot.url.length > 0) {
        const routePath = route.snapshot.url
          .map((segment) => segment.path)
          .join('/');

        const routeParams = route.snapshot.params;
        if (routeParams['name'] && routeParams['customerId']) {
          breadcrumbs.push({
            label: routeParams['name'], // Customer name
            link: `${url}/${routeParams['name']}/${routeParams['customerId']}`,
          });
        } else {
          breadcrumbs.push({
            label: routePath,
            link: `${url}/${routePath}`,
          });
        }
      }
      route = route.firstChild;
    }

    this.breadcrumbsSubject.next(breadcrumbs);
  }
}
