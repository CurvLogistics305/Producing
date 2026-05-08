import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePackageDto } from 'src/DTOs/products/packages/createPackageDto';
import { GetPackageDto } from 'src/DTOs/products/packages/getPackageDto';
import { UpdatePackageDto } from 'src/DTOs/products/packages/updatePackageDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PackageService {
  private readonly path = 'Packages'; // Ensure the path matches the controller's route

  constructor(private apiService: ApiService) { }

  getPackageById(packageId: number): Observable<GetPackageDto> {
    return this.apiService.get<GetPackageDto>(`${this.path}/${packageId}`);
  }

  getAllPackages(): Observable<GetPackageDto[]> {
    return this.apiService.get<GetPackageDto[]>(this.path);
  }

  createPackage(packageDto: CreatePackageDto): Observable<GetPackageDto> {
    return this.apiService.post<GetPackageDto, CreatePackageDto>(this.path, packageDto);
  }

  updatePackage(packageId: number, packageDto: UpdatePackageDto): Observable<void> {
    return this.apiService.put<void, UpdatePackageDto>(`${this.path}/${packageId}`, packageDto);
  }

  deletePackage(packageId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${packageId}`);
  }
}
