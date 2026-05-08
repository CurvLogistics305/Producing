import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateIntegrationMetadataDto } from 'src/DTOs/shipments/integrationMetadata/createIntegrationMetadataDto';
import { GetIntegrationMetadataDto } from 'src/DTOs/shipments/integrationMetadata/getIntegrationMetadataDto';
import { UpdateIntegrationMetadataDto } from 'src/DTOs/shipments/integrationMetadata/updateIntegrationMetadataDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class IntegrationMetadataService {
  private readonly path = 'IntegrationMetadatas';

  constructor(private apiService: ApiService) { }

  getIntegrationMetadataById(integrationMetadataId: number): Observable<GetIntegrationMetadataDto> {
    return this.apiService.getById<GetIntegrationMetadataDto>(this.path, integrationMetadataId);
  }

  getAllIntegrationMetadatas(): Observable<GetIntegrationMetadataDto[]> {
    return this.apiService.get<GetIntegrationMetadataDto[]>(this.path);
  }

  createIntegrationMetadata(integrationMetadata: CreateIntegrationMetadataDto): Observable<number> {
    return this.apiService.post<number, CreateIntegrationMetadataDto>(this.path, integrationMetadata);
  }

  updateIntegrationMetadata(integrationMetadataId: number, integrationMetadata: UpdateIntegrationMetadataDto): Observable<void> {
    return this.apiService.put<void, UpdateIntegrationMetadataDto>(`${this.path}/${integrationMetadataId}`, integrationMetadata);
  }

  deleteIntegrationMetadata(integrationMetadataId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${integrationMetadataId}`);
  }
}

