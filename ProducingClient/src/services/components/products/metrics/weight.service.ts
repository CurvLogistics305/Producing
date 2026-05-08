import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateWeightDto } from 'src/DTOs/products/metrics/weight/createWeightDto';
import { GetWeightDto } from 'src/DTOs/products/metrics/weight/getWeightDto';
import { UpdateWeightDto } from 'src/DTOs/products/metrics/weight/updateWeightDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class WeightService {
  private readonly path = 'Weights';

  constructor(private apiService: ApiService) { }

  getWeightById(weightId: number): Observable<GetWeightDto> {
    return this.apiService.getById<GetWeightDto>(this.path, weightId);
  }

  getAllWeights(): Observable<GetWeightDto[]> {
    return this.apiService.get<GetWeightDto[]>(this.path);
  }

  createWeight(weight: CreateWeightDto): Observable<number> {
    return this.apiService.post<number, CreateWeightDto>(this.path, weight);
  }

  updateWeight(weightId: number, weight: UpdateWeightDto): Observable<void> {
    return this.apiService.put<void, UpdateWeightDto>(`${this.path}/${weightId}`, weight);
  }

  deleteWeight(weightId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${weightId}`);
  }
}