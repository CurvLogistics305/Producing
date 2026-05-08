import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDriverDto } from 'src/DTOs/shipments/drivers/createDriverDto';
import { GetDriverDto } from 'src/DTOs/shipments/drivers/getDriverDto';
import { UpdateDriverDto } from 'src/DTOs/shipments/drivers/updateDriverDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DriversService {
  private readonly path = 'Drivers';

  constructor(private apiService: ApiService) { }

  getDriverById(driverId: number): Observable<GetDriverDto> {
    return this.apiService.getById<GetDriverDto>(`${this.path}`, driverId);
  }

  getAllDrivers(): Observable<GetDriverDto[]> {
    return this.apiService.get<GetDriverDto[]>(this.path);
  }

  createDriver(driver: CreateDriverDto): Observable<void> {
    return this.apiService.post<void, CreateDriverDto>(this.path, driver);
  }

  updateDriver(driverId: number, driver: UpdateDriverDto): Observable<void> {
    return this.apiService.put<void, UpdateDriverDto>(`${this.path}/${driverId}`, driver);
  }

  deleteDriver(driverId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${driverId}`);
  }
}
