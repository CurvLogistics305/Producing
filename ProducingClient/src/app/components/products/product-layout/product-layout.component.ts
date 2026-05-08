import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { ProductsService } from 'src/services/components/products/products.service';
import { ProductDetailsComponent } from '../product-details/product-details.component';

@Component({
  selector: 'app-product-layout',
  standalone: true,
  imports: [
    CommonModule,
    ProductDetailsComponent
  ],
  templateUrl: './product-layout.component.html',
  styleUrl: './product-layout.component.css'
})
export class ProductLayoutComponent implements OnInit, OnDestroy {
  product: GetProductDto | null = null;
  loading = true;
  errorMessage: string | null = null;

  private readonly destroy$ = new Subject<void>();

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly productsService: ProductsService
  ) { }

  ngOnInit(): void {
    const productId = Number(this.route.snapshot.paramMap.get('productId'));

    if (!productId) {
      this.errorMessage = 'Invalid product id.';
      this.loading = false;
      return;
    }

    this.productsService.getProductById(productId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: product => {
          this.product = product;
          this.loading = false;
        },
        error: () => {
          this.errorMessage = 'Failed to load product details.';
          this.loading = false;
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  goBack(): void {
    void this.router.navigate(['/products']);
  }

  goToEdit(): void {
    if (this.product) {
      void this.router.navigate(['/products/edit', this.product.productId]);
    }
  }
}
