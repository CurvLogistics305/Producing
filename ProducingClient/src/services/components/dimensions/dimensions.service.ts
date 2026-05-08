import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDimensionDto } from 'src/DTOs/products/metrics/dimension/createDimensionDto';
import { GetDimensionDto } from 'src/DTOs/products/metrics/dimension/getDimensionDto';
import { UpdateDimensionDto } from 'src/DTOs/products/metrics/dimension/updateDimensionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DimensionsService {

  private readonly path = 'Dimensions';

  constructor(private apiService: ApiService) { }

  getDimensions(): Observable<GetDimensionDto[]> {
    return this.apiService.get<GetDimensionDto[]>(this.path);
  }

  getDimension(id: number): Observable<GetDimensionDto> {
    return this.apiService.getById<GetDimensionDto>(this.path, id);
  }

  createDimension(dimension: CreateDimensionDto): Observable<number> {
    return this.apiService.post<number, CreateDimensionDto>(this.path, dimension);
  }

  updateDimension(id: number, dimension: UpdateDimensionDto): Observable<void> {
    return this.apiService.put<void, UpdateDimensionDto>(`${this.path}/${id}`, dimension);
  }

  deleteDimension(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
