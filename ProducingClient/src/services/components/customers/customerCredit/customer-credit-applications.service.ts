import { Injectable } from '@angular/core';
import { BehaviorSubject, catchError, Observable, of, shareReplay, tap } from 'rxjs';
import { CreateCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/createCustomerCreditApplicationDto';
import { GetCreditSupplierReferenceDto } from 'src/DTOs/customers/customerCredit/creditSupplierReference/getCreditSupplierReferenceDto';
import { GetCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/getCustomerCreditApplicationDto';
import { CreditApplicationQueryParameters } from 'src/DTOs/customers/customerCredit/queryParameters/creditApplicationQueryParameters';
import { UpdateCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/updateCustomerCreditApplicationDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CustomerCreditApplicationsService {
  private readonly apiUrl = 'CustomerCreditApplications';
  private readonly pagedCache = new Map<string, PaginatedResult<GetCustomerCreditApplicationDto>>();

  private applicationsSubject = new BehaviorSubject<GetCustomerCreditApplicationDto[]>([]);
  private totalCountSubject = new BehaviorSubject<number>(0);
  private loadingSubject = new BehaviorSubject<boolean>(false);

  applications$ = this.applicationsSubject.asObservable();
  totalCount$ = this.totalCountSubject.asObservable();
  loading$ = this.loadingSubject.asObservable();

  constructor(private apiService: ApiService) { }

  getPaged(
    params: CreditApplicationQueryParameters
  ): Observable<PaginatedResult<GetCustomerCreditApplicationDto>> {
    const key = JSON.stringify(params);

    if (this.pagedCache.has(key)) {
      const cached = this.pagedCache.get(key)!;

      this.applicationsSubject.next([...cached.items]);
      this.totalCountSubject.next(cached.totalCount);
      this.loadingSubject.next(false);

      return of(cached);
    }

    this.loadingSubject.next(true);

    return this.apiService
      .get<PaginatedResult<GetCustomerCreditApplicationDto>>(`${this.apiUrl}/paged`, {
        params: this.apiService.convertToHttpParams(params),
      })
      .pipe(
        tap(res => {
          this.pagedCache.set(key, res);

          this.applicationsSubject.next([...res.items]);
          this.totalCountSubject.next(res.totalCount);
          this.loadingSubject.next(false);
        }),
        catchError((err) => {
          console.error('CreditApplications load error', err);
          this.loadingSubject.next(false);
          return of({ items: [], totalCount: 0 } as PaginatedResult<GetCustomerCreditApplicationDto>);
        }),
        shareReplay(1)
      );
  }

  invalidateCache(): void {
    this.pagedCache.clear();
  }

  getCreditApplicationById(id: number): Observable<GetCustomerCreditApplicationDto> {
    return this.apiService.get<GetCustomerCreditApplicationDto>(`${this.apiUrl}/${id}`);
  }

  createCreditApplication(
    dto: CreateCustomerCreditApplicationDto
  ): Observable<number> {
    return this.apiService.post<number, CreateCustomerCreditApplicationDto>(
      this.apiUrl,
      dto
    );
  }

  updateCreditApplication(
    id: number,
    dto: UpdateCustomerCreditApplicationDto
  ): Observable<void> {
    return this.apiService.put<void, UpdateCustomerCreditApplicationDto>(
      `${this.apiUrl}/${id}`,
      dto
    );
  }

  deleteCreditApplication(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${id}`);
  }

  updateStatus(id: number, statusId: number): Observable<void> {
    return this.apiService.patch<void, { statusId: number }>(
      `${this.apiUrl}/${id}/status`,
      { statusId }
    );
  }

  getSupplierReferences(creditAppId: number): Observable<GetCreditSupplierReferenceDto[]> {
    return this.apiService.get<GetCreditSupplierReferenceDto[]>(
      `${this.apiUrl}/${creditAppId}/SupplierReferences`
    );
  }
}