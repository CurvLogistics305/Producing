import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateSpecialConditionDto } from 'src/DTOs/products/specialConditions/createSpecialConditionDto';
import { GetSpecialConditionDto } from 'src/DTOs/products/specialConditions/getSpecialConditionDto';
import { UpdateSpecialConditionDto } from 'src/DTOs/products/specialConditions/updateSpecialConditionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class SpecialConditionService {
  private readonly path = 'SpecialConditions';

  constructor(private apiService: ApiService) { }

  getSpecialConditionById(specialConditionId: number): Observable<GetSpecialConditionDto> {
    return this.apiService.getById<GetSpecialConditionDto>(this.path, specialConditionId);
  }

  getAllSpecialConditions(): Observable<GetSpecialConditionDto[]> {
    return this.apiService.get<GetSpecialConditionDto[]>(this.path);
  }

  createSpecialCondition(specialCondition: CreateSpecialConditionDto): Observable<GetSpecialConditionDto> {
    return this.apiService.post<GetSpecialConditionDto, CreateSpecialConditionDto>(this.path, specialCondition);
  }

  updateSpecialCondition(specialConditionId: number, specialCondition: UpdateSpecialConditionDto): Observable<void> {
    return this.apiService.put<void, UpdateSpecialConditionDto>(`${this.path}/${specialConditionId}`, specialCondition);
  }

  deleteSpecialCondition(specialConditionId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${specialConditionId}`);
  }
}
