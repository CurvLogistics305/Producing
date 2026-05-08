import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateFactorDto } from 'src/DTOs/factors/createFactorDto';
import { GetFactorDto } from 'src/DTOs/factors/getFactorDto';
import { UpdateFactorDto } from 'src/DTOs/factors/updateFactorDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class FactorService {
  private readonly apiUrl = 'Factors';

  constructor(private apiService: ApiService) { }

  createFactor(factor: CreateFactorDto): Observable<number> {
    return this.apiService.post<number, CreateFactorDto>(this.apiUrl, factor);
  }

  getFactorById(factorId: number): Observable<GetFactorDto> {
    return this.apiService.get<GetFactorDto>(`${this.apiUrl}/${factorId}`);
  }

  getAllFactors(): Observable<GetFactorDto[]> {
    return this.apiService.get<GetFactorDto[]>(this.apiUrl);
  }

  updateFactor(factorId: number, factor: UpdateFactorDto): Observable<void> {
    return this.apiService.put<void, UpdateFactorDto>(`${this.apiUrl}/${factorId}`, factor);
  }

  deleteFactor(factorId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${factorId}`);
  }
}