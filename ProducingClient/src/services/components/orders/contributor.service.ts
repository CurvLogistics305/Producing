import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateContributorDto } from 'src/DTOs/orders/contributor/createContributorDto';
import { GetContributorDto } from 'src/DTOs/orders/contributor/getContributorDto';
import { UpdateContributorDto } from 'src/DTOs/orders/contributor/updateContributorDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ContributorService {
  private readonly path = 'Contributors';

  constructor(private apiService: ApiService) { }

  getContributorById(contributorId: number): Observable<GetContributorDto> {
    return this.apiService.getById<GetContributorDto>(this.path, contributorId);
  }

  getAllContributors(): Observable<GetContributorDto[]> {
    return this.apiService.get<GetContributorDto[]>(this.path);
  }

  createContributor(contributor: CreateContributorDto): Observable<void> {
    return this.apiService.post<void, CreateContributorDto>(this.path, contributor);
  }

  updateContributor(contributorId: number, contributor: UpdateContributorDto): Observable<void> {
    return this.apiService.put<void, UpdateContributorDto>(`${this.path}/${contributorId}`, contributor);
  }

  deleteContributor(contributorId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${contributorId}`);
  }
}