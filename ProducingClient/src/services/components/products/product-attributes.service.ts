import { Injectable } from '@angular/core';
import { catchError, Observable, throwError } from 'rxjs';
import { CreateProductAttributeDto } from 'src/DTOs/products/productAttribute/createProductAttributeDto';
import { GetProductAttributeDto } from 'src/DTOs/products/productAttribute/getProductAttributeDto';
// import { ProductAttribute } from 'src/models/product/productAttribute';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root',
})
export class ProductAttributeService {
  private readonly path = 'productattribute';

  constructor(private apiService: ApiService) {}

  // getProductAttributeByIds(productId: number, attributeId: number): Observable<GetProductAttributeDto> {
  //   return this.apiService.getById<GetProductAttributeDto>(`${this.path}/${productId}/${attributeId}`)
  //     .pipe(
  //       catchError(this.handleError)  // Error handling
  //     );
  // }
  getProductAttributeByIds(
    productId: number,
    attributeId: number
  ): Observable<GetProductAttributeDto> {
    const url = `${this.path}/${productId}/${attributeId}`;
    return this.apiService
      .get<GetProductAttributeDto>(url)
      .pipe(catchError(this.handleError));
  }

  getAllProductAttributesByProductId(
    productId: number
  ): Observable<GetProductAttributeDto[]> {
    return this.apiService
      .get<GetProductAttributeDto[]>(`${this.path}/by-product/${productId}`)
      .pipe(
        catchError(this.handleError) // Error handling
      );
  }

  createProductAttribute(
    productAttribute: CreateProductAttributeDto
  ): Observable<void> {
    return this.apiService
      .post<void, CreateProductAttributeDto>(this.path, productAttribute)
      .pipe(
        catchError(this.handleError) // Error handling
      );
  }

  deleteProductAttribute(
    productId: number,
    attributeId: number
  ): Observable<void> {
    return this.apiService
      .delete<void>(`${this.path}/${productId}/${attributeId}`)
      .pipe(
        catchError(this.handleError) // Error handling
      );
  }

  // Generic error handler for API calls
  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    return throwError(error.message || 'An unexpected error occurred.');
  }
}
