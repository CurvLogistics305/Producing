import { Injectable } from '@angular/core';
import {
    HttpRequest,
    HttpHandler,
    HttpEvent,
    HttpInterceptor,
    HttpErrorResponse
} from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, filter, switchMap, take, throwError } from 'rxjs';
import { AuthService } from '../services/auth/auth.service';

@Injectable()
export class TokenInterceptor implements HttpInterceptor {
    private isRefreshing = false;
    private refreshTokenSubject = new BehaviorSubject<string | null>(null);

    constructor(private authService: AuthService) { }

    intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
        const token = this.authService.getToken();

        if (token) {
            req = req.clone({
                setHeaders: {
                    Authorization: `Bearer ${token}`
                }
            });
        }

        return next.handle(req).pipe(
            catchError((error: HttpErrorResponse) => {
                if (error.status === 401) {
                    if (!this.isRefreshing) {
                        this.isRefreshing = true;
                        this.refreshTokenSubject.next(null);

                        const refreshToken = this.authService.getRefreshToken();
                        if (!refreshToken) {
                            this.authService.logout();
                            return throwError(() => error);
                        }

                        return this.authService.refreshToken().pipe(
                            switchMap(res => {
                                this.isRefreshing = false;
                                this.refreshTokenSubject.next(res.token);

                                return next.handle(
                                    req.clone({
                                        setHeaders: { Authorization: `Bearer ${res.token}` }
                                    })
                                );
                            }),
                            catchError(err => {
                                this.isRefreshing = false;
                                this.authService.logout();
                                return throwError(() => err);
                            })
                        );
                    }

                    return this.refreshTokenSubject.pipe(
                        filter(token => token !== null),
                        take(1),
                        switchMap(token =>
                            next.handle(
                                req.clone({
                                    setHeaders: { Authorization: `Bearer ${token}` }
                                })
                            )
                        )
                    );
                    // 🔑 Call refresh WITHOUT arguments
                    // return this.authService.refreshToken().pipe(
                    //     switchMap((res) => {
                    //         if (res?.token) {
                    //             // Tokens already saved in AuthService.handleRefreshSuccess
                    //             const newReq = req.clone({
                    //                 setHeaders: {
                    //                     Authorization: `Bearer ${res.token}`
                    //                 }
                    //             });
                    //             return next.handle(newReq);
                    //         }

                    //         // No token in response → logout
                    //         this.authService.logout();
                    //         return throwError(() => error);
                    //     }),
                    //     catchError((refreshError) => {
                    //         // Refresh failed → logout
                    //         this.authService.logout();
                    //         return throwError(() => refreshError);
                    //     })
                    // );
                }

                if (error.status === 403) {
                    console.error('Access denied - insufficient permissions');
                }

                return throwError(() => error);
            })
        );
    }
}
//STABLE
// @Injectable()
// export class TokenInterceptor implements HttpInterceptor {
//     constructor(private authService: AuthService) { }

//     intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
//         const token = this.authService.getToken();
//         if (token) {
//             req = req.clone({
//                 setHeaders: {
//                     Authorization: `Bearer ${token}`
//                 }
//             });
//         }

//         return next.handle(req).pipe(
//             catchError((error: HttpErrorResponse) => {
//                 if (error.status === 401) {
//                     const refreshToken = this.authService.getRefreshToken();
//                     if (refreshToken) {
//                         return this.authService.refreshToken(refreshToken).pipe(
//                             switchMap((res) => {
//                                 if (res.token) {
//                                     this.authService.saveToken(res.token);
//                                     this.authService.saveRefreshToken(res.refreshToken);
//                                     req = req.clone({
//                                         setHeaders: {
//                                             Authorization: `Bearer ${res.token}`
//                                         }
//                                     });
//                                     return next.handle(req);
//                                 }
//                                 return throwError(() => error);
//                             }),
//                             catchError((refreshError) => {
//                                 this.authService.logout();
//                                 return throwError(() => refreshError);
//                             })
//                         );
//                     } else {
//                         this.authService.logout();
//                     }
//                 } else if (error.status === 403) {
//                     //NOTE duhet me bo redirect
//                     // Handle 403 Forbidden
//                     console.error('Access denied - insufficient permissions');
//                     // Add any additional logic here, such as redirecting to a different page
//                 }

//                 return throwError(() => error);
//             })
//         );
//     }
// }

//@Injectable()
// export class TokenInterceptor implements HttpInterceptor {
//     constructor(private authService: AuthService) { }

//     intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
//         const token = this.authService.getToken();
//         if (token) {
//             req = req.clone({
//                 setHeaders: {
//                     Authorization: `Bearer ${token}`
//                 }
//             });
//         }

//         return next.handle(req).pipe(
//             catchError((error: HttpErrorResponse) => {
//                 if (error.status === 401) {
//                     const refreshToken = this.authService.getRefreshToken();
//                     if (refreshToken) {
//                         return this.authService.refreshToken(refreshToken).pipe(
//                             switchMap((res) => {
//                                 if (res.token) {
//                                     this.authService.saveToken(res.token);
//                                     this.authService.saveRefreshToken(res.refreshToken);
//                                     req = req.clone({
//                                         setHeaders: {
//                                             Authorization: `Bearer ${res.token}`
//                                         }
//                                     });
//                                     return next.handle(req);
//                                 }
//                                 return throwError(() => error);
//                             }),
//                             catchError((refreshError) => {
//                                 this.authService.logout();
//                                 return throwError(() => refreshError);
//                             })
//                         );
//                     } else {
//                         this.authService.logout();
//                     }
//                 } else if (error.status === 403) {
//                     // Handle 403 Forbidden
//                     console.error('Access denied - insufficient permissions');
//                     // You can add any additional logic here, such as redirecting to a different page

//                     //SHPET NA VYN ME REDIRECT NERROR A DIKU
//                 }

//                 return throwError(() => error);
//             })
//         );
//     }
// }
