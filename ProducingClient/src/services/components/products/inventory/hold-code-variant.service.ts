import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateHoldCodeVariantDto } from 'src/DTOs/products/inventory/holdCodeVariant/createHoldCodeVariantDto';
import { GetHoldCodeVariantDto } from 'src/DTOs/products/inventory/holdCodeVariant/getHoldCodeVariantDto';
import { UpdateHoldCodeVariantDto } from 'src/DTOs/products/inventory/holdCodeVariant/updateHoldCodeVariantDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class HoldCodeVariantService {
  private readonly path = 'HoldCodeVariants';

  constructor(private apiService: ApiService) { }

  getHoldCodeVariantById(holdCodeVariantId: number): Observable<GetHoldCodeVariantDto> {
    return this.apiService.getById<GetHoldCodeVariantDto>(this.path, holdCodeVariantId);
  }

  getAllHoldCodeVariants(): Observable<GetHoldCodeVariantDto[]> {
    return this.apiService.get<GetHoldCodeVariantDto[]>(this.path);
  }

  createHoldCodeVariant(holdCodeVariant: CreateHoldCodeVariantDto): Observable<void> {
    return this.apiService.post<void, CreateHoldCodeVariantDto>(this.path, holdCodeVariant);
  }

  updateHoldCodeVariant(holdCodeVariantId: number, holdCodeVariant: UpdateHoldCodeVariantDto): Observable<void> {
    return this.apiService.put<void, UpdateHoldCodeVariantDto>(`${this.path}/${holdCodeVariantId}`, holdCodeVariant);
  }

  deleteHoldCodeVariant(holdCodeVariantId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${holdCodeVariantId}`);
  }
}
