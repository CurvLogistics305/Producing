import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTaskFollowerDto } from 'src/DTOs/tasks/taskFollower/createTaskFollowerDto';
import { GetTaskFollowerDto } from 'src/DTOs/tasks/taskFollower/getTaskFollowerDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TaskFollowerService {
  private readonly path = 'TaskFollowers';

  constructor(private apiService: ApiService) { }

  getTaskFollower(taskId: number, userId: string): Observable<GetTaskFollowerDto> {
    return this.apiService.get<GetTaskFollowerDto>(`${this.path}/${taskId}/${userId}`);
  }

  getAllTaskFollowers(): Observable<GetTaskFollowerDto[]> {
    return this.apiService.get<GetTaskFollowerDto[]>(this.path);
  }

  getTasksByFollowerId(followerId: string): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/tasks/${followerId}`);
  }

  getFollowersByTaskId(taskId: number): Observable<string[]> {
    return this.apiService.get<string[]>(`${this.path}/followers/${taskId}`);
  }

  createTaskFollower(taskFollower: CreateTaskFollowerDto): Observable<void> {
    return this.apiService.post<void, CreateTaskFollowerDto>(this.path, taskFollower);
  }

  deleteTaskFollower(taskId: number, userId: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${taskId}/${userId}`);
  }
}