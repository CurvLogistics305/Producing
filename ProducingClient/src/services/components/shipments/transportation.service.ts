import { Injectable } from '@angular/core';
import { BehaviorSubject, catchError, Observable, of, shareReplay, tap } from 'rxjs';
import { CreateTransportationDto } from 'src/DTOs/shipments/transportation/createTransportationDto';
import { GetTransportationDto } from 'src/DTOs/shipments/transportation/getTransportationDto';
import { UpdateTransportationDto } from 'src/DTOs/shipments/transportation/updateTransportationDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TransportationService {
  private readonly path = 'Transportations';

  // --- Optional reactive storage like CarrierService ---
  private transportationsSubject = new BehaviorSubject<GetTransportationDto[]>([]);
  private loadingSubject = new BehaviorSubject<boolean>(false);

  transportations$ = this.transportationsSubject.asObservable();
  loading$ = this.loadingSubject.asObservable();

  private cache = new Map<number, GetTransportationDto>();

  constructor(private apiService: ApiService) { }

  getTransportationById(id: number): Observable<GetTransportationDto> {

    if (this.cache.has(id)) {
      return of(this.cache.get(id)!);
    }

    return this.apiService.get<GetTransportationDto>(`${this.path}/${id}`).pipe(
      tap(t => this.cache.set(id, t))
    );
  }

  getAllTransportations(): Observable<GetTransportationDto[]> {

    // If already loaded, return subject (like CarrierService)
    if (this.transportationsSubject.value.length > 0) {
      return this.transportations$;
    }

    this.loadingSubject.next(true);

    return this.apiService.get<GetTransportationDto[]>(this.path).pipe(
      tap(list => {
        this.transportationsSubject.next(list);
        this.loadingSubject.next(false);
      }),
      catchError(err => {
        this.loadingSubject.next(false);
        console.error('Transportations load error', err);
        return of([]);
      }),
      shareReplay(1)
    );
  }

  createTransportation(dto: CreateTransportationDto): Observable<number> {
    return this.apiService.post<number, CreateTransportationDto>(this.path, dto).pipe(
      tap(id => {
        // Optionally update local store
        // (requires backend to return full DTO)
      })
    );
  }

  updateTransportation(id: number, dto: UpdateTransportationDto): Observable<void> {
    return this.apiService.put<void, UpdateTransportationDto>(`${this.path}/${id}`, dto).pipe(
      tap(() => {
        // Optional: remove from cache so next call refreshes
        this.cache.delete(id);
      })
    );
  }

  deleteTransportation(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`).pipe(
      tap(() => {
        this.cache.delete(id);

        const filtered = this.transportationsSubject.value.filter(x => x.transportationId !== id);
        this.transportationsSubject.next(filtered);
      })
    );
  }

  // Optional helper for UI
  addToLocalList(t: GetTransportationDto): void {
    const current = this.transportationsSubject.value;
    this.transportationsSubject.next([t, ...current]);
  }

  invalidateCache(): void {
    this.cache.clear();
  }
}