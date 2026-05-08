import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCustomerGroupDto } from 'src/DTOs/customers/customerGroup/createCustomerGroupDto';
import { GetCustomerGroupDto } from 'src/DTOs/customers/customerGroup/getCustomerGroupDto';
import { UpdateCustomerGroupDto } from 'src/DTOs/customers/customerGroup/updateCustomerGroupDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root',
})
export class CustomerGroupService {
  getGroupById(groupId: number) {
    throw new Error('Method not implemented.');
  }
  private readonly path = 'CustomerGroups';

  constructor(private apiService: ApiService) {}

  getCustomerGroup(
    customerId: number,
    groupId: number
  ): Observable<GetCustomerGroupDto> {
    return this.apiService.get<GetCustomerGroupDto>(
      `${this.path}/${customerId}/${groupId}`
    );
  }

  getAllCustomerGroups(): Observable<GetCustomerGroupDto[]> {
    return this.apiService.get<GetCustomerGroupDto[]>(this.path);
  }

  createCustomerGroup(customerGroup: CreateCustomerGroupDto): Observable<void> {
    return this.apiService.post<void, CreateCustomerGroupDto>(
      this.path,
      customerGroup
    );
  }

  updateCustomerGroup(
    customerId: number,
    groupId: number,
    customerGroup: UpdateCustomerGroupDto
  ): Observable<void> {
    return this.apiService.put<void, UpdateCustomerGroupDto>(
      `${this.path}/${customerId}/${groupId}`,
      customerGroup
    );
  }

  deleteCustomerGroup(customerId: number, groupId: number): Observable<void> {
    return this.apiService.delete<void>(
      `${this.path}/${customerId}/${groupId}`
    );
  }

  getGroupsByCustomerId(customerId: number): Observable<GetCustomerGroupDto[]> {
    return this.apiService.get<GetCustomerGroupDto[]>(
      `${this.path}/by-customer/${customerId}`
    );
  }

  getCustomersByGroupId(groupId: number): Observable<GetCustomerGroupDto[]> {
    return this.apiService.get<GetCustomerGroupDto[]>(
      `${this.path}/by-group/${groupId}`
    );
  }
}
