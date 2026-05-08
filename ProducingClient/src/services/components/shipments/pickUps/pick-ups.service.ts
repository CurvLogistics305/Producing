import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePickUpDto } from 'src/DTOs/shipments/pickUps/createPickUpDto';
import { GetPickUpDto } from 'src/DTOs/shipments/pickUps/getPickUpDto';
import { UpdatePickUpDto } from 'src/DTOs/shipments/pickUps/updatePickUpDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PickUpsService {

  private readonly path = 'PickUps';

  constructor(private apiService: ApiService) { }

  getPickUpById(pickUpId: number): Observable<GetPickUpDto> {
    return this.apiService.getById<GetPickUpDto>(`${this.path}`, pickUpId);
  }

  getAllPickUps(): Observable<GetPickUpDto[]> {
    return this.apiService.get<GetPickUpDto[]>(this.path);
  }

  createPickUp(pickUp: CreatePickUpDto): Observable<GetPickUpDto> {
    return this.apiService.post<GetPickUpDto, CreatePickUpDto>(this.path, pickUp);
  }

  updatePickUp(pickUpId: number, pickUp: UpdatePickUpDto): Observable<void> {
    return this.apiService.put<void, UpdatePickUpDto>(`${this.path}/${pickUpId}`, pickUp);
  }

  deletePickUp(pickUpId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${pickUpId}`);
  }
}
