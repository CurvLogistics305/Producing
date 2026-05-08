import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateContactOwnerDto } from 'src/DTOs/contacts/contactOwner/createContactOwnerDto';
import { GetContactOwnerDto } from 'src/DTOs/contacts/contactOwner/getContactOwnerDto';
import { UpdateContactOwnerDto } from 'src/DTOs/contacts/contactOwner/updateContactOwnerDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ContactOwnerService {
  private path = 'ContactOwner';

  constructor(private apiService: ApiService) { }

  getContactOwnerById(contactOwnerId: number): Observable<GetContactOwnerDto> {
    return this.apiService.get<GetContactOwnerDto>(`${this.path}/${contactOwnerId}`);
  }

  createContactOwner(contactOwner: CreateContactOwnerDto): Observable<void> {
    return this.apiService.post<void, CreateContactOwnerDto>(`${this.path}`, contactOwner);
  }

  updateContactOwner(contactOwnerId: number, contactOwner: UpdateContactOwnerDto): Observable<void> {
    return this.apiService.put<void, UpdateContactOwnerDto>(`${this.path}/${contactOwnerId}`, contactOwner);
  }

  deleteContactOwner(contactOwnerId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${contactOwnerId}`);
  }
}
