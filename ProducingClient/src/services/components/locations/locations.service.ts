import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { CreateLocationDto } from 'src/DTOs/locations/createLocationDto';
import { GetLocationDto } from 'src/DTOs/locations/getLocationDto';
import { LocationQueryParameters } from 'src/DTOs/locations/queryParameters/locationQueryParameters';
import { UpdateLocationDto } from 'src/DTOs/locations/updateLocationDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LocationsService {
  private readonly path = 'Locations';
  private locationsSubject = new BehaviorSubject<GetLocationDto[] | null>(null);
  public locations$ = this.locationsSubject.asObservable();

  constructor(private apiService: ApiService) { }

  getPagedLocations(params: LocationQueryParameters): Observable<PaginatedResult<GetLocationDto>> {
    return this.apiService.get<PaginatedResult<GetLocationDto>>(
      `${this.path}/paged`,
      { params: this.apiService.convertToHttpParams(params as Record<string, any>) }
    );
  }

  private fetchLocations(): Observable<GetLocationDto[]> {
    return this.apiService.get<GetLocationDto[]>(this.path);
  }

  loadLocations(): void {
    if (!this.locationsSubject.value) {
      this.fetchLocations().subscribe({
        next: (data) => this.locationsSubject.next(data),
        error: () => console.error('Failed to load locations')
      });
    }
  }

  refreshLocations(): void {
    this.fetchLocations().subscribe({
      next: (data) => this.locationsSubject.next(data),
      error: () => console.error('Failed to refresh locations')
    });
  }

  getLocationById(locationId: number): Observable<GetLocationDto> {
    return this.apiService.getById<GetLocationDto>(this.path, locationId);
  }

  getAllLocations(): Observable<GetLocationDto[]> {
    return this.apiService.get<GetLocationDto[]>(this.path);
  }

  createLocation(location: CreateLocationDto): Observable<GetLocationDto> {
    return this.apiService.post<GetLocationDto, CreateLocationDto>(this.path, location);
  }

  updateLocation(locationId: number, location: UpdateLocationDto): Observable<void> {
    return this.apiService.put<void, UpdateLocationDto>(`${this.path}/${locationId}`, location);
  }

  deleteLocation(locationId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${locationId}`);
  }
} 