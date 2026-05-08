import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLinkDto } from 'src/DTOs/tasks/link/createLinkDto';
import { GetLinkDto } from 'src/DTOs/tasks/link/getLinkDto';
import { UpdateLinkDto } from 'src/DTOs/tasks/link/updateLinkDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LinkService {
  private readonly path = 'Links';

  constructor(private apiService: ApiService) { }

  getLinkById(linkId: number): Observable<GetLinkDto> {
    return this.apiService.getById<GetLinkDto>(this.path, linkId);
  }

  getAllLinks(): Observable<GetLinkDto[]> {
    return this.apiService.get<GetLinkDto[]>(this.path);
  }

  createLink(link: CreateLinkDto): Observable<void> {
    return this.apiService.post<void, CreateLinkDto>(this.path, link);
  }

  updateLink(linkId: number, link: UpdateLinkDto): Observable<void> {
    return this.apiService.put<void, UpdateLinkDto>(`${this.path}/${linkId}`, link);
  }

  deleteLink(linkId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${linkId}`);
  }
}