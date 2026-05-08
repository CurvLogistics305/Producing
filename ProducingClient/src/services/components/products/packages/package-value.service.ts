import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePackageValueDto } from 'src/DTOs/products/packages/packageValue/createPackageValueDto';
import { GetPackageValueDto } from 'src/DTOs/products/packages/packageValue/getPackageValueDto';
import { UpdatePackageValueDto } from 'src/DTOs/products/packages/packageValue/updatePackageValueDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PackageValueService {
  private readonly path = 'PackageValues';

  constructor(private apiService: ApiService) { }

  getPackageValueById(packageValueId: number): Observable<GetPackageValueDto> {
    return this.apiService.getById<GetPackageValueDto>(this.path, packageValueId);
  }

  getAllPackageValues(): Observable<GetPackageValueDto[]> {
    return this.apiService.get<GetPackageValueDto[]>(this.path);
  }

  createPackageValue(packageValue: CreatePackageValueDto): Observable<void> {
    return this.apiService.post<void, CreatePackageValueDto>(this.path, packageValue);
  }

  updatePackageValue(packageValueId: number, packageValue: UpdatePackageValueDto): Observable<void> {
    return this.apiService.put<void, UpdatePackageValueDto>(`${this.path}/${packageValueId}`, packageValue);
  }

  deletePackageValue(packageValueId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${packageValueId}`);
  }
}
