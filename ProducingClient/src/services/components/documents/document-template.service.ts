import { HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, of, tap, shareReplay } from 'rxjs';
import { UpdateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/updateDocumentInstanceDto';
import { CreateDocumentTemplateDto } from 'src/DTOs/document/documentTemplate/createDocumentTemplateDto';
import { GetDocumentTemplateDto } from 'src/DTOs/document/documentTemplate/getDocumentTemplateDto';
import { DocumentTemplateQueryParameters } from 'src/DTOs/document/documentTemplate/queryParameters/documentTemplateQueryParameters';
import { InvoiceTemplateDataDto } from 'src/models/documents/invoice/invoiceTemplateDataDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DocumentTemplateService {
  private readonly path = 'DocumentTemplates';
  private readonly cache = new Map<string, PaginatedResult<GetDocumentTemplateDto>>();

  constructor(private api: ApiService) { }

  getPagedTemplates(params: DocumentTemplateQueryParameters): Observable<PaginatedResult<GetDocumentTemplateDto>> {
    const key = JSON.stringify(params);
    if (this.cache.has(key)) return of(this.cache.get(key)!);

    return this.api
      .get<PaginatedResult<GetDocumentTemplateDto>>(`${this.path}/paged`, {
        params: this.api.convertToHttpParams(params),
      })
      .pipe(tap(res => this.cache.set(key, res)), shareReplay(1));
  }

  getAll(code?: string) {
    const params = code ? new HttpParams().set('code', code) : undefined;
    return this.api.get<GetDocumentTemplateDto[]>(this.path, { params });
  }

  getById(id: number) {
    return this.api.get<GetDocumentTemplateDto>(`${this.path}/${id}`);
  }

  create(dto: CreateDocumentTemplateDto) {
    return this.api.post<GetDocumentTemplateDto, CreateDocumentTemplateDto>(this.path, dto);
  }

  update(id: number, dto: UpdateDocumentInstanceDto) {
    return this.api.put<void, UpdateDocumentInstanceDto>(`${this.path}/${id}`, dto);
  }

  delete(id: number) {
    return this.api.delete<void>(`${this.path}/${id}`);
  }

  //Document Generation Endpoints
  generateInvoice(dto: InvoiceTemplateDataDto): Observable<Blob> {
    return this.api.postBlob(`${this.path}/generate-invoice`, dto);
  }
}