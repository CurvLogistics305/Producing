import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLtlShipmentServiceWrapperDto } from 'src/DTOs/orders/ltlShipmentServiceWrapper/createLtlShipmentServiceWrapperDto';
import { GetLtlShipmentServiceWrapperDto } from 'src/DTOs/orders/ltlShipmentServiceWrapper/getLtlShipmentServiceWrapperDto';
import { UpdateLtlShipmentServiceWrapperDto } from 'src/DTOs/orders/ltlShipmentServiceWrapper/updateLtlShipmentServiceWrapperDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LtlShipmentServiceWrapperService {
  private readonly path = 'LtlShipmentServiceWrappers';

  constructor(private apiService: ApiService) { }

  getLtlShipmentServiceWrapperById(id: number): Observable<GetLtlShipmentServiceWrapperDto> {
    return this.apiService.getById<GetLtlShipmentServiceWrapperDto>(this.path, id);
  }

  getAllLtlShipmentServiceWrappers(): Observable<GetLtlShipmentServiceWrapperDto[]> {
    return this.apiService.get<GetLtlShipmentServiceWrapperDto[]>(this.path);
  }

  createLtlShipmentServiceWrapper(ltlShipmentServiceWrapper: CreateLtlShipmentServiceWrapperDto): Observable<void> {
    return this.apiService.post<void, CreateLtlShipmentServiceWrapperDto>(this.path, ltlShipmentServiceWrapper);
  }

  updateLtlShipmentServiceWrapper(id: number, ltlShipmentServiceWrapper: UpdateLtlShipmentServiceWrapperDto): Observable<void> {
    return this.apiService.put<void, UpdateLtlShipmentServiceWrapperDto>(`${this.path}/${id}`, ltlShipmentServiceWrapper);
  }

  deleteLtlShipmentServiceWrapper(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}