import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateMonetaryValueDto } from 'src/DTOs/asset/vehicles/monetaryValue/createMonetaryValueDto';
import { GetMonetaryValueDto } from 'src/DTOs/asset/vehicles/monetaryValue/getMonetaryValueDto';
import { UpdateMonetaryValueDto } from 'src/DTOs/asset/vehicles/monetaryValue/updateMonetaryValueDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class MonetaryValueService {
  private readonly path = 'MonetaryValues';

  constructor(private apiService: ApiService) { }

  getAllMonetaryValues(): Observable<GetMonetaryValueDto[]> {
    return this.apiService.get<GetMonetaryValueDto[]>(this.path);
  }

  getMonetaryValueById(monetaryValueId: number): Observable<GetMonetaryValueDto> {
    return this.apiService.get<GetMonetaryValueDto>(`${this.path}/${monetaryValueId}`);
  }

  createMonetaryValue(value: CreateMonetaryValueDto): Observable<number> {
    return this.apiService.post<number, CreateMonetaryValueDto>(this.path, value);
  }

  updateMonetaryValue(monetaryValueId: number, value: UpdateMonetaryValueDto): Observable<void> {
    return this.apiService.put<void, UpdateMonetaryValueDto>(`${this.path}/${monetaryValueId}`, value);
  }

  deleteMonetaryValue(monetaryValueId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${monetaryValueId}`);
  }
}
