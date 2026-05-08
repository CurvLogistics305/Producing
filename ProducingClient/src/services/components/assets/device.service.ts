import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDeviceDto } from 'src/DTOs/asset/device/createDeviceDto';
import { GetDeviceDto } from 'src/DTOs/asset/device/getDeviceDto';
import { UpdateDeviceDto } from 'src/DTOs/asset/device/updateDeviceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DeviceService {
  private readonly path = 'Devices';

  constructor(private apiService: ApiService) { }

  getAllDevices(): Observable<GetDeviceDto[]> {
    return this.apiService.get<GetDeviceDto[]>(this.path);
  }

  getDeviceById(deviceId: string): Observable<GetDeviceDto> {
    return this.apiService.get<GetDeviceDto>(`${this.path}/${deviceId}`);
  }

  createDevice(device: CreateDeviceDto): Observable<string> {
    return this.apiService.post<string, CreateDeviceDto>(this.path, device);
  }

  updateDevice(deviceId: string, device: UpdateDeviceDto): Observable<void> {
    return this.apiService.put<void, UpdateDeviceDto>(`${this.path}/${deviceId}`, device);
  }

  deleteDevice(deviceId: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${deviceId}`);
  }
}