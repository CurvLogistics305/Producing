import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateProductDetailDto } from 'src/DTOs/products/productDetail/createProductDetailDto';
import { GetProductDetailDto } from 'src/DTOs/products/productDetail/getProductDetailDto';
import { UpdateProductDetailDto } from 'src/DTOs/products/productDetail/updateProductDetailDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ProductDetailsService {
  private readonly path = 'ProductDetails';

  constructor(private apiService: ApiService) { }

  getProductDetailById(productDetailId: number): Observable<GetProductDetailDto> {
    return this.apiService.getById<GetProductDetailDto>(this.path, productDetailId);
  }

  getAllProductDetailsByProductId(productId: number): Observable<GetProductDetailDto[]> {
    return this.apiService.get<GetProductDetailDto[]>(`${this.path}/by-product/${productId}`);
  }

  createProductDetail(productDetail: CreateProductDetailDto): Observable<void> {
    return this.apiService.post<void, CreateProductDetailDto>(this.path, productDetail);
  }

  updateProductDetail(productDetailId: number, productDetail: UpdateProductDetailDto): Observable<void> {
    return this.apiService.put<void, UpdateProductDetailDto>(`${this.path}/${productDetailId}`, productDetail);
  }

  deleteProductDetail(productDetailId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${productDetailId}`);
  }
}
