import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateGroupDto } from 'src/DTOs/groups/createGroupDto';
import { GetGroupDto } from 'src/DTOs/groups/getGroupDto';
import { UpdateGroupDto } from 'src/DTOs/groups/updateGroupDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class GroupService {
  private readonly apiUrl = 'Groups';

  constructor(private apiService: ApiService) { }

  getGroupById(groupId: number): Observable<GetGroupDto> {
    return this.apiService.get<GetGroupDto>(`${this.apiUrl}/${groupId}`);
  }

  getAllGroups(): Observable<GetGroupDto[]> {
    return this.apiService.get<GetGroupDto[]>(this.apiUrl);
  }

  createGroup(group: CreateGroupDto): Observable<number> {
    return this.apiService.post<number, CreateGroupDto>(this.apiUrl, group);
  }

  updateGroup(groupId: number, group: UpdateGroupDto): Observable<void> {
    return this.apiService.put<void, UpdateGroupDto>(`${this.apiUrl}/${groupId}`, group);
  }

  deleteGroup(groupId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${groupId}`);
  }
}
