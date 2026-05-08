import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePackageVolumeDto } from 'src/DTOs/products/packages/packageVolume/createPackageVolumeDto';
import { GetPackageVolumeDto } from 'src/DTOs/products/packages/packageVolume/getPackageVolumeDto';
import { UpdatePackageVolumeDto } from 'src/DTOs/products/packages/packageVolume/updatePackageVolumeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PackageVolumeService {
  private readonly path = 'PackageVolumes';

  constructor(private apiService: ApiService) { }

  getPackageVolumeById(packageVolumeId: number): Observable<GetPackageVolumeDto> {
    return this.apiService.getById<GetPackageVolumeDto>(this.path, packageVolumeId);
  }

  getAllPackageVolumes(): Observable<GetPackageVolumeDto[]> {
    return this.apiService.get<GetPackageVolumeDto[]>(this.path);
  }

  createPackageVolume(packageVolume: CreatePackageVolumeDto): Observable<void> {
    return this.apiService.post<void, CreatePackageVolumeDto>(this.path, packageVolume);
  }

  updatePackageVolume(packageVolumeId: number, packageVolume: UpdatePackageVolumeDto): Observable<void> {
    return this.apiService.put<void, UpdatePackageVolumeDto>(`${this.path}/${packageVolumeId}`, packageVolume);
  }

  deletePackageVolume(packageVolumeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${packageVolumeId}`);
  }
}

