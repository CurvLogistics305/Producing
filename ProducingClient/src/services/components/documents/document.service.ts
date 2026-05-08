import { Injectable } from '@angular/core';
import { BehaviorSubject, catchError, Observable, of, shareReplay, tap } from 'rxjs';
import { CreateDocumentDto } from 'src/DTOs/document/createDocumentDto';
import { GetDocumentDto } from 'src/DTOs/document/getDocumentDto';
import { DocumentQueryParameters } from 'src/DTOs/document/queryParameters/documentQueryParameters';
import { UpdateDocumentDto } from 'src/DTOs/document/updateDocumentDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DocumentService {
  private readonly path = 'Documents';

  private pagedCache = new Map<string, PaginatedResult<GetDocumentDto>>();

  private documentsSubject = new BehaviorSubject<GetDocumentDto[]>([]);
  private totalCountSubject = new BehaviorSubject<number>(0);
  private loadingSubject = new BehaviorSubject<boolean>(false);

  documents$ = this.documentsSubject.asObservable();
  totalCount$ = this.totalCountSubject.asObservable();
  loading$ = this.loadingSubject.asObservable();

  constructor(private apiService: ApiService) { }

  // ============================
  // PAGED
  // ============================
  getPagedDocuments(
    params: DocumentQueryParameters
  ): Observable<PaginatedResult<GetDocumentDto>> {
    const key = JSON.stringify(params);

    if (this.pagedCache.has(key)) {
      const cached = this.pagedCache.get(key)!;

      this.documentsSubject.next([...cached.items]);
      this.totalCountSubject.next(cached.totalCount);

      return of(cached);
    }

    this.loadingSubject.next(true);

    return this.apiService
      .get<PaginatedResult<GetDocumentDto>>(`${this.path}/paged`, {
        params: this.apiService.convertToHttpParams(params),
      })
      .pipe(
        tap((res) => {
          this.pagedCache.set(key, res);

          this.documentsSubject.next([...res.items]);
          this.totalCountSubject.next(res.totalCount);
          this.loadingSubject.next(false);
        }),
        catchError((err) => {
          console.error('Document load error', err);
          this.loadingSubject.next(false);
          return of({ items: [], totalCount: 0 } as PaginatedResult<GetDocumentDto>);
        }),
        shareReplay(1)
      );
  }

  // ============================
  // GET BY ID
  // ============================
  getDocumentById(documentId: number): Observable<GetDocumentDto> {
    return this.apiService.get<GetDocumentDto>(`${this.path}/${documentId}`);
  }

  // ============================
  // CREATE
  // ============================
  createDocument(dto: CreateDocumentDto): Observable<GetDocumentDto> {
    return this.apiService.post<GetDocumentDto, CreateDocumentDto>(this.path, dto);
  }

  // ============================
  // UPDATE
  // ============================
  updateDocument(documentId: number, dto: UpdateDocumentDto): Observable<void> {
    return this.apiService.put<void, UpdateDocumentDto>(`${this.path}/${documentId}`, dto);
  }

  // ============================
  // DELETE
  // ============================
  deleteDocument(documentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${documentId}`);
  }

  // ============================
  // BY USER
  // ============================
  getDocumentsByUserId(userId: string): Observable<GetDocumentDto[]> {
    return this.apiService.get<GetDocumentDto[]>(`${this.path}/by-user/${userId}`);
  }

  // ============================
  // CACHE CONTROL
  // ============================
  invalidateCache(): void {
    this.pagedCache.clear();
    this.documentsSubject.next([]);
    this.totalCountSubject.next(0);
  }
}