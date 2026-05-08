import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateProductDocumentDto } from 'src/DTOs/products/productDocument/createProductDocumentDto';
import { GetProductDocumentDto } from 'src/DTOs/products/productDocument/getProductDocumentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ProductDocumentService {
  private readonly path = 'ProductDocuments';

  constructor(private apiService: ApiService) { }

  getAllProductDocuments(): Observable<GetProductDocumentDto[]> {
    return this.apiService.get<GetProductDocumentDto[]>(this.path);
  }

  createProductDocument(productDocument: CreateProductDocumentDto): Observable<void> {
    return this.apiService.post<void, CreateProductDocumentDto>(this.path, productDocument);
  }

  deleteProductDocument(productId: number, documentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${productId}/${documentId}`);
  }
}