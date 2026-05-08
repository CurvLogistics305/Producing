import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDimensionDto } from 'src/DTOs/products/metrics/dimension/createDimensionDto';
import { GetDimensionDto } from 'src/DTOs/products/metrics/dimension/getDimensionDto';
import { UpdateDimensionDto } from 'src/DTOs/products/metrics/dimension/updateDimensionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DimensionService {
  private readonly path = 'Dimensions';

  constructor(private apiService: ApiService) { }

  getDimensionById(dimensionId: number): Observable<GetDimensionDto> {
    return this.apiService.getById<GetDimensionDto>(this.path, dimensionId);
  }

  getAllDimensions(): Observable<GetDimensionDto[]> {
    return this.apiService.get<GetDimensionDto[]>(this.path);
  }

  createDimension(dimension: CreateDimensionDto): Observable<number> {
    return this.apiService.post<number, CreateDimensionDto>(this.path, dimension);
  }

  updateDimension(dimensionId: number, dimension: UpdateDimensionDto): Observable<void> {
    return this.apiService.put<void, UpdateDimensionDto>(`${this.path}/${dimensionId}`, dimension);
  }

  deleteDimension(dimensionId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${dimensionId}`);
  }
}
