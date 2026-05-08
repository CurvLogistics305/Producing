import { Injectable } from '@angular/core';
import { catchError, Observable, throwError } from 'rxjs';
import { CreateProductNoteDto } from 'src/DTOs/products/productNote/createProductNoteDto';
import { GetProductNoteDto } from 'src/DTOs/products/productNote/getProductNoteDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ProductNotesService {
  private readonly path = 'ProductNotes';

  constructor(private apiService: ApiService) { }

  getProductNoteByIds(productId: number, noteId: number): Observable<GetProductNoteDto> {
    // Construct the URL manually with both IDs
    const url = `${this.path}/${productId}/${noteId}`;
    return this.apiService.get<GetProductNoteDto>(url)
      .pipe(
        catchError(this.handleError)
      );
  }

  getAllProductNotesByProductId(productId: number): Observable<GetProductNoteDto[]> {
    const url = `${this.path}/by-product/${productId}`;
    return this.apiService.get<GetProductNoteDto[]>(url)
      .pipe(
        catchError(this.handleError)
      );
  }

  createProductNote(productNote: CreateProductNoteDto): Observable<void> {
    return this.apiService.post<void, CreateProductNoteDto>(this.path, productNote)
      .pipe(
        catchError(this.handleError)
      );
  }

  deleteProductNote(productId: number, noteId: number): Observable<void> {
    const url = `${this.path}/${productId}/${noteId}`;
    return this.apiService.delete<void>(url)
      .pipe(
        catchError(this.handleError)
      );
  }

  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    return throwError(error.message || 'An unexpected error occurred.');
  }
}
