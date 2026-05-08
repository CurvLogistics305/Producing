import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCustomerContactDto } from 'src/DTOs/customers/customerContact/createCustomerContactDto';
import { GetCustomerContactDto } from 'src/DTOs/customers/customerContact/getCustomerContactDto';
import { UpdateCustomerContactDto } from 'src/DTOs/customers/customerContact/updateCustomerContactDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CustomerContactService {
  private readonly apiUrl = 'CustomerContacts';

  constructor(private apiService: ApiService) { }

  getCustomerContactById(customerContactId: number): Observable<GetCustomerContactDto> {
    return this.apiService.get<GetCustomerContactDto>(`${this.apiUrl}/${customerContactId}`);
  }

  getAllCustomerContacts(): Observable<GetCustomerContactDto[]> {
    return this.apiService.get<GetCustomerContactDto[]>(this.apiUrl);
  }

  createCustomerContact(customerContactDto: CreateCustomerContactDto): Observable<number> {
    return this.apiService.post<number, CreateCustomerContactDto>(this.apiUrl, customerContactDto);
  }

  updateCustomerContact(customerContactId: number, customerContactDto: UpdateCustomerContactDto): Observable<void> {
    return this.apiService.put<void, UpdateCustomerContactDto>(`${this.apiUrl}/${customerContactId}`, customerContactDto);
  }

  deleteCustomerContact(customerContactId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${customerContactId}`);
  }
}