import { Injectable } from '@angular/core';
import { ApiService } from './../../global/api.service';
import { Observable } from 'rxjs';
import { CreateDocTypeDto } from 'src/DTOs/document/docType/createDocTypeDto';
import { UpdateDocTypeDto } from 'src/DTOs/document/docType/updateDocTypeDto';
import { GetDocTypeDto } from 'src/DTOs/document/docType/getDocTypeDto';

@Injectable({
  providedIn: 'root'
})
export class DocTypeService {
  private readonly path = 'DocTypes';

  constructor(private apiService: ApiService) { }

  createDocType(doctype: CreateDocTypeDto): Observable<GetDocTypeDto> {
    return this.apiService.post<GetDocTypeDto, CreateDocTypeDto>(this.path, doctype);
  }

  getDocTypeById(docTypeId: number): Observable<GetDocTypeDto> {
    return this.apiService.get<GetDocTypeDto>(`${this.path}/${docTypeId}`);
  }

  getAllDocTypes(): Observable<GetDocTypeDto[]> {
    return this.apiService.get<GetDocTypeDto[]>(this.path);
  }

  updateDocType(docTypeId: number, doctype: UpdateDocTypeDto): Observable<void> {
    return this.apiService.put<void, UpdateDocTypeDto>(`${this.path}/${docTypeId}`, doctype);
  }

  deleteDocType(docTypeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${docTypeId}`);
  }
}
