import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateUnitDto } from 'src/DTOs/products/metrics/unit/createUnitDto';
import { GetUnitDto } from 'src/DTOs/products/metrics/unit/getUnitDto';
import { UpdateUnitDto } from 'src/DTOs/products/metrics/unit/updateUnitDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class UnitService {
  private readonly path = 'Units';

  constructor(private apiService: ApiService) { }

  getUnitById(unitId: number): Observable<GetUnitDto> {
    return this.apiService.getById<GetUnitDto>(this.path, unitId);
  }

  getAllUnits(): Observable<GetUnitDto[]> {
    return this.apiService.get<GetUnitDto[]>(this.path);
  }

  createUnit(unit: CreateUnitDto): Observable<GetUnitDto> {
    return this.apiService.post<GetUnitDto, CreateUnitDto>(this.path, unit);
  }

  updateUnit(unitId: number, unit: UpdateUnitDto): Observable<void> {
    return this.apiService.put<void, UpdateUnitDto>(`${this.path}/${unitId}`, unit);
  }

  deleteUnit(unitId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${unitId}`);
  }
}
