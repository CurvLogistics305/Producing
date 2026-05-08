import { Injectable } from '@angular/core';
import { catchError, Observable, throwError } from 'rxjs';
import { CreateProductPickUpLocationDto } from 'src/DTOs/products/packages/productPickUpLocation/createProductPickUpLocationDto';
import { GetProductPickUpLocationDto } from 'src/DTOs/products/packages/productPickUpLocation/getProductPickUpLocation';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ProductPickUpLocationService {
  private readonly path = 'ProductPickUpLocations';

  constructor(private apiService: ApiService) { }

  getProductPickUpLocation(productId: number, pickUpLocationId: number): Observable<GetProductPickUpLocationDto> {
    const url = `${this.path}/${productId}/${pickUpLocationId}`;
    return this.apiService.get<GetProductPickUpLocationDto>(url)
      .pipe(
        catchError(this.handleError)
      );
  }

  getAllProductPickUpLocations(): Observable<GetProductPickUpLocationDto[]> {
    return this.apiService.get<GetProductPickUpLocationDto[]>(this.path)
      .pipe(
        catchError(this.handleError)
      );
  }

  getPickUpLocationIdsByProductId(productId: number): Observable<number[]> {
    const url = `${this.path}/pickup-locations/${productId}`;
    return this.apiService.get<number[]>(url)
      .pipe(
        catchError(this.handleError)
      );
  }

  getProductIdsByPickUpLocationId(pickUpLocationId: number): Observable<number[]> {
    const url = `${this.path}/products/${pickUpLocationId}`;
    return this.apiService.get<number[]>(url)
      .pipe(
        catchError(this.handleError)
      );
  }

  createProductPickUpLocation(productPickUpLocationDto: CreateProductPickUpLocationDto): Observable<void> {
    return this.apiService.post<void, CreateProductPickUpLocationDto>(this.path, productPickUpLocationDto)
      .pipe(
        catchError(this.handleError)
      );
  }

  deleteProductPickUpLocation(productId: number, pickUpLocationId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${productId}/${pickUpLocationId}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    return throwError(error.message || 'An unexpected error occurred.');
  }
}