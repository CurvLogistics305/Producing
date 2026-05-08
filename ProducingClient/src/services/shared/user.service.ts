import { Injectable, OnDestroy } from '@angular/core';
import { Observable, BehaviorSubject, tap, catchError, throwError, Subject, takeUntil, EMPTY, finalize, of, shareReplay } from 'rxjs';
import { AuthService } from '../auth/auth.service';
import { ApiService } from '../global/api.service';
import { User } from 'src/models/global/user';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UpdateUserDto } from 'src/DTOs/user/updateUserDto';
import { JwtService } from '../auth/jwt.service';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';

@Injectable({
  providedIn: 'root'
})
export class UserService implements OnDestroy {
  private destroy$ = new Subject<void>();
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  private salesPeopleSubject = new BehaviorSubject<GetUserDto[]>([]);
  private totalCountSubject = new BehaviorSubject<number>(0);
  private loadingSubject = new BehaviorSubject<boolean>(false);

  salesPeople$ = this.salesPeopleSubject.asObservable();
  salesPeopleCount$ = this.totalCountSubject.asObservable();
  salesPeopleLoading$ = this.loadingSubject.asObservable();

  private salesPeopleListCache$?: Observable<GetUserDto[]>;

  constructor(private jwtService: JwtService,
    private authService: AuthService,
    private apiService: ApiService) {
    this.authService.isAuthenticated$.pipe(takeUntil(this.destroy$)).subscribe((isAuthenticated) => {
      if (isAuthenticated) {
        this.fetchCurrentUser();
      } else {
        this.currentUserSubject.next(null);
      }
    });
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private fetchCurrentUser(): void {
    // if (this.currentUserSubject.value) return;
    if (!this.authService.isAuthenticated()) {
      this.currentUserSubject.next(null);
      return;
    }

    const userIdFromToken = this.authService.getToken() ? this.jwtService.getUserId() : null;

    if (userIdFromToken) {
      this.apiService.get<User>('users/current').pipe(
        tap(user => this.currentUserSubject.next({ ...user, userId: userIdFromToken })),
        // catchError(error => {
        //   console.error('Failed to fetch current user:', error);
        //   return throwError(error);
        // })
        // catchError(error => {
        //   this.authService.logout();
        //   return EMPTY;
        // })
        catchError(err => {
          this.currentUserSubject.next(null);
          return EMPTY;
        })
      ).subscribe();
    } else {
      console.error('User ID not found in token.');
    }
  }

  get currentUserValue(): User | null {
    return this.currentUserSubject.value; // Access the cached value synchronously
  }

  getUserAvatar(user: GetUserDto | User): string {
    return user.avatarUrl || user.avatarUrl || 'assets/avatar/user.png';
  }

  getUserById(userId: string): Observable<GetUserDto> {
    return this.apiService.getById<GetUserDto>('users', userId).pipe(
      catchError(error => {
        console.error(`Failed to fetch user with ID: ${userId}`, error);
        return throwError(error);
      })
    );
  }

  hasRole(role: string): boolean {
    const user = this.currentUserSubject.value;

    if (!user?.roles?.length) return false;

    return user.roles.some(
      r => r.toLowerCase() === role.toLowerCase()
    );
  }

  get roles(): string[] {
    return this.currentUserSubject.value?.roles ?? [];
  }

  getAllUsers(): Observable<GetUserDto[]> {
    return this.apiService.get<GetUserDto[]>('users/all').pipe(
      catchError(error => {
        console.error('Failed to fetch users:', error);
        return throwError(error);
      })
    );
  }

  updateUserProfile(userId: string, userProfile: UpdateUserDto): Observable<void> {
    return this.apiService.put<void, UpdateUserDto>(`users/${userId}`, userProfile).pipe(
      catchError((error) => {
        console.error(`Failed to update user profile for ID: ${userId}`, error);
        return throwError(error);
      }),
      tap(() => {
        this.refreshCurrentUser();
      })
    );
  }

  private refreshCurrentUser(): void {
    this.apiService.get<User>('users/current').subscribe({
      next: (user) => {
        this.currentUserSubject.next(user);
        console.log('User data refreshed successfully', user);
      },
      error: (err) => {
        console.error('Failed to refresh current user data', err);
      },
    });
  }

  getPagedSalesPeople(params: any): Observable<PaginatedResult<GetUserDto>> {
    this.loadingSubject.next(true);

    return this.apiService
      .get<PaginatedResult<GetUserDto>>(`users/sales-people/paged`, {
        params: this.apiService.convertToHttpParams(params)
      })
      .pipe(
        tap(res => {
          this.salesPeopleSubject.next(res.items);
          this.totalCountSubject.next(res.totalCount);
        }),
        finalize(() => this.loadingSubject.next(false)),
        catchError(() => {
          this.salesPeopleSubject.next([]);
          this.totalCountSubject.next(0);
          this.loadingSubject.next(false);
          return of({ items: [], totalCount: 0 });
        })
      );
  }

  getSalesPeople(): Observable<GetUserDto[]> {
    if (!this.salesPeopleListCache$) {
      this.salesPeopleListCache$ = this.apiService
        .get<GetUserDto[]>('users/sales-people')
        .pipe(
          shareReplay(1),
          catchError(err => {
            console.error('Failed to load sales people', err);
            this.salesPeopleListCache$ = undefined;
            return of([]);
          })
        );
    }

    return this.salesPeopleListCache$;
  }
}

// private fetchCurrentUser(): void {
//   if (!this.currentUserSubject.value) {
//     this.apiService.get<User>('users/current').pipe(
//       tap(user => {
//         const roles = this.authService.getRolesFromToken(); // Use the new method
//         this.currentUserSubject.next({ ...user, roles });
//       }),
//       catchError(error => {
//         console.error('Failed to fetch current user:', error);
//         return throwError(error);
//       })
//     ).subscribe();
//   }
// }