import { Injectable } from '@angular/core';
import { BehaviorSubject, catchError, finalize, Observable, of, shareReplay, tap, throwError } from 'rxjs';
import { CreateCompleteProductDto } from 'src/DTOs/products/createCompleteProductDto';
import { CreateProductDto } from 'src/DTOs/products/createProductDto';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { ProductQueryParameters } from 'src/DTOs/products/queryParameters/productQueryParameters';
import { UpdateProductDto } from 'src/DTOs/products/updateProductDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ProductsService {
  private readonly path = 'Products';
  private readonly pagedCache = new Map<string, PaginatedResult<GetProductDto>>();

  // 🧠 Reactive store
  private productsSubject = new BehaviorSubject<GetProductDto[]>([]);
  private totalCountSubject = new BehaviorSubject<number>(0);
  private loadingSubject = new BehaviorSubject<boolean>(false);

  // Expose as observables
  products$ = this.productsSubject.asObservable();
  totalCount$ = this.totalCountSubject.asObservable();
  loading$ = this.loadingSubject.asObservable();

  constructor(private apiService: ApiService) { }

  getProductById(productId: number): Observable<GetProductDto> {
    return this.apiService.getById<GetProductDto>(this.path, productId).pipe(
      catchError(this.handleError<GetProductDto>('getProductById'))
    );
  }

  getPagedProducts(params: ProductQueryParameters): Observable<PaginatedResult<GetProductDto>> {
    const key = JSON.stringify(params);
    this.loadingSubject.next(true);

    // if (this.pagedCache.has(key)) {
    //   const cached = this.pagedCache.get(key)!;
    //   this.productsSubject.next(cached.items);
    //   this.totalCountSubject.next(cached.totalCount);
    //   this.loadingSubject.next(false);
    //   return of(cached);
    // }
    if (this.pagedCache.has(key)) {
      const cached = this.pagedCache.get(key)!;
      this.productsSubject.next([...cached.items]);
      this.totalCountSubject.next(cached.totalCount);
      this.loadingSubject.next(false);
      return of(cached);
    }

    return this.apiService
      .get<PaginatedResult<GetProductDto>>(`${this.path}/paged`, {
        params: this.apiService.convertToHttpParams(params)
      })
      .pipe(
        // tap(res => {
        //   this.pagedCache.set(key, res);
        //   this.productsSubject.next(res.items);
        //   this.totalCountSubject.next(res.totalCount);
        // }),
        tap(res => {
          this.pagedCache.set(key, res);
          this.productsSubject.next([...res.items]);
          this.totalCountSubject.next(res.totalCount);
        }),
        finalize(() => this.loadingSubject.next(false)),
        catchError(err => {
          console.error('❌ getPagedProducts failed', err);
          this.productsSubject.next([]);
          this.totalCountSubject.next(0);
          this.loadingSubject.next(false);
          return of({ items: [], totalCount: 0 });
        })
      );
  }

  invalidateCache(): void {
    this.pagedCache.clear();
  }

  addProductToList(newProduct: GetProductDto): void {
    const current = this.productsSubject.value;
    this.productsSubject.next([newProduct, ...current]);
    this.totalCountSubject.next(this.totalCountSubject.value + 1);

    this.invalidateCache();
  }

  //NOTE: TO BE IGNORED
  getAllProducts(): Observable<GetProductDto[]> {
    return this.apiService.get<GetProductDto[]>(this.path).pipe(
      catchError(this.handleError<GetProductDto[]>('getAllProducts'))
    );
  }

  createProduct(product: CreateProductDto): Observable<GetProductDto> {
    return this.apiService.post<GetProductDto, CreateProductDto>(this.path, product).pipe(
      catchError(this.handleError<GetProductDto>('createProduct'))
    );
  }

  updateProduct(productId: number, product: UpdateProductDto): Observable<void> {
    return this.apiService.put<void, UpdateProductDto>(`${this.path}/${productId}`, product).pipe(
      catchError(this.handleError<void>('updateProduct'))
    );
  }

  deleteProduct(productId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${productId}`).pipe(
      catchError(this.handleError<void>('deleteProduct'))
    );
  }

  createCompleteProduct(
    completeProductDto: CreateCompleteProductDto
  ): Observable<GetProductDto> {
    return this.apiService.post<GetProductDto, CreateCompleteProductDto>(
      `${this.path}/CreateCompleteProduct`,
      completeProductDto
    );
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(`${operation} failed: ${error.message}`);
      return throwError(() => new Error(`${operation} failed: ${error.message}`));
    };
  }
}

// getPagedProducts(params: ProductQueryParameters): Observable<PaginatedResult<GetProductDto>> {
//   return this.apiService.get<PaginatedResult<GetProductDto>>(
//     `${this.path}/paged`,
//     { params: this.apiService.convertToHttpParams(params) }
//   );
// }
//Subject based stream
// getPagedProducts(params: ProductQueryParameters): Observable<PaginatedResult<GetProductDto>> {
//   const key = JSON.stringify(params);

//   // quick cache to prevent identical double-requests (optional)
//   if (this.pagedCache.has(key)) return of(this.pagedCache.get(key)!);

//   return this.apiService
//     .get<PaginatedResult<GetProductDto>>(`${this.path}/paged`, {
//       params: this.apiService.convertToHttpParams(params),
//     })
//     .pipe(
//       tap(res => this.pagedCache.set(key, res)),
//       shareReplay(1)
//     );
// }