import { Injectable } from '@angular/core';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { BehaviorSubject, catchError, distinctUntilChanged, filter, first, map, merge, Observable, of, shareReplay, skip, Subscription, tap } from 'rxjs';
import { CreateCompleteCustomerDto } from 'src/DTOs/customers/createCompleteCustomerDto';
import { BalanceValidationResult } from 'src/DTOs/customers/customerCredit/creditBalance/balanceValidationResult';
import { GetCustomerBalanceDto } from 'src/DTOs/customers/customerCredit/creditBalance/getCustomerBalanceDto';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { CustomerQueryParameters } from 'src/DTOs/customers/queryParameters/customerQueryParameters';
import { UpdateCustomerDto } from 'src/DTOs/customers/updateCustomerDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

//NOTE: Implement base entity store to implement to entity services for reactive stores
@Injectable({
  providedIn: 'root',
})
export class CustomerService {
  private readonly path = 'Customers';
  private readonly pagedCache = new Map<string, PaginatedResult<GetCustomerDto>>();

  private allCustomersCache$?: Observable<GetCustomerDto[]>;

  // private customersByRoleCache = new Map<string, Observable<GetCustomerDto[]>>();
  private rolesLoaded = new Set<string>();

  // Reactive store
  private customersSubject = new BehaviorSubject<GetCustomerDto[]>([]);
  private totalCountSubject = new BehaviorSubject<number>(0);
  private loadingSubject = new BehaviorSubject<boolean>(false);

  customers$ = this.customersSubject.asObservable();
  totalCount$ = this.totalCountSubject.asObservable();
  loading$ = this.loadingSubject.asObservable();

  constructor(private apiService: ApiService) { }

  getCustomerById(customerId: number): Observable<GetCustomerDto> {
    return this.apiService.get<GetCustomerDto>(`${this.path}/${customerId}`);
  }

  getPagedCustomers(params: CustomerQueryParameters): Observable<PaginatedResult<GetCustomerDto>> {
    const key = JSON.stringify(params);

    if (this.pagedCache.has(key)) {
      const cached = this.pagedCache.get(key)!;

      this.customersSubject.next([...cached.items]);
      this.totalCountSubject.next(cached.totalCount);

      return of(cached);
    }

    this.loadingSubject.next(true);

    return this.apiService
      .get<PaginatedResult<GetCustomerDto>>(`${this.path}/paged`, {
        params: this.apiService.convertToHttpParams(params),
      })
      .pipe(
        tap(res => {
          this.pagedCache.set(key, res);

          this.customersSubject.next([...res.items]);
          this.totalCountSubject.next(res.totalCount);
          this.loadingSubject.next(false);
        }),
        catchError(err => {
          this.loadingSubject.next(false);
          console.error('Customer load error', err);
          return of({ items: [], totalCount: 0 } as PaginatedResult<GetCustomerDto>);
        }),
        shareReplay(1)
      );
  }

  getPagedShippers(params: CustomerQueryParameters): Observable<PaginatedResult<GetCustomerDto>> {
    const key = 'shippers_' + JSON.stringify(params);

    if (this.pagedCache.has(key)) {
      const cached = this.pagedCache.get(key)!;

      this.loadingSubject.next(false);

      this.customersSubject.next([...cached.items]);
      this.totalCountSubject.next(cached.totalCount);
      return of(cached);
    }

    this.loadingSubject.next(true);

    return this.apiService
      .get<PaginatedResult<GetCustomerDto>>(`${this.path}/pagedShippers`, {
        params: this.apiService.convertToHttpParams(params),
      })
      .pipe(
        tap(res => {
          this.pagedCache.set(key, res);
          this.customersSubject.next([...res.items]);
          this.totalCountSubject.next(res.totalCount);
          this.loadingSubject.next(false);
        }),
        catchError(err => {
          console.error('Shippers load error', err);
          this.loadingSubject.next(false);
          return of({ items: [], totalCount: 0 } as PaginatedResult<GetCustomerDto>);
        }),
        shareReplay(1)
      );
  }

  getPagedGrowers(params: CustomerQueryParameters): Observable<PaginatedResult<GetCustomerDto>> {
    const key = 'growers' + JSON.stringify(params);

    if (this.pagedCache.has(key)) {
      const cached = this.pagedCache.get(key)!;

      this.loadingSubject.next(false);

      this.customersSubject.next([...cached.items]);
      this.totalCountSubject.next(cached.totalCount);
      return of(cached);
    }

    this.loadingSubject.next(true);

    return this.apiService
      .get<PaginatedResult<GetCustomerDto>>(`${this.path}/pagedGrowers`, {
        params: this.apiService.convertToHttpParams(params),
      })
      .pipe(
        tap(res => {
          this.pagedCache.set(key, res);
          this.customersSubject.next([...res.items]);
          this.totalCountSubject.next(res.totalCount);
          this.loadingSubject.next(false);
        }),
        catchError(err => {
          console.error('Growers load error', err);
          this.loadingSubject.next(false);
          return of({ items: [], totalCount: 0 } as PaginatedResult<GetCustomerDto>);
        }),
        shareReplay(1)
      );
  }

  invalidateCustomerCaches(): void {
    // this.customersByRoleCache.clear();
    this.rolesLoaded.clear();
    this.allCustomersCache$ = undefined;
  }

  invalidateCache(): void {
    this.pagedCache.clear();
  }

  setCustomers(list: GetCustomerDto[]): void {
    this.customersSubject.next(list);
    this.totalCountSubject.next(list.length);
  }

  addCustomerToList(newCustomer: GetCustomerDto): void {
    const current = this.customersSubject.value;

    const updatedList = [newCustomer, ...current];

    this.customersSubject.next(updatedList);
    this.totalCountSubject.next(updatedList.length);

    this.invalidateCache();
    this.allCustomersCache$ = undefined;
  }

