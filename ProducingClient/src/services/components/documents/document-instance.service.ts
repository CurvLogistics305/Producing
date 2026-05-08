import { Injectable } from '@angular/core';
import { Observable, of, tap, shareReplay, BehaviorSubject, catchError } from 'rxjs';
import { CreateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/createDocumentInstanceDto';
import { SendDocumentEmailDto } from 'src/DTOs/document/documentInstance/sendDocumentEmailDto';
import { GetDocumentInstanceDto } from 'src/DTOs/document/documentInstance/getDocumentInstanceDto';
import { DocumentInstanceQueryParameters } from 'src/DTOs/document/documentInstance/queryParameters/documentInstanceQueryParameters';
import { UpdateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/updateDocumentInstanceDto';
import { CreateShipperConfirmationsRequestDto } from 'src/models/documents/shipperConfirmation/createShipperConfirmationsRequestDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DocumentInstanceService {
  private readonly path = 'DocumentInstances';
  private readonly cache = new Map<string, PaginatedResult<GetDocumentInstanceDto>>();

  // Reactive store subjects
  private instancesSubject = new BehaviorSubject<GetDocumentInstanceDto[]>([]);
  private totalCountSubject = new BehaviorSubject<number>(0);
  private loadingSubject = new BehaviorSubject<boolean>(false);

  // Exposed observables
  instances$ = this.instancesSubject.asObservable();
  totalCount$ = this.totalCountSubject.asObservable();
  loading$ = this.loadingSubject.asObservable();

  constructor(private api: ApiService) { }

  getPagedInstances(params: DocumentInstanceQueryParameters): Observable<PaginatedResult<GetDocumentInstanceDto>> {
    const key = JSON.stringify(params);
    if (this.cache.has(key)) {
      const cached = this.cache.get(key)!;
      this.instancesSubject.next(cached.items);
      this.totalCountSubject.next(cached.totalCount);
      return of(cached);
    }

    this.loadingSubject.next(true);
    return this.api
      .get<PaginatedResult<GetDocumentInstanceDto>>(`${this.path}/paged`, {
        params: this.api.convertToHttpParams(params),
      })
      .pipe(
        tap(res => {
          this.cache.set(key, res);
          this.instancesSubject.next(res.items);
          this.totalCountSubject.next(res.totalCount);
          this.loadingSubject.next(false);
        }),
        catchError(err => {
          this.loadingSubject.next(false);
          console.error('Error loading document instances', err);
          return of({ items: [], totalCount: 0 } as PaginatedResult<GetDocumentInstanceDto>);
        }),
        shareReplay(1)
      );
  }

  addInstanceToList(newInstance: GetDocumentInstanceDto): void {
    const current = this.instancesSubject.value;
    this.instancesSubject.next([newInstance, ...current]);
    this.totalCountSubject.next(this.totalCountSubject.value + 1);
    this.cache.clear();
  }

  invalidateCache(): void {
    this.cache.clear();
  }

  getById(id: number) {
    return this.api.get<GetDocumentInstanceDto>(`${this.path}/${id}`);
  }

  getByTemplate(templateId: number) {
    return this.api.get<GetDocumentInstanceDto[]>(`${this.path}/by-template/${templateId}`);
  }

  getByOrder(orderId: number) {
    return this.api.get<GetDocumentInstanceDto[]>(`${this.path}/by-order/${orderId}`);
  }

  getByCreditApplication(creditApplicationId: number) {
    this.loadingSubject.next(true);

    return this.api
      .get<GetDocumentInstanceDto[]>(
        `${this.path}/by-credit-application/${creditApplicationId}`
      )
      .pipe(
        tap(docs => {
          this.instancesSubject.next(docs);
          this.totalCountSubject.next(docs.length);
          this.loadingSubject.next(false);
        }),
        catchError(err => {
          console.error(err);
          this.instancesSubject.next([]);
          this.loadingSubject.next(false);
          return of([]);
        })
      );
  }

  create(dto: CreateDocumentInstanceDto) {
    return this.api.post<GetDocumentInstanceDto, CreateDocumentInstanceDto>(this.path, dto);
  }

  update(id: number, dto: UpdateDocumentInstanceDto) {
    return this.api.put<void, UpdateDocumentInstanceDto>(`${this.path}/${id}`, dto);
  }

  delete(id: number) {
    return this.api.delete<void>(`${this.path}/${id}`);
  }

  //SHIPPER SPECIFIC
  createShipperConfirmations(dto: CreateShipperConfirmationsRequestDto) {
    return this.api.post<number[], CreateShipperConfirmationsRequestDto>(
      `${this.path}/shipper-confirmations`,
      dto
    );
  }

  sendEmail(documentInstanceId: number, dto: SendDocumentEmailDto) {
    return this.api.post<void, SendDocumentEmailDto>(`${this.path}/${documentInstanceId}/send-email`, dto);
  }

  previewHtml(templateId: number, dataJson: string) {
    return this.api.post<string, any>(`${this.path}/preview-html?templateId=${templateId}`, dataJson);
  }

  exportPdf(id: number) {
    return this.api.post<string, any>(`${this.path}/${id}/export-pdf`, {});
  }
}

// previewHtml(templateId: number, data: any) {
//   return this.api.post<string, any>(`${this.path}/preview-html?templateId=${templateId}`, data);
// }

// getPagedInstances(params: DocumentInstanceQueryParameters): Observable<PaginatedResult<GetDocumentInstanceDto>> {
//   const key = JSON.stringify(params);
//   if (this.cache.has(key)) return of(this.cache.get(key)!);

//   return this.api
//     .get<PaginatedResult<GetDocumentInstanceDto>>(`${this.path}/paged`, {
//       params: this.api.convertToHttpParams(params),
//     })
//     .pipe(
//       tap(res => this.cache.set(key, res)),
//       shareReplay(1)
//     );
// }