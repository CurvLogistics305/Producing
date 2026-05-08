import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateVariantDto } from 'src/DTOs/products/inventory/variant/createVariantDto';
import { GetVariantDto } from 'src/DTOs/products/inventory/variant/getVariantDto';
import { UpdateVariantDto } from 'src/DTOs/products/inventory/variant/updateVariantDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class VariantService {
  private readonly path = 'Variants';

  constructor(private apiService: ApiService) { }

  getVariantById(variantId: number): Observable<GetVariantDto> {
    return this.apiService.getById<GetVariantDto>(this.path, variantId);
  }

  getAllVariants(): Observable<GetVariantDto[]> {
    return this.apiService.get<GetVariantDto[]>(this.path);
  }

  createVariant(variant: CreateVariantDto): Observable<void> {
    return this.apiService.post<void, CreateVariantDto>(this.path, variant);
  }

  updateVariant(variantId: number, variant: UpdateVariantDto): Observable<void> {
    return this.apiService.put<void, UpdateVariantDto>(`${this.path}/${variantId}`, variant);
  }

  deleteVariant(variantId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${variantId}`);
  }
}

