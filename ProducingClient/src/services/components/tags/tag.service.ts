import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTagDto } from 'src/DTOs/tag/createTagDto';
import { GetTagDto } from 'src/DTOs/tag/getTagDto';
import { UpdateTagDto } from 'src/DTOs/tag/updateTagDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TagService {
  private readonly path = 'Tags';

  constructor(private apiService: ApiService) { }

  getTagById(tagId: number): Observable<GetTagDto> {
    return this.apiService.getById<GetTagDto>(this.path, tagId);
  }

  getAllTags(): Observable<GetTagDto[]> {
    return this.apiService.get<GetTagDto[]>(this.path);
  }

  createTag(tag: CreateTagDto): Observable<void> {
    return this.apiService.post<void, CreateTagDto>(this.path, tag);
  }

  updateTag(tagId: number, tag: UpdateTagDto): Observable<void> {
    return this.apiService.put<void, UpdateTagDto>(`${this.path}/${tagId}`, tag);
  }

  deleteTag(tagId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${tagId}`);
  }
}