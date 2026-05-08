import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { ProductsService } from 'src/services/components/products/products.service';
import { NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
// import { SelectedProductsComponent } from '../selected-products/selected-products.component';
import { CreateProductComponent } from 'src/app/components/products/create-product/create-product.component';
import { SelectedProductsService } from 'src/services/shared/selected-products.service';
import { ToastrService } from 'ngx-toastr';

// @Component({
//   selector: 'app-product-selector',
//   standalone: true,
//   imports: [FormsModule, NgIf, NgFor, MatIconModule],
//   templateUrl: './product-selector.component.html',
//   styleUrl: './product-selector.component.css',
// })
// export class ProductSelectorComponent implements OnInit {
//   products: GetProductDto[] = [];
//   filteredProducts: GetProductDto[] = [];
//   searchTerm: string = '';

//   showAllProducts = false;
//   initialProductLimit = 5;

//   isProcessing = false;

//   constructor(
//     private productService: ProductsService,
//     private dialog: MatDialog,
//     private selectedProductsService: SelectedProductsService,
//     private toastr: ToastrService
//   ) { }

//   ngOnInit(): void {
//     this.loadProducts();
//   }

//   loadProducts() {
//     this.productService.getAllProducts().subscribe({
//       next: (data) => {
//         this.products = data ?? [];
//         this.filteredProducts = [...this.products];
//       },
//       error: (err) => console.error('Error loading products', err),
//     });
//   }

//   get visibleProducts() {
//     if (!this.showAllProducts && !this.searchTerm) {
//       return this.filteredProducts.slice(0, this.initialProductLimit);
//     }
//     return this.filteredProducts;
//   }

//   toggleShowAll() {
//     this.showAllProducts = !this.showAllProducts;
//   }

//   filterProducts() {
//     if (!this.searchTerm) {
//       this.filteredProducts = [...this.products];
//       return;
//     }

//     const term = this.searchTerm.toLowerCase();
//     this.filteredProducts = this.products.filter(
//       (product) =>
//         product.name.toLowerCase().includes(term) ||
//         (product.customId && product.customId.toLowerCase().includes(term))
//     );
//   }

//   selectProduct(product: GetProductDto) {
//     if (this.isProcessing) return;
//     this.isProcessing = true;

//     const isSelected = this.selectedProductsService.selectedProductIds.includes(
//       product.productId
//     );
//     if (isSelected) {
//       this.selectedProductsService.removeProductFromSelection(
//         product.productId
//       );
//     } else {
//       this.selectedProductsService.addProductToSelection(product.productId);
//     }

//     setTimeout(() => (this.isProcessing = false), 300);
//   }

//   isSelected(productId: number): boolean {
//     return this.selectedProductsService.selectedProductIds.includes(productId);
//   }

//   openProductCreator() {
//     const dialogRef = this.dialog.open(CreateProductComponent, {
//       width: '800px',
//       height: '800px',
//       panelClass: 'new-product-dialog-container',
//       // NOTE: Dialog box styling is handled via a custom class in styles.css
//     });

//     const instance = dialogRef.componentInstance;
//     instance.returnToList = false;

//     instance.productCreated.subscribe((newProduct: GetProductDto) => {
//       if (!newProduct) return;

//       this.products = [newProduct, ...this.products];

//       this.filterProducts();

//       this.selectProduct(newProduct);

//       this.toastr.success(`Added ${newProduct.name}`);
//       dialogRef.close(newProduct);
//     });

//     dialogRef.afterClosed().subscribe((newProduct: GetProductDto) => {
//       if (newProduct) {
//         // this.products.unshift(newProduct);
//         // this.filteredProducts.unshift(newProduct);
//         // this.selectProduct(newProduct); // auto-select newly created
//         console.log('Dialog closed with new product', newProduct);
//       }
//     });
//   }
// }