import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateIncidentDto } from 'src/DTOs/incidents/createIncidentDto';
import { GetIncidentDto } from 'src/DTOs/incidents/getIncidentDto';
import { UpdateIncidentDto } from 'src/DTOs/incidents/updateIncidentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class IncidentService {
  private readonly path = 'Incidents';

  constructor(private apiService: ApiService) { }

  getIncidentById(incidentId: number): Observable<GetIncidentDto> {
    return this.apiService.getById<GetIncidentDto>(this.path, incidentId);
  }

  getAllIncidents(): Observable<GetIncidentDto[]> {
    return this.apiService.get<GetIncidentDto[]>(this.path);
  }

  createIncident(incident: CreateIncidentDto): Observable<void> {
    return this.apiService.post<void, CreateIncidentDto>(this.path, incident);
  }

  updateIncident(incidentId: number, incident: UpdateIncidentDto): Observable<void> {
    return this.apiService.put<void, UpdateIncidentDto>(`${this.path}/${incidentId}`, incident);
  }

  deleteIncident(incidentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${incidentId}`);
  }
}