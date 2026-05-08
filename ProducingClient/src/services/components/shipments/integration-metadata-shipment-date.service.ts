import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateIntegrationMetadataShipmentDateDto } from 'src/DTOs/shipments/integrationMetadata/integrationMetadataShipmentDate/createIntegrationMetadataShipmentDateDto';
import { GetIntegrationMetadataShipmentDateDto } from 'src/DTOs/shipments/integrationMetadata/integrationMetadataShipmentDate/getIntegrationMetadataShipmentDateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class IntegrationMetadataShipmentDateService {
  private readonly path = 'IntegrationMetadataShipmentDates';

  constructor(private apiService: ApiService) { }

  getAllIntegrationMetadataShipmentDates(): Observable<GetIntegrationMetadataShipmentDateDto[]> {
    return this.apiService.get<GetIntegrationMetadataShipmentDateDto[]>(this.path);
  }

  getIntegrationMetadataShipmentDateByIds(integrationMetadataId: number, shipmentDateId: number): Observable<GetIntegrationMetadataShipmentDateDto> {
    return this.apiService.get<GetIntegrationMetadataShipmentDateDto>(`${this.path}/${integrationMetadataId}/${shipmentDateId}`);
  }

  createIntegrationMetadataShipmentDate(integrationMetadataShipmentDateDto: CreateIntegrationMetadataShipmentDateDto): Observable<void> {
    return this.apiService.post<void, CreateIntegrationMetadataShipmentDateDto>(this.path, integrationMetadataShipmentDateDto);
  }

  deleteIntegrationMetadataShipmentDate(integrationMetadataId: number, shipmentDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${integrationMetadataId}/${shipmentDateId}`);
  }
}

