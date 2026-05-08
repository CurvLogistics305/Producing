import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCarrierContactDto } from 'src/DTOs/carriers/carrierContact/createCarrierContactDto';
import { GetCarrierContactDto } from 'src/DTOs/carriers/carrierContact/getCarrierContactDto';
import { UpdateCarrierContactDto } from 'src/DTOs/carriers/carrierContact/updateCarrierContactDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CarrierContactService {
  private readonly apiUrl = 'CarrierContacts';

  constructor(private apiService: ApiService) { }

  getCarrierContactById(carrierContactId: number): Observable<GetCarrierContactDto> {
    return this.apiService.get<GetCarrierContactDto>(`${this.apiUrl}/${carrierContactId}`);
  }

  getAllCarrierContacts(): Observable<GetCarrierContactDto[]> {
    return this.apiService.get<GetCarrierContactDto[]>(this.apiUrl);
  }

  getCarrierContactsByCarrierId(carrierId: number): Observable<GetCarrierContactDto[]> {
    return this.apiService.get<GetCarrierContactDto[]>(`${this.apiUrl}/by-carrier/${carrierId}`);
  }

  createCarrierContact(dto: CreateCarrierContactDto): Observable<number> {
    return this.apiService.post<number, CreateCarrierContactDto>(this.apiUrl, dto);
  }

  updateCarrierContact(carrierContactId: number, dto: UpdateCarrierContactDto): Observable<void> {
    return this.apiService.put<void, UpdateCarrierContactDto>(`${this.apiUrl}/${carrierContactId}`, dto);
  }

  deleteCarrierContact(carrierContactId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${carrierContactId}`);
  }
}