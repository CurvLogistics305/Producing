import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAddressDto } from 'src/DTOs/contacts/address/createAddressDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { UpdateAddressDto } from 'src/DTOs/contacts/address/updateAddressDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AddressService {
  private readonly path = 'Addresses';

  constructor(private apiService: ApiService) { }

  createAddress(address: CreateAddressDto): Observable<GetAddressDto> {
    return this.apiService.post<GetAddressDto, CreateAddressDto>(`${this.path}`, address);
  }

  getAddressById(addressId: number): Observable<GetAddressDto> {
    return this.apiService.get<GetAddressDto>(`${this.path}/${addressId}`);
  }

  updateAddress(addressId: number, address: UpdateAddressDto): Observable<void> {
    return this.apiService.put<void, UpdateAddressDto>(`${this.path}/${addressId}`, address);
  }

  deleteAddress(addressId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${addressId}`);
  }

  getAddressesByContactInfoId(contactInfoId: number): Observable<GetAddressDto[]> {
    return this.apiService.get<GetAddressDto[]>(`${this.path}/by-contact-info/${contactInfoId}`);
  }
}