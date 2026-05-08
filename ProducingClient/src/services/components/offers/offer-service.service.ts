import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOfferServiceDto } from 'src/DTOs/offers/offerService/createOfferServiceDto';
import { GetOfferServiceDto } from 'src/DTOs/offers/offerService/getOfferServiceDto';
import { UpdateOfferServiceDto } from 'src/DTOs/offers/offerService/updateOfferServiceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OfferServiceService {
  private readonly path = 'OfferServices';

  constructor(private apiService: ApiService) { }

  getAllOfferServices(): Observable<GetOfferServiceDto[]> {
    return this.apiService.get<GetOfferServiceDto[]>(this.path);
  }

  getOfferServiceById(id: number): Observable<GetOfferServiceDto> {
    return this.apiService.getById<GetOfferServiceDto>(this.path, id);
  }

  createOfferService(offerService: CreateOfferServiceDto): Observable<void> {
    return this.apiService.post<void, CreateOfferServiceDto>(this.path, offerService);
  }

  updateOfferService(id: number, offerService: UpdateOfferServiceDto): Observable<void> {
    return this.apiService.put<void, UpdateOfferServiceDto>(`${this.path}/${id}`, offerService);
  }

  deleteOfferService(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
