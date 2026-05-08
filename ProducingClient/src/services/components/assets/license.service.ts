import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLicenseDto } from 'src/DTOs/asset/license/createLicenseDto';
import { GetLicenseDto } from 'src/DTOs/asset/license/getLicenseDto';
import { UpdateLicenseDto } from 'src/DTOs/asset/license/updateLicenseDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LicenseService {
  private readonly path = 'Licenses';

  constructor(private apiService: ApiService) { }

  getAllLicenses(): Observable<GetLicenseDto[]> {
    return this.apiService.get<GetLicenseDto[]>(this.path);
  }

  getLicenseById(licenseId: number): Observable<GetLicenseDto> {
    return this.apiService.get<GetLicenseDto>(`${this.path}/${licenseId}`);
  }

  createLicense(license: CreateLicenseDto): Observable<number> {
    return this.apiService.post<number, CreateLicenseDto>(this.path, license);
  }

  updateLicense(licenseId: number, license: UpdateLicenseDto): Observable<void> {
    return this.apiService.put<void, UpdateLicenseDto>(`${this.path}/${licenseId}`, license);
  }

  deleteLicense(licenseId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${licenseId}`);
  }
}
