import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePickUpDateDto } from 'src/DTOs/shipments/pickUps/pickUpDates/createPickUpDateDto';
import { GetPickUpDateDto } from 'src/DTOs/shipments/pickUps/pickUpDates/getPickUpDateDto';
import { UpdatePickUpDateDto } from 'src/DTOs/shipments/pickUps/pickUpDates/updatePickUpDateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PickUpDatesService {
  private readonly path = 'PickUpDates';

  constructor(private apiService: ApiService) { }

  getPickUpDateById(pickUpDateId: number): Observable<GetPickUpDateDto> {
    return this.apiService.getById<GetPickUpDateDto>(`${this.path}`, pickUpDateId);
  }

  getAllPickUpDates(): Observable<GetPickUpDateDto[]> {
    return this.apiService.get<GetPickUpDateDto[]>(this.path);
  }

  createPickUpDate(pickUpDate: CreatePickUpDateDto): Observable<void> {
    return this.apiService.post<void, CreatePickUpDateDto>(this.path, pickUpDate);
  }

  updatePickUpDate(pickUpDateId: number, pickUpDate: UpdatePickUpDateDto): Observable<void> {
    return this.apiService.put<void, UpdatePickUpDateDto>(`${this.path}/${pickUpDateId}`, pickUpDate);
  }

  deletePickUpDate(pickUpDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${pickUpDateId}`);
  }
}
