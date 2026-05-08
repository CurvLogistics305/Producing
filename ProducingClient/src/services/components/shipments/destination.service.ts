import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDestinationDto } from 'src/DTOs/shipments/destination/createDestinationDto';
import { GetDestinationDto } from 'src/DTOs/shipments/destination/getDestinationDto';
import { UpdateDestinationDto } from 'src/DTOs/shipments/destination/updateDestinationDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DestinationService {
  private readonly path = 'Destinations';

  constructor(private apiService: ApiService) { }

  getDestinationById(destinationId: number): Observable<GetDestinationDto> {
    return this.apiService.getById<GetDestinationDto>(this.path, destinationId);
  }

  getAllDestinations(): Observable<GetDestinationDto[]> {
    return this.apiService.get<GetDestinationDto[]>(this.path);
  }

  // createDestination(destination: CreateDestinationDto): Observable<void> {
  //   return this.apiService.post<void, CreateDestinationDto>(this.path, destination);
  // }

  createDestination(destination: CreateDestinationDto): Observable<number> {
    return this.apiService.post<number, CreateDestinationDto>(this.path, destination);
  }

  updateDestination(destinationId: number, destination: UpdateDestinationDto): Observable<void> {
    return this.apiService.put<void, UpdateDestinationDto>(`${this.path}/${destinationId}`, destination);
  }

  deleteDestination(destinationId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${destinationId}`);
  }
}

