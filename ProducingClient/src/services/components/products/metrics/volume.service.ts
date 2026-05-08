import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateVolumeDto } from 'src/DTOs/products/metrics/volume/createVolumeDto';
import { GetVolumeDto } from 'src/DTOs/products/metrics/volume/getVolumeDto';
import { UpdateVolumeDto } from 'src/DTOs/products/metrics/volume/updateVolumeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class VolumeService {
  private readonly path = 'Volumes';

  constructor(private apiService: ApiService) { }

  getVolumeById(volumeId: number): Observable<GetVolumeDto> {
    return this.apiService.getById<GetVolumeDto>(this.path, volumeId);
  }

  getAllVolumes(): Observable<GetVolumeDto[]> {
    return this.apiService.get<GetVolumeDto[]>(this.path);
  }

  createVolume(volume: CreateVolumeDto): Observable<GetVolumeDto> {
    return this.apiService.post<GetVolumeDto, CreateVolumeDto>(this.path, volume);
  }

  updateVolume(volumeId: number, volume: UpdateVolumeDto): Observable<void> {
    return this.apiService.put<void, UpdateVolumeDto>(`${this.path}/${volumeId}`, volume);
  }

  deleteVolume(volumeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${volumeId}`);
  }
}
