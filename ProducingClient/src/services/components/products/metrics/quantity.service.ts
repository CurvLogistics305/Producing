import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateQuantityDto } from 'src/DTOs/products/metrics/quantity/createQuantityDto';
import { GetQuantityDto } from 'src/DTOs/products/metrics/quantity/getQuantityDto';
import { UpdateQuantityDto } from 'src/DTOs/products/metrics/quantity/updateQuantityDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class QuantityService {
  private readonly path = 'Quantities';

  constructor(private apiService: ApiService) { }

  getQuantityById(quantityId: number): Observable<GetQuantityDto> {
    return this.apiService.getById<GetQuantityDto>(this.path, quantityId);
  }

  getAllQuantities(): Observable<GetQuantityDto[]> {
    return this.apiService.get<GetQuantityDto[]>(this.path);
  }

  createQuantity(quantity: CreateQuantityDto): Observable<GetQuantityDto> {
    return this.apiService.post<GetQuantityDto, CreateQuantityDto>(this.path, quantity);
  }

  updateQuantity(quantityId: number, quantity: UpdateQuantityDto): Observable<void> {
    return this.apiService.put<void, UpdateQuantityDto>(`${this.path}/${quantityId}`, quantity);
  }

  deleteQuantity(quantityId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${quantityId}`);
  }
}