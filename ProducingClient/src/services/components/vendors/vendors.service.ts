import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateVendorDto } from 'src/DTOs/vendor/createVendorDto';
import { GetVendorDto } from 'src/DTOs/vendor/getVendorDto';
import { UpdateVendorDto } from 'src/DTOs/vendor/updateVendorDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class VendorService {
  private readonly path = 'Vendors';

  constructor(private apiService: ApiService) { }

  getVendorById(vendorId: number): Observable<GetVendorDto> {
    return this.apiService.getById<GetVendorDto>(this.path, vendorId);
  }

  getAllVendors(): Observable<GetVendorDto[]> {
    return this.apiService.get<GetVendorDto[]>(this.path);
  }

  createVendor(vendor: CreateVendorDto): Observable<GetVendorDto> {
    return this.apiService.post<GetVendorDto, CreateVendorDto>(this.path, vendor);
  }

  updateVendor(vendorId: number, vendor: UpdateVendorDto): Observable<void> {
    return this.apiService.put<void, UpdateVendorDto>(`${this.path}/${vendorId}`, vendor);
  }

  deleteVendor(vendorId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${vendorId}`);
  }
}