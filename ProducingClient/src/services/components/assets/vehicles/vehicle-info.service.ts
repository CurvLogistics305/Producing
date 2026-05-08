import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateVehicleInfoDto } from 'src/DTOs/asset/vehicles/vehicleInfo/createVehicleInfoDto';
import { GetVehicleInfoDto } from 'src/DTOs/asset/vehicles/vehicleInfo/getVehicleInfoDto';
import { UpdateVehicleInfoDto } from 'src/DTOs/asset/vehicles/vehicleInfo/updateVehicleInfoDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class VehicleInfoService {
  private readonly path = 'VehicleInfos';

  constructor(private apiService: ApiService) { }

  getAllVehicleInfos(): Observable<GetVehicleInfoDto[]> {
    return this.apiService.get<GetVehicleInfoDto[]>(this.path);
  }

  getVehicleInfoById(vehicleInfoId: number): Observable<GetVehicleInfoDto> {
    return this.apiService.get<GetVehicleInfoDto>(`${this.path}/${vehicleInfoId}`);
  }

  createVehicleInfo(vehicle: CreateVehicleInfoDto): Observable<number> {
    return this.apiService.post<number, CreateVehicleInfoDto>(this.path, vehicle);
  }

  updateVehicleInfo(vehicleInfoId: number, vehicle: UpdateVehicleInfoDto): Observable<void> {
    return this.apiService.put<void, UpdateVehicleInfoDto>(`${this.path}/${vehicleInfoId}`, vehicle);
  }

  deleteVehicleInfo(vehicleInfoId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${vehicleInfoId}`);
  }
}

