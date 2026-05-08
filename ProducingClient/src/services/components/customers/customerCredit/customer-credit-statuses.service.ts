import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCustomerCreditStatusDto } from 'src/DTOs/customers/customerCredit/customerCreditStatus/createCustomerCreditStatusDto';
import { GetCustomerCreditStatusDto } from 'src/DTOs/customers/customerCredit/customerCreditStatus/getCustomerCreditStatusDto';
import { UpdateCustomerCreditStatusDto } from 'src/DTOs/customers/customerCredit/customerCreditStatus/updateCustomerCreditStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CustomerCreditStatusesService {
  private readonly apiUrl = 'CustomerCreditStatuses';

  constructor(private apiService: ApiService) { }

  // GET ALL
  getAll(): Observable<GetCustomerCreditStatusDto[]> {
    return this.apiService.get<GetCustomerCreditStatusDto[]>(this.apiUrl);
  }

  // GET BY ID
  getById(id: number): Observable<GetCustomerCreditStatusDto> {
    return this.apiService.get<GetCustomerCreditStatusDto>(
      `${this.apiUrl}/${id}`
    );
  }

  // CREATE
  create(dto: CreateCustomerCreditStatusDto): Observable<GetCustomerCreditStatusDto> {
    return this.apiService.post<GetCustomerCreditStatusDto, CreateCustomerCreditStatusDto>(
      this.apiUrl,
      dto
    );
  }

  // UPDATE
  update(id: number, dto: UpdateCustomerCreditStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateCustomerCreditStatusDto>(
      `${this.apiUrl}/${id}`,
      dto
    );
  }

  // DELETE
  delete(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${id}`);
  }
}