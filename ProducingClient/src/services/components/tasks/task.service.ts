import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTaskDto } from 'src/DTOs/tasks/createTaskDto';
import { GetTaskDto } from 'src/DTOs/tasks/getTaskDto';
import { UpdateTaskDto } from 'src/DTOs/tasks/updateTaskDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private readonly path = 'Tasks';

  constructor(private apiService: ApiService) { }

  getTaskById(taskId: number): Observable<GetTaskDto> {
    return this.apiService.getById<GetTaskDto>(this.path, taskId);
  }

  getAllTasks(): Observable<GetTaskDto[]> {
    return this.apiService.get<GetTaskDto[]>(this.path);
  }

  createTask(task: CreateTaskDto): Observable<void> {
    return this.apiService.post<void, CreateTaskDto>(this.path, task);
  }

  updateTask(taskId: number, task: UpdateTaskDto): Observable<void> {
    return this.apiService.put<void, UpdateTaskDto>(`${this.path}/${taskId}`, task);
  }

  deleteTask(taskId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${taskId}`);
  }
}