import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateIncidentDocumentDto } from 'src/DTOs/incidents/incidentDocument/createIncidentDocumentDto';
import { GetIncidentDocumentDto } from 'src/DTOs/incidents/incidentDocument/getIncidentDocumentDto';
import { UpdateIncidentDocumentDto } from 'src/DTOs/incidents/incidentDocument/updateIncidentDocumentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class IncidentDocumentService {
  private readonly path = 'IncidentDocuments';

  constructor(private apiService: ApiService) { }

  getIncidentDocumentById(incidentDocumentId: number): Observable<GetIncidentDocumentDto> {
    return this.apiService.getById<GetIncidentDocumentDto>(this.path, incidentDocumentId);
  }

  getAllIncidentDocuments(): Observable<GetIncidentDocumentDto[]> {
    return this.apiService.get<GetIncidentDocumentDto[]>(this.path);
  }

  createIncidentDocument(incidentDocument: CreateIncidentDocumentDto): Observable<void> {
    return this.apiService.post<void, CreateIncidentDocumentDto>(this.path, incidentDocument);
  }

  updateIncidentDocument(incidentDocumentId: number, incidentDocument: UpdateIncidentDocumentDto): Observable<void> {
    return this.apiService.put<void, UpdateIncidentDocumentDto>(`${this.path}/${incidentDocumentId}`, incidentDocument);
  }

  deleteIncidentDocument(incidentDocumentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${incidentDocumentId}`);
  }
}