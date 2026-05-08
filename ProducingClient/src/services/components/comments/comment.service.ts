import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCommentDto } from 'src/DTOs/comment/createCommentDto';
import { GetCommentDto } from 'src/DTOs/comment/getCommentDto';
import { UpdateCommentDto } from 'src/DTOs/comment/updateCommentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CommentService {
  private readonly path = 'Comments';

  constructor(private apiService: ApiService) { }

  getCommentById(commentId: number): Observable<GetCommentDto> {
    return this.apiService.getById<GetCommentDto>(this.path, commentId);
  }

  getAllComments(): Observable<GetCommentDto[]> {
    return this.apiService.get<GetCommentDto[]>(this.path);
  }

  createComment(comment: CreateCommentDto): Observable<void> {
    return this.apiService.post<void, CreateCommentDto>(this.path, comment);
  }

  updateComment(commentId: number, comment: UpdateCommentDto): Observable<void> {
    return this.apiService.put<void, UpdateCommentDto>(`${this.path}/${commentId}`, comment);
  }

  deleteComment(commentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${commentId}`);
  }
}