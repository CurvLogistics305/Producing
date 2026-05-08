import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateVinDto } from 'src/DTOs/asset/vehicles/vin/createVinDto';
import { GetVinDto } from 'src/DTOs/asset/vehicles/vin/getVinDto';
import { UpdateVinDto } from 'src/DTOs/asset/vehicles/vin/updateVinDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class VinService {
  private readonly path = 'Vins';

  constructor(private apiService: ApiService) { }

  getAllVins(): Observable<GetVinDto[]> {
    return this.apiService.get<GetVinDto[]>(this.path);
  }

  getVinById(vinId: number): Observable<GetVinDto> {
    return this.apiService.get<GetVinDto>(`${this.path}/${vinId}`);
  }

  createVin(vin: CreateVinDto): Observable<number> {
    return this.apiService.post<number, CreateVinDto>(this.path, vin);
  }

  updateVin(vinId: number, vin: UpdateVinDto): Observable<void> {
    return this.apiService.put<void, UpdateVinDto>(`${this.path}/${vinId}`, vin);
  }

  deleteVin(vinId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${vinId}`);
  }
}
