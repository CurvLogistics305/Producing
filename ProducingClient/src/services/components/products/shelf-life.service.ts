import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateShelfLifeDto } from 'src/DTOs/products/shelfLife/createShelfLifeDto';
import { GetShelfLifeDto } from 'src/DTOs/products/shelfLife/getShelfLifeDto';
import { UpdateShelfLifeDto } from 'src/DTOs/products/shelfLife/updateShelfLifeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ShelfLifeService {
  private readonly path = 'ShelfLives';

  constructor(private apiService: ApiService) { }

  getShelfLifeById(shelfLifeId: number): Observable<GetShelfLifeDto> {
    return this.apiService.getById<GetShelfLifeDto>(this.path, shelfLifeId);
  }

  getAllShelfLives(): Observable<GetShelfLifeDto[]> {
    return this.apiService.get<GetShelfLifeDto[]>(this.path);
  }

  createShelfLife(shelfLife: CreateShelfLifeDto): Observable<GetShelfLifeDto> {
    return this.apiService.post<GetShelfLifeDto, CreateShelfLifeDto>(this.path, shelfLife);
  }

  updateShelfLife(shelfLifeId: number, shelfLife: UpdateShelfLifeDto): Observable<void> {
    return this.apiService.put<void, UpdateShelfLifeDto>(`${this.path}/${shelfLifeId}`, shelfLife);
  }

  deleteShelfLife(shelfLifeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${shelfLifeId}`);
  }
}

