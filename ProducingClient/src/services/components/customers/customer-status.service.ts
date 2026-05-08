import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCustomerStatusDto } from 'src/DTOs/customers/customerStatus/createCustomerStatusDto';
import { GetCustomerStatusDto } from 'src/DTOs/customers/customerStatus/getCustomerStatusDto';
import { UpdateCustomerStatusDto } from 'src/DTOs/customers/customerStatus/updateCustomerStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root',
})
export class CustomerStatusesService {
  private readonly apiUrl = 'CustomerStatuses';

  constructor(private apiService: ApiService) { }

  getCustomerStatusById(
    customerStatusId: number
  ): Observable<GetCustomerStatusDto> {
    return this.apiService.get<GetCustomerStatusDto>(
      `${this.apiUrl}/${customerStatusId}`
    );
  }

  getAllCustomerStatuses(): Observable<GetCustomerStatusDto[]> {
    return this.apiService.get<GetCustomerStatusDto[]>(this.apiUrl);
  }

  createCustomerStatus(customerStatusDto: CreateCustomerStatusDto): Observable<GetCustomerStatusDto> {
    return this.apiService.post<GetCustomerStatusDto, CreateCustomerStatusDto>(
      this.apiUrl,
      customerStatusDto
    );
  }

  updateCustomerStatus(
    customerStatusId: number,
    customerStatusDto: UpdateCustomerStatusDto
  ): Observable<void> {
    return this.apiService.put<void, UpdateCustomerStatusDto>(
      `${this.apiUrl}/${customerStatusId}`,
      customerStatusDto
    );
  }

  deleteCustomerStatus(customerStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${customerStatusId}`);
  }
}
