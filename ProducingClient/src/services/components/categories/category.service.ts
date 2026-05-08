import { Injectable } from '@angular/core';
import { catchError, Observable, throwError } from 'rxjs';
import { CreateCategoryDto } from 'src/DTOs/category/createCategoryDto';
import { GetCategoryDto } from 'src/DTOs/category/getCategoryDto';
import { UpdateCategoryDto } from 'src/DTOs/category/updateCategoryDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {
  private readonly path = 'Categories';

  constructor(private apiService: ApiService) { }

  getCategoryById(categoryId: number): Observable<GetCategoryDto> {
    return this.apiService.getById<GetCategoryDto>(this.path, categoryId).pipe(
      catchError(this.handleError<GetCategoryDto>('getCategoryById'))
    );
  }

  getAllCategories(): Observable<GetCategoryDto[]> {
    return this.apiService.get<GetCategoryDto[]>(this.path).pipe(
      catchError(this.handleError<GetCategoryDto[]>('getAllCategories'))
    );
  }

  createCategory(category: CreateCategoryDto): Observable<GetCategoryDto> {
    return this.apiService.post<GetCategoryDto, CreateCategoryDto>(this.path, category).pipe(
      catchError(this.handleError<GetCategoryDto>('createCategory'))
    );
  }

  updateCategory(categoryId: number, category: UpdateCategoryDto): Observable<void> {
    return this.apiService.put<void, UpdateCategoryDto>(`${this.path}/${categoryId}`, category).pipe(
      catchError(this.handleError<void>('updateCategory'))
    );
  }

  deleteCategory(categoryId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${categoryId}`).pipe(
      catchError(this.handleError<void>('deleteCategory'))
    );
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(`${operation} failed: ${error.message}`);
      return throwError(() => new Error(`${operation} failed: ${error.message}`));
    };
  }
}
