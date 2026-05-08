import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLocationInfoDto } from 'src/DTOs/locations/locationInfo/createLocationInfoDto';
import { GetLocationInfoDto } from 'src/DTOs/locations/locationInfo/getLocationInfoDto';
import { UpdateLocationInfoDto } from 'src/DTOs/locations/locationInfo/updateLoacationInfoDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LocationInfosService {

  private readonly path = 'LocationInfos';

  constructor(private apiService: ApiService) { }

  getAllLocationInfos(): Observable<GetLocationInfoDto[]> {
    return this.apiService.get<GetLocationInfoDto[]>(this.path);
  }

  getLocationInfo(id: number): Observable<GetLocationInfoDto> {
    return this.apiService.getById<GetLocationInfoDto>(this.path, id);
  }

  createLocationInfo(locationInfo: CreateLocationInfoDto): Observable<GetLocationInfoDto> {
    return this.apiService.post<GetLocationInfoDto, CreateLocationInfoDto>(this.path, locationInfo);
  }

  updateLocationInfo(id: number, locationInfo: UpdateLocationInfoDto): Observable<void> {
    return this.apiService.put<void, UpdateLocationInfoDto>(`${this.path}/${id}`, locationInfo);
  }

  deleteLocationInfo(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
