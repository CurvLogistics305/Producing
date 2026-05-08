import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateFreightClassDto } from 'src/DTOs/products/freightClass/createFreightClassDto';
import { GetFreightClassDto } from 'src/DTOs/products/freightClass/getFreightClassDto';
import { UpdateFreightClassDto } from 'src/DTOs/products/freightClass/updateFreightClassDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class FreightClassService {
  private readonly path = 'FreightClasses';

  constructor(private apiService: ApiService) { }

  getFreightClassById(freightClassId: number): Observable<GetFreightClassDto> {
    return this.apiService.getById<GetFreightClassDto>(this.path, freightClassId);
  }

  getAllFreightClasses(): Observable<GetFreightClassDto[]> {
    return this.apiService.get<GetFreightClassDto[]>(this.path);
  }

  createFreightClass(freightClass: CreateFreightClassDto): Observable<GetFreightClassDto> {
    return this.apiService.post<GetFreightClassDto, CreateFreightClassDto>(this.path, freightClass);
  }

  updateFreightClass(freightClassId: number, freightClass: UpdateFreightClassDto): Observable<void> {
    return this.apiService.put<void, UpdateFreightClassDto>(`${this.path}/${freightClassId}`, freightClass);
  }

  deleteFreightClass(freightClassId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${freightClassId}`);
  }
}  