import { Injectable } from '@angular/core';
import { BehaviorSubject, catchError, distinctUntilChanged, merge, Observable, of, shareReplay, tap } from 'rxjs';
import { CreateCarrierDto } from 'src/DTOs/carriers/createCarrierDto';
import { CreateCompleteCarrierDto } from 'src/DTOs/carriers/createCompleteCarrierDto';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { CarrierQueryParameters } from 'src/DTOs/carriers/queryParameters/carrierQueryParameters';
import { UpdateCarrierDto } from 'src/DTOs/carriers/updateCarrierDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CarrierService {
  private readonly path = 'Carriers';
  private readonly pagedCache = new Map<string, PaginatedResult<GetCarrierDto>>();

  private allCarriersCache$?: Observable<GetCarrierDto[]>;

  // Reactive store
  private carriersSubject = new BehaviorSubject<GetCarrierDto[]>([]);
  private totalCountSubject = new BehaviorSubject<number>(0);
  private loadingSubject = new BehaviorSubject<boolean>(false);

  carriers$ = this.carriersSubject.asObservable();
  totalCount$ = this.totalCountSubject.asObservable();
  loading$ = this.loadingSubject.asObservable();

  constructor(private apiService: ApiService) { }

  // getAllCarriers(): Observable<GetCarrierDto[]> {
  //   return this.apiService.get<GetCarrierDto[]>(this.path);
  // }
  // getAllCarriers(): Observable<GetCarrierDto[]> {
  //   const current = this.carriersSubject.value;
  //   if (current && current.length > 0) {
  //     // Already have carriers loaded, return BehaviorSubject as Observable
  //     return this.carriers$;
  //   }

  //   return this.apiService.get<GetCarrierDto[]>(this.path).pipe(
  //     tap(list => this.setCarriers(list))
  //   );
  // }
  getAllCarriers(): Observable<GetCarrierDto[]> {
    if (!this.allCarriersCache$) {
      this.loadingSubject.next(true);
      this.allCarriersCache$ = this.apiService.get<GetCarrierDto[]>(this.path).pipe(
        tap(list => {
          this.setCarriers(list);
          this.loadingSubject.next(false);
        }),
        shareReplay(1),
        catchError(err => {
          console.error('Carrier load error', err);
          this.loadingSubject.next(false);
          return of([]);
        })
      );
    }

    return merge(this.allCarriersCache$, this.carriers$).pipe(
      distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b))
    );
  }

  getPagedCarriers(params: CarrierQueryParameters): Observable<PaginatedResult<GetCarrierDto>> {
    const key = JSON.stringify(params);
    // if (this.pagedCache.has(key)) {
    //   const cached = this.pagedCache.get(key)!;
    //   this.carriersSubject.next(cached.items);
    //   this.totalCountSubject.next(cached.totalCount);
    //   return of(cached);
    // }
    if (this.pagedCache.has(key)) {
      const cached = this.pagedCache.get(key)!;
      this.carriersSubject.next([...cached.items]);
      this.totalCountSubject.next(cached.totalCount);
      return of(cached);
    }

    this.loadingSubject.next(true);
    return this.apiService
      .get<PaginatedResult<GetCarrierDto>>(`${this.path}/paged`, {
        params: this.apiService.convertToHttpParams(params),
      })
      .pipe(
        // tap(res => {
        //   this.pagedCache.set(key, res);
        //   this.carriersSubject.next(res.items);
        //   this.totalCountSubject.next(res.totalCount);
        //   this.loadingSubject.next(false);
        // }),
        tap(res => {
          this.pagedCache.set(key, res);
          this.carriersSubject.next([...res.items]);
          this.totalCountSubject.next(res.totalCount);
          this.loadingSubject.next(false);
        }),
        catchError(err => {
          this.loadingSubject.next(false);
          console.error('Carrier load error', err);
          return of({ items: [], totalCount: 0 } as PaginatedResult<GetCarrierDto>);
        }),
        shareReplay(1)
      );
  }

  invalidateCache(): void {
    this.pagedCache.clear();
  }

  setCarriers(list: GetCarrierDto[]): void {
    this.carriersSubject.next(list);
    this.totalCountSubject.next(list.length);
  }

  addCarrierToList(newCarrier: GetCarrierDto): void {
    const current = this.carriersSubject.value;

    const updatedList = [newCarrier, ...current];
    this.carriersSubject.next(updatedList);
    this.totalCountSubject.next(updatedList.length);

    this.invalidateCache();
    this.allCarriersCache$ = undefined; // Force refresh if needed
  }

  getCarrierById(carrierId: number): Observable<GetCarrierDto> {
    return this.apiService.get<GetCarrierDto>(`${this.path}/${carrierId}`);
  }

  createCarrier(carrier: CreateCarrierDto): Observable<number> {
    return this.apiService.post<number, CreateCarrierDto>(this.path, carrier);
  }

  updateCarrier(carrierId: number, carrier: UpdateCarrierDto): Observable<void> {
    return this.apiService.put<void, UpdateCarrierDto>(`${this.path}/${carrierId}`, carrier);
  }

  deleteCarrier(carrierId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${carrierId}`);
  }

  createCompleteCarrier(
    completeCarrierDto: CreateCompleteCarrierDto
  ): Observable<GetCarrierDto> {
    return this.apiService.post<GetCarrierDto, CreateCompleteCarrierDto>(
      `${this.path}/CreateCompleteCarrier`,
      completeCarrierDto
    );
  }
}

// getPagedCarriers(params: CarrierQueryParameters): Observable<PaginatedResult<GetCarrierDto>> {
//   return this.apiService.get<PaginatedResult<GetCarrierDto>>(
//     `${this.path}/paged`,
//     { params: this.apiService.convertToHttpParams(params) }
//   );
// }

//Subject based stream
// getPagedCarriers(params: CarrierQueryParameters): Observable<PaginatedResult<GetCarrierDto>> {
//   const key = JSON.stringify(params);

//   // quick cache to prevent identical double-requests (optional)
//   if (this.pagedCache.has(key)) return of(this.pagedCache.get(key)!);

//   return this.apiService
//     .get<PaginatedResult<GetCarrierDto>>(`${this.path}/paged`, {
//       params: this.apiService.convertToHttpParams(params),
//     })
//     .pipe(
//       tap(res => this.pagedCache.set(key, res)),
//       shareReplay(1)
//     );
// }