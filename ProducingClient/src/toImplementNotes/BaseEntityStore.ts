/**
 * UNIVERSAL BASE STORE FOR ALL ENTITIES
 * -------------------------------------
 * Provides:
 *  - BehaviorSubject state store
 *  - Paging cache (Map<key, PaginatedResult>)
 *  - Non-paged cache (full list)
 *  - add/update/delete operations
 *  - invalidate logic
 *  - unified observable streams
 *  - shareReplay protection
 */

import { BehaviorSubject, Observable, of } from 'rxjs';
import { tap, shareReplay, catchError } from 'rxjs/operators';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

export abstract class BaseEntityStore<T extends { id: number | string }> {
    /** URL path implemented by child service */
    protected abstract path: string;

    constructor(protected api: ApiService) { }

    // -----------------------------
    // 🔵 Reactive Store
    // -----------------------------
    private itemsSubject = new BehaviorSubject<T[]>([]);
    items$ = this.itemsSubject.asObservable();

    private loadingSubject = new BehaviorSubject<boolean>(false);
    loading$ = this.loadingSubject.asObservable();

    private totalCountSubject = new BehaviorSubject<number>(0);
    totalCount$ = this.totalCountSubject.asObservable();


    // -----------------------------
    // 🟣 Cache
    // -----------------------------
    private fullCache$?: Observable<T[]>;
    private pagedCache = new Map<string, PaginatedResult<T>>();


    // -----------------------------
    // 🟡 Utility: push to store
    // -----------------------------
    protected setItems(list: T[]): void {
        this.itemsSubject.next(list);
        this.totalCountSubject.next(list.length);
    }


    // -----------------------------
    // 🟢 GET ALL (cached)
    // -----------------------------
    getAll(): Observable<T[]> {
        if (!this.fullCache$) {
            this.loadingSubject.next(true);
            this.fullCache$ = this.api.get<T[]>(this.path).pipe(
                tap(list => {
                    this.setItems(list);
                    this.loadingSubject.next(false);
                }),
                shareReplay(1),
                catchError(err => {
                    console.error(`${this.path} load error`, err);
                    this.loadingSubject.next(false);
                    return of([]);
                })
            );
        }
        return this.fullCache$;
    }


    // -----------------------------
    // 🔵 GET PAGED
    // -----------------------------
    getPaged(params: any): Observable<PaginatedResult<T>> {
        const key = JSON.stringify(params);

        // Return cached page if exists
        if (this.pagedCache.has(key)) {
            const cached = this.pagedCache.get(key)!;
            this.itemsSubject.next(cached.items);
            this.totalCountSubject.next(cached.totalCount);
            return of(cached);
        }

        this.loadingSubject.next(true);

        return this.api.get<PaginatedResult<T>>(`${this.path}/paged`, {
            params: this.api.convertToHttpParams(params)
        }).pipe(
            tap(res => {
                this.pagedCache.set(key, res);
                this.itemsSubject.next(res.items);
                this.totalCountSubject.next(res.totalCount);
                this.loadingSubject.next(false);
            }),
            catchError(err => {
                console.error(`${this.path} paged load error`, err);
                this.loadingSubject.next(false);
                return of({ items: [], totalCount: 0 } as PaginatedResult<T>);
            }),
            shareReplay(1)
        );
    }


    // -----------------------------
    // 🔴 INVALIDATE CACHE
    // -----------------------------
    invalidateCache(): void {
        this.fullCache$ = undefined;
        this.pagedCache.clear();
    }


    // -----------------------------
    // 🟠 ADD ENTITY
    // -----------------------------
    addToStore(entity: T): void {
        const curr = this.itemsSubject.value;
        this.itemsSubject.next([entity, ...curr]);
        this.totalCountSubject.next(this.totalCountSubject.value + 1);
        this.invalidateCache();
    }


    // -----------------------------
    // 🟡 UPDATE ENTITY
    // -----------------------------
    updateInStore(entity: T): void {
        const curr = this.itemsSubject.value.map(item =>
            item.id === entity.id ? entity : item
        );
        this.itemsSubject.next(curr);
        this.invalidateCache();
    }


    // -----------------------------
    // 🟤 DELETE ENTITY
    // -----------------------------
    removeFromStore(id: number | string): void {
        const curr = this.itemsSubject.value.filter(i => i.id !== id);
        this.itemsSubject.next(curr);
        this.totalCountSubject.next(curr.length);
        this.invalidateCache();
    }
}

//Usage Example
// @Injectable({ providedIn: 'root' })
// export class CustomerService extends BaseEntityStore<GetCustomerDto> {
//   protected override path = 'Customers';

//   constructor(api: ApiService) {
//     super(api);
//   }

//   createCustomer(dto: CreateCustomerDto) {
//     return this.api.post<GetCustomerDto, CreateCustomerDto>(this.path, dto)
//       .pipe(
//         tap(created => this.addToStore(created))
//       );
//   }

//   updateCustomer(id: number, dto: UpdateCustomerDto) {
//     return this.api.put<GetCustomerDto, UpdateCustomerDto>(`${this.path}/${id}`, dto)
//       .pipe(tap(updated => this.updateInStore(updated)));
//   }

//   deleteCustomer(id: number) {
//     return this.api.delete(`${this.path}/${id}`)
//       .pipe(tap(() => this.removeFromStore(id)));
//   }
// }
