import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AssignCustomerRoleDto } from 'src/DTOs/customers/customerCustomerRole/assignCustomerRoleDto';
import { BulkAssignCustomerRolesDto } from 'src/DTOs/customers/customerCustomerRole/bulkAssignCustomerRolesDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CustomerCustomerRolesService {
  private readonly apiUrl = 'CustomerCustomerRoles';

  constructor(private apiService: ApiService) { }

  // GET roleIds for customer
  getRoleIdsByCustomerId(customerId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.apiUrl}/customer/${customerId}`);
  }

  // GET customerIds for a role
  getCustomerIdsByRoleId(roleId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.apiUrl}/role/${roleId}`);
  }

  // POST single assignment
  addRoleToCustomer(dto: AssignCustomerRoleDto): Observable<void> {
    return this.apiService.post<void, AssignCustomerRoleDto>(
      this.apiUrl,
      dto
    );
  }

  // POST bulk assignment
  addRolesToCustomer(dto: BulkAssignCustomerRolesDto): Observable<void> {
    return this.apiService.post<void, BulkAssignCustomerRolesDto>(
      `${this.apiUrl}/bulk`,
      dto
    );
  }

  // DELETE remove 1 role from customer
  removeRoleFromCustomer(
    customerId: number,
    roleId: number
  ): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${customerId}/${roleId}`);
  }

  // PUT replace all roles
  replaceCustomerRoles(
    customerId: number,
    roleIds: number[]
  ): Observable<void> {
    return this.apiService.put<void, number[]>(
      `${this.apiUrl}/replace/${customerId}`,
      roleIds
    );
  }
}