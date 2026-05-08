import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateProductPackageDto } from 'src/DTOs/products/packages/productPackage/createProductPackageDto';
import { GetProductPackageDto } from 'src/DTOs/products/packages/productPackage/getProductPackageDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ProductPackageService {
  private readonly path = 'ProductPackages';

  constructor(private apiService: ApiService) { }

  getProductPackage(productId: number, packageId: number): Observable<GetProductPackageDto> {
    return this.apiService.get<GetProductPackageDto>(`${this.path}/${productId}/${packageId}`);
  }

  getAllProductPackages(): Observable<GetProductPackageDto[]> {
    return this.apiService.get<GetProductPackageDto[]>(this.path);
  }

  getProductsByPackageId(packageId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/products/${packageId}`);
  }

  getPackagesByProductId(productId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/packages/${productId}`);
  }

  createProductPackage(productPackage: CreateProductPackageDto): Observable<void> {
    return this.apiService.post<void, CreateProductPackageDto>(this.path, productPackage);
  }

  deleteProductPackage(productId: number, packageId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${productId}/${packageId}`);
  }
}