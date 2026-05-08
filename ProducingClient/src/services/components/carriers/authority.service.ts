import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAuthorityDto } from 'src/DTOs/carriers/authority/createAuthorityDto';
import { GetAuthorityDto } from 'src/DTOs/carriers/authority/getAuthorityDto';
import { UpdateAuthorityDto } from 'src/DTOs/carriers/authority/updateAuthorityDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AuthorityService {
  private readonly path = 'Authorities';

  constructor(private apiService: ApiService) { }

  getAllAuthorities(): Observable<GetAuthorityDto[]> {
    return this.apiService.get<GetAuthorityDto[]>(this.path);
  }

  getAuthorityById(authorityId: number): Observable<GetAuthorityDto> {
    return this.apiService.get<GetAuthorityDto>(`${this.path}/${authorityId}`);
  }

  createAuthority(authority: CreateAuthorityDto): Observable<number> {
    return this.apiService.post<number, CreateAuthorityDto>(this.path, authority);
  }

  updateAuthority(authorityId: number, authority: UpdateAuthorityDto): Observable<void> {
    return this.apiService.put<void, UpdateAuthorityDto>(`${this.path}/${authorityId}`, authority);
  }

  deleteAuthority(authorityId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${authorityId}`);
  }
}
