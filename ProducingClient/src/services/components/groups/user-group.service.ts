import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateUserGroupDto } from 'src/DTOs/groups/userGroup/createUserGroupDto';
import { GetUserGroupDto } from 'src/DTOs/groups/userGroup/getUserGroupDto';
import { UpdateUserGroupDto } from 'src/DTOs/groups/userGroup/updateUserGroupDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class UserGroupService {
  private readonly apiUrl = 'UserGroups';

  constructor(private apiService: ApiService) { }

  getUserGroup(userId: string, groupId: number): Observable<GetUserGroupDto> {
    return this.apiService.get<GetUserGroupDto>(`${this.apiUrl}/${userId}/${groupId}`);
  }

  getAllUserGroups(): Observable<GetUserGroupDto[]> {
    return this.apiService.get<GetUserGroupDto[]>(this.apiUrl);
  }

  createUserGroup(userGroupDto: CreateUserGroupDto): Observable<GetUserGroupDto> {
    return this.apiService.post<GetUserGroupDto, CreateUserGroupDto>(this.apiUrl, userGroupDto);
  }

  updateUserGroup(userId: string, groupId: number, userGroupDto: UpdateUserGroupDto): Observable<void> {
    return this.apiService.put<void, UpdateUserGroupDto>(`${this.apiUrl}/${userId}/${groupId}`, userGroupDto);
  }

  deleteUserGroup(userId: string, groupId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${userId}/${groupId}`);
  }

  getUserGroupsByUserId(userId: string): Observable<GetUserGroupDto[]> {
    return this.apiService.get<GetUserGroupDto[]>(`${this.apiUrl}/User/${userId}`);
  }

  getUserGroupsByGroupId(groupId: number): Observable<GetUserGroupDto[]> {
    return this.apiService.get<GetUserGroupDto[]>(`${this.apiUrl}/Group/${groupId}`);
  }
}
