import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateGPSDto } from 'src/DTOs/locations/gps/createGpsDto';
import { GetGPSDto } from 'src/DTOs/locations/gps/getGpsDto';
import { UpdateGPSDto } from 'src/DTOs/locations/gps/updateGPSDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class GpsService {
  private readonly path = 'GPS';

  constructor(private apiService: ApiService) {}

  getAllGps(): Observable<GetGPSDto[]> {
    return this.apiService.get<GetGPSDto[]>(this.path);
  }

  getGpsById(id: number): Observable<GetGPSDto> {
    return this.apiService.getById<GetGPSDto>(this.path, id);
  }

  createGps(gps: CreateGPSDto): Observable<void> {
    return this.apiService.post<void, CreateGPSDto>(this.path, gps);
  }

  updateGps(id: number, gps: UpdateGPSDto): Observable<void> {
    return this.apiService.put<void, UpdateGPSDto>(`${this.path}/${id}`, gps);
  }

  deleteGps(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}

