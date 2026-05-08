import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePickUpLocationDto } from 'src/DTOs/shipments/pickUps/pickUpLocation/createPickUpLocationDto';
import { GetPickUpLocationDto } from 'src/DTOs/shipments/pickUps/pickUpLocation/getPickUpLocationDto';
import { UpdatePickUpLocationDto } from 'src/DTOs/shipments/pickUps/pickUpLocation/updatePickUpLocationDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PickUpLocationService {

  private readonly path = 'PickUpLocations';

  constructor(private apiService: ApiService) { }

  getPickUpLocationById(pickUpLocationId: number): Observable<GetPickUpLocationDto> {
    return this.apiService.getById<GetPickUpLocationDto>(`${this.path}/`, pickUpLocationId);
  }

  getAllPickUpLocations(): Observable<GetPickUpLocationDto[]> {
    return this.apiService.get<GetPickUpLocationDto[]>(this.path);
  }

  createPickUpLocation(pickUpLocation: CreatePickUpLocationDto): Observable<void> {
    return this.apiService.post<void, CreatePickUpLocationDto>(this.path, pickUpLocation);
  }

  updatePickUpLocation(pickUpLocationId: number, pickUpLocation: UpdatePickUpLocationDto): Observable<void> {
    return this.apiService.put<void, UpdatePickUpLocationDto>(`${this.path}/${pickUpLocationId}`, pickUpLocation);
  }

  deletePickUpLocation(pickUpLocationId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${pickUpLocationId}`);
  }
}
