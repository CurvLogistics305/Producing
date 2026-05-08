import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCustomerRoleDto } from 'src/DTOs/customers/customerRoles/createCustomerRoleDto';
import { GetCustomerRoleDto } from 'src/DTOs/customers/customerRoles/getCustomerRoleDto';
import { UpdateCustomerRoleDto } from 'src/DTOs/customers/customerRoles/updateCustomerRoleDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CustomerRolesService {
  private readonly apiUrl = 'CustomerRoles';

  constructor(private apiService: ApiService) { }

  getCustomerRoleById(customerRoleId: number): Observable<GetCustomerRoleDto> {
    return this.apiService.get<GetCustomerRoleDto>(
      `${this.apiUrl}/${customerRoleId}`
    );
  }

  getAllCustomerRoles(): Observable<GetCustomerRoleDto[]> {
    return this.apiService.get<GetCustomerRoleDto[]>(this.apiUrl);
  }

  createCustomerRole(dto: CreateCustomerRoleDto): Observable<GetCustomerRoleDto> {
    return this.apiService.post<GetCustomerRoleDto, CreateCustomerRoleDto>(
      this.apiUrl,
      dto
    );
  }

  updateCustomerRole(
    customerRoleId: number,
    dto: UpdateCustomerRoleDto
  ): Observable<void> {
    return this.apiService.put<void, UpdateCustomerRoleDto>(
      `${this.apiUrl}/${customerRoleId}`,
      dto
    );
  }

  deleteCustomerRole(customerRoleId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${customerRoleId}`);
  }
}