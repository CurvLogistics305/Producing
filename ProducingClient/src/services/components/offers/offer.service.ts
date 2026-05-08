import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOfferDto } from 'src/DTOs/offers/createOfferDto';
import { GetOfferDto } from 'src/DTOs/offers/getOfferDto';
import { UpdateOfferDto } from 'src/DTOs/offers/updateOfferDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OfferService {
  private readonly path = 'Offers';

  constructor(private apiService: ApiService) { }

  getAllOffers(): Observable<GetOfferDto[]> {
    return this.apiService.get<GetOfferDto[]>(this.path);
  }

  getOfferById(id: number): Observable<GetOfferDto> {
    return this.apiService.getById<GetOfferDto>(this.path, id);
  }

  createOffer(offer: CreateOfferDto): Observable<void> {
    return this.apiService.post<void, CreateOfferDto>(this.path, offer);
  }

  updateOffer(id: number, offer: UpdateOfferDto): Observable<void> {
    return this.apiService.put<void, UpdateOfferDto>(`${this.path}/${id}`, offer);
  }

  deleteOffer(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}