import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePermissionDto } from 'src/DTOs/groups/permission/createPermissionDto';
import { GetPermissionDto } from 'src/DTOs/groups/permission/getPermissionDto';
import { UpdatePermissionDto } from 'src/DTOs/groups/permission/updatePermissionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PermissionService {
  private readonly apiUrl = 'Permissions';

  constructor(private apiService: ApiService) { }

  getPermissionById(permissionId: number): Observable<GetPermissionDto> {
    return this.apiService.get<GetPermissionDto>(`${this.apiUrl}/${permissionId}`);
  }

  getAllPermissions(): Observable<GetPermissionDto[]> {
    return this.apiService.get<GetPermissionDto[]>(this.apiUrl);
  }

  createPermission(permission: CreatePermissionDto): Observable<void> {
    return this.apiService.post<void, CreatePermissionDto>(this.apiUrl, permission);
  }

  updatePermission(permissionId: number, permission: UpdatePermissionDto): Observable<void> {
    return this.apiService.put<void, UpdatePermissionDto>(`${this.apiUrl}/${permissionId}`, permission);
  }

  deletePermission(permissionId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${permissionId}`);
  }
}
