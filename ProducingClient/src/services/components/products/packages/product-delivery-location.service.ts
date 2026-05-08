import { Injectable } from '@angular/core';
import { Observable, catchError, throwError } from 'rxjs';
import { CreateProductDeliveryLocationDto } from 'src/DTOs/products/packages/productDeliveryLocation/createProductDeliveryLocationDto';
import { GetProductDeliveryLocationDto } from 'src/DTOs/products/packages/productDeliveryLocation/getProductDeliveryLocationDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ProductDeliveryLocationService {
  private readonly path = 'ProductDeliveryLocations';

  constructor(private apiService: ApiService) { }

  getProductDeliveryLocation(productId: number, deliveryLocationId: number): Observable<GetProductDeliveryLocationDto> {
    return this.apiService.get<GetProductDeliveryLocationDto>(`${this.path}/${productId}/${deliveryLocationId}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  getAllProductDeliveryLocations(): Observable<GetProductDeliveryLocationDto[]> {
    return this.apiService.get<GetProductDeliveryLocationDto[]>(this.path)
      .pipe(
        catchError(this.handleError)
      );
  }

  getProductsByDeliveryLocationId(deliveryLocationId: number): Observable<GetProductDeliveryLocationDto[]> {
    return this.apiService.get<GetProductDeliveryLocationDto[]>(`${this.path}/products/${deliveryLocationId}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  getDeliveryLocationsByProductId(productId: number): Observable<GetProductDeliveryLocationDto[]> {
    return this.apiService.get<GetProductDeliveryLocationDto[]>(`${this.path}/delivery-locations/${productId}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  createProductDeliveryLocation(productDeliveryLocation: CreateProductDeliveryLocationDto): Observable<void> {
    return this.apiService.post<void, CreateProductDeliveryLocationDto>(this.path, productDeliveryLocation)
      .pipe(
        catchError(this.handleError)
      );
  }

  deleteProductDeliveryLocation(productId: number, deliveryLocationId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${productId}/${deliveryLocationId}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    return throwError(error.message || 'An unexpected error occurred.');
  }
}
