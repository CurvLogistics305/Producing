import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOwnerRequestDto } from 'src/DTOs/offers/ownerRequest/createOwnerRequestDto';
import { GetOwnerRequestDto } from 'src/DTOs/offers/ownerRequest/getOwnerRequestDto';
import { UpdateOwnerRequestDto } from 'src/DTOs/offers/ownerRequest/updateOwnerRequestDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OwnerRequestService {
  private readonly path = 'OwnerRequests';

  constructor(private apiService: ApiService) { }

  getAllOwnerRequests(): Observable<GetOwnerRequestDto[]> {
    return this.apiService.get<GetOwnerRequestDto[]>(this.path);
  }

  getOwnerRequestById(id: number): Observable<GetOwnerRequestDto> {
    return this.apiService.getById<GetOwnerRequestDto>(this.path, id);
  }

  createOwnerRequest(ownerRequest: CreateOwnerRequestDto): Observable<void> {
    return this.apiService.post<void, CreateOwnerRequestDto>(this.path, ownerRequest);
  }

  updateOwnerRequest(id: number, ownerRequest: UpdateOwnerRequestDto): Observable<void> {
    return this.apiService.put<void, UpdateOwnerRequestDto>(`${this.path}/${id}`, ownerRequest);
  }

  deleteOwnerRequest(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}

