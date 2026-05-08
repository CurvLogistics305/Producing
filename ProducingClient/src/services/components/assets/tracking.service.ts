import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTrackingDto } from 'src/DTOs/asset/tracking/createTrackingDto';
import { GetTrackingDto } from 'src/DTOs/asset/tracking/getTrackingDto';
import { UpdateTrackingDto } from 'src/DTOs/asset/tracking/updateTrackingDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TrackingService {
  private readonly path = 'Trackings'; // API endpoint path

  constructor(private apiService: ApiService) { }

  getTrackingById(trackingId: number): Observable<GetTrackingDto> {
    return this.apiService.get<GetTrackingDto>(`${this.path}/${trackingId}`);
  }

  getAllTrackings(): Observable<GetTrackingDto[]> {
    return this.apiService.get<GetTrackingDto[]>(this.path);
  }

  createTracking(tracking: CreateTrackingDto): Observable<number> {
    return this.apiService.post<number, CreateTrackingDto>(this.path, tracking);
  }

  updateTracking(trackingId: number, tracking: UpdateTrackingDto): Observable<void> {
    return this.apiService.put<void, UpdateTrackingDto>(`${this.path}/${trackingId}`, tracking);
  }

  deleteTracking(trackingId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${trackingId}`);
  }
}