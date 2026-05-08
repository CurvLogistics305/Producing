import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOfferContactDto } from 'src/DTOs/offers/offerContact/createOfferContactDto';
import { GetOfferContactDto } from 'src/DTOs/offers/offerContact/getOfferContactDto';
import { UpdateOfferContactDto } from 'src/DTOs/offers/offerContact/updateOfferContactDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OfferContactService {
  private readonly path = 'OfferContacts';

  constructor(private apiService: ApiService) { }

  getAllOfferContacts(): Observable<GetOfferContactDto[]> {
    return this.apiService.get<GetOfferContactDto[]>(this.path);
  }

  getOfferContactById(id: number): Observable<GetOfferContactDto> {
    return this.apiService.getById<GetOfferContactDto>(this.path, id);
  }

  createOfferContact(offerContact: CreateOfferContactDto): Observable<void> {
    return this.apiService.post<void, CreateOfferContactDto>(this.path, offerContact);
  }

  updateOfferContact(id: number, offerContact: UpdateOfferContactDto): Observable<void> {
    return this.apiService.put<void, UpdateOfferContactDto>(`${this.path}/${id}`, offerContact);
  }

  deleteOfferContact(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