  //Mainly associated for customer-dropdown or other components that need role specific customers
  resetForNavigation(): void {
    // Clear the roles loaded flag when navigating between major sections
    this.rolesLoaded.clear();
    // Optionally clear other caches
    this.allCustomersCache$ = undefined;
    // Don't clear customersSubject immediately as other components might need it
  }

  // Modify getCustomers method to be more robust:
  getCustomers(roles?: number[]): Observable<GetCustomerDto[]> {

    if (!roles || roles.length === 0) {
      return this.getAllCustomers();
    }

    const key = roles.slice().sort().join(',');

    // Always check if we actually have data for these roles
    const currentCustomers = this.customersSubject.value;
    const hasDataForRoles = currentCustomers.some(c =>
      (c.roleIds ?? []).some(roleId => roles.includes(roleId))
    );

    // If we have the flag but no data, clear the flag and reload
    if (this.rolesLoaded.has(key) && !hasDataForRoles) {
      console.log('Roles marked as loaded but no data found, reloading...');
      this.rolesLoaded.delete(key);
    }

    if (!this.rolesLoaded.has(key)) {
      this.rolesLoaded.add(key);
      this.loadingSubject.next(true);

      // Make the API call and update the store
      this.apiService
        .get<GetCustomerDto[]>(`${this.path}/by-roles`, {
          params: this.apiService.convertToHttpParams({ roles })
        })
        .subscribe({
          next: (list) => {
            const current = this.customersSubject.value;

            // merge without duplicates
            const merged = [
              ...list,
              ...current.filter(
                c => !list.some(l => l.customerId === c.customerId)
              )
            ];

            this.customersSubject.next(merged);
            this.totalCountSubject.next(merged.length);
            this.loadingSubject.next(false);
          },
          error: (err) => {
            console.error('Error loading customers by roles:', err);
            this.loadingSubject.next(false);
            this.rolesLoaded.delete(key);
          }
        });
    }

    // Return filtered stream
    return this.customers$.pipe(
      map(customers =>
        customers.filter(c =>
          (c.roleIds ?? []).some(roleId => roles.includes(roleId))
        )
      ),
      distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b))
    );
  }

  //API
  getAllCustomers(): Observable<GetCustomerDto[]> {
    if (!this.allCustomersCache$) {
      this.loadingSubject.next(true);
      this.allCustomersCache$ = this.apiService.get<GetCustomerDto[]>(this.path).pipe(
        tap(list => {
          this.setCustomers(list);
          this.loadingSubject.next(false);
        }),
        shareReplay(1),
        catchError(err => {
          console.error('Customer load error', err);
          this.loadingSubject.next(false);
          return of([]);
        })
      );
    }

    // return this.allCustomersCache$;
    return merge(this.allCustomersCache$, this.customers$).pipe(
      distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b))
    );
  }

  updateCustomer(
    customerId: number,
    customerDto: UpdateCustomerDto
  ): Observable<void> {
    return this.apiService
      .put<void, UpdateCustomerDto>(`${this.path}/${customerId}`, customerDto)
      .pipe(
        tap(() => {
          // Invalidate ALL customer-related caches
          this.invalidateCustomerCaches();
          this.invalidateCache();
        })
      );
  }

  deleteCustomer(customerId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${customerId}`);
  }

  createCompleteCustomer(
    completeCustomerDto: CreateCompleteCustomerDto
  ): Observable<GetCustomerDto> {
    return this.apiService.post<GetCustomerDto, CreateCompleteCustomerDto>(
      `${this.path}/CreateCompleteCustomer`,
      completeCustomerDto
    );
  }

  // -------------------------------
  // CUSTOMER BALANCE
  // -------------------------------

  getBalance(customerId: number): Observable<GetCustomerBalanceDto> {
    return this.apiService.get<GetCustomerBalanceDto>(
      `${this.path}/${customerId}/balance`
    );
  }

  canAfford(
    customerId: number,
    amount: number
  ): Observable<BalanceValidationResult> {
    return this.apiService.get<BalanceValidationResult>(
      `${this.path}/${customerId}/can-afford`,
      {
        params: this.apiService.convertToHttpParams({ amount })
      }
    );
  }

  getAllEmails(customerId: number): Observable<GetEmailDto[]> {
    return this.apiService.get<GetEmailDto[]>(`${this.path}/${customerId}/all-emails`);
  }
}

// getCustomers(roles?: number[]): Observable<GetCustomerDto[]> {

//   if (!roles || roles.length === 0) {
//     return this.getAllCustomers();
//   }

//   const key = roles.slice().sort().join(',');

//   // Seed store ONCE per role combination
//   if (!this.rolesLoaded.has(key)) {
//     this.rolesLoaded.add(key);

//     this.loadingSubject.next(true);

//     this.apiService
//       .get<GetCustomerDto[]>(`${this.path}/by-roles`, {
//         params: this.apiService.convertToHttpParams({ roles })
//       })
//       .subscribe({
//         next: (list) => {
//           const current = this.customersSubject.value;

//           // merge without duplicates
//           const merged = [
//             ...list,
//             ...current.filter(
//               c => !list.some(l => l.customerId === c.customerId)
//             )
//           ];

//           this.customersSubject.next(merged);
//           this.totalCountSubject.next(merged.length);
//           this.loadingSubject.next(false);
//         },
//         error: () => {
//           this.loadingSubject.next(false);
//         }
//       });
//   }

//   // Reactive role-filtered stream
//   return this.customers$.pipe(
//     map(customers =>
//       customers.filter(c =>
//         (c.roleIds ?? []).some(roleId => roles.includes(roleId))
//       )
//     ),
//     distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b))
//   );
// }
