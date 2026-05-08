import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, UrlTree, Router } from '@angular/router';
import { map, Observable, take } from 'rxjs';
import { AuthService } from 'src/services/auth/auth.service';

@Injectable({
    providedIn: 'root'
})
export class AuthGuard implements CanActivate {

    constructor(
        private authService: AuthService,
        private router: Router
    ) { }

    canActivate(
        route: ActivatedRouteSnapshot,
        state: RouterStateSnapshot
    ): Observable<boolean | UrlTree> | boolean | UrlTree {

        if (this.authService.isAuthenticated()) {
            return true;
        }

        // If not authenticated, try to restore using refresh token.
        return this.authService.tryRestoreSession().pipe(
            map(ok => ok ? true : this.router.createUrlTree(['/login'])),
            take(1)
        );
    }
    // canActivate(
    //     route: ActivatedRouteSnapshot,
    //     state: RouterStateSnapshot
    // ): boolean | UrlTree {

    //     if (!this.authService.isAuthenticated()) {
    //         return this.router.createUrlTree(['/login']);
    //     }

    //     const roles = route.data['roles'] as string[] | undefined;

    //     if (!roles || this.hasAnyRole(roles)) {
    //         return true;
    //     }

    //     // Optional: redirect unauthorized users elsewhere
    //     //NOTE: CREATE UNAUTHORIZED SCREEN
    //     // return this.router.createUrlTree(['/unauthorized']);

    //     return this.router.createUrlTree(['/home']);
    // }

    private hasAnyRole(roles: string[]): boolean {
        return roles.some(role => this.authService.hasRole(role));
    }
}
// export class AuthGuard implements CanActivate {

//     constructor(private authService: AuthService, private router: Router) { }

//     canActivate(
//         route: ActivatedRouteSnapshot,
//         state: RouterStateSnapshot
//     ): Observable<boolean> | Promise<boolean> | boolean {
//         const roles = route.data['roles'] as Array<string>;
//         if (this.authService.isAuthenticated() && (!roles || this.hasAnyRole(roles))) {
//             return true;
//         } else {
//             this.router.navigate(['/login']);
//             return false;
//         }
//     }

//     private hasAnyRole(roles: string[]): boolean {
//         for (const role of roles) {
//             if (this.authService.hasRole(role)) {
//                 return true;
//             }
//         }
//         return false;
//     }
// }