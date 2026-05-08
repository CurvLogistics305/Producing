import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePhoneDto } from 'src/DTOs/contacts/phone/createPhoneDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { UpdatePhoneDto } from 'src/DTOs/contacts/phone/updatePhoneDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PhoneService {
  private path = 'Phones';

  constructor(private apiService: ApiService) { }

  createPhone(phone: CreatePhoneDto): Observable<GetPhoneDto> {
    return this.apiService.post<GetPhoneDto, CreatePhoneDto>(`${this.path}`, phone);
  }

  getPhoneById(phoneId: number): Observable<GetPhoneDto> {
    return this.apiService.get<GetPhoneDto>(`${this.path}/${phoneId}`);
  }

  updatePhone(phoneId: number, phone: UpdatePhoneDto): Observable<void> {
    return this.apiService.put<void, UpdatePhoneDto>(`${this.path}/${phoneId}`, phone);
  }

  deletePhone(phoneId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${phoneId}`);
  }

  getPhonesByContactInfoId(contactInfoId: number): Observable<GetPhoneDto[]> {
    return this.apiService.get<GetPhoneDto[]>(`${this.path}/by-contact-info/${contactInfoId}`);
  }
}