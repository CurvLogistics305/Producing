import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateProductStatusDto } from 'src/DTOs/products/productStatus/createProductStatusDto';
import { GetProductStatusDto } from 'src/DTOs/products/productStatus/getProductStatusDto';
import { UpdateProductStatusDto } from 'src/DTOs/products/productStatus/updateProductStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ProductStatusService {
  private readonly path = 'ProductStatuses';

  constructor(private apiService: ApiService) { }

  getProductStatusById(productStatusId: number): Observable<GetProductStatusDto> {
    return this.apiService.getById<GetProductStatusDto>(this.path, productStatusId);
  }

  getAllProductStatuses(): Observable<GetProductStatusDto[]> {
    return this.apiService.get<GetProductStatusDto[]>(this.path);
  }

  createProductStatus(productStatus: CreateProductStatusDto): Observable<GetProductStatusDto> {
    return this.apiService.post<GetProductStatusDto, CreateProductStatusDto>(this.path, productStatus);
  }

  updateProductStatus(productStatusId: number, productStatus: UpdateProductStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateProductStatusDto>(`${this.path}/${productStatusId}`, productStatus);
  }

  deleteProductStatus(productStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${productStatusId}`);
  }
}