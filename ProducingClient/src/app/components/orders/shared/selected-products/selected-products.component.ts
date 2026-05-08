import { NgFor, NgIf } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { ProductsService } from 'src/services/components/products/products.service';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { forkJoin, catchError, of } from 'rxjs';
import { OrderProductSelection } from 'src/DTOs/orders/orderProduct/ad-hoc/orderProductSelection';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { SelectedProductsService } from 'src/services/shared/selected-products.service';

// @Component({
//   selector: 'app-selected-products',
//   standalone: true,
//   imports: [FormsModule, NgIf, NgFor, MatIconModule, MatProgressSpinnerModule],
//   templateUrl: './selected-products.component.html',
//   styleUrl: './selected-products.component.css',
// })
// export class SelectedProductsComponent implements OnInit { // OnChanges

//   selectedProducts: GetProductDto[] = [];
//   // availableUnits: string[] = ['kg', 'g', 'lb', 'oz', 'l', 'ml', 'piece', 'box', 'pallet'];
//   availableUnits = ['Pieces', 'Pallets', 'Cases', 'Boxes'];

//   defaultTempUnit = 'F';

//   isLoading = false;

//   constructor(
//     private productsService: ProductsService,
//     private selectedProductsService: SelectedProductsService,
//     private cdr: ChangeDetectorRef,
//     private toastr: ToastrService
//   ) { }

//   ngOnInit() {
//     this.selectedProductsService.selectedProductIds$.subscribe(ids => {
//       // Get currently shown productIds
//       const existingIds = this.selectedProducts.map(p => p.productId);

//       // Add new products
//       const toAdd = ids.filter(id => !existingIds.includes(id));
//       if (toAdd.length > 0) {
//         this.fetchAndAddProducts(toAdd);
//       }

//       // Remove ones that are no longer selected
//       this.selectedProducts = this.selectedProducts.filter(p => ids.includes(p.productId));
//       this.cdr.detectChanges(); // Ensure UI updates
//     });
//   }

//   private fetchAndAddProducts(ids: number[]) {
//     forkJoin(
//       ids.map(id => this.productsService.getProductById(id).pipe(catchError(() => of(null))))
//     ).subscribe(products => {
//       const valid = products.filter(p => p !== null) as GetProductDto[];
//       this.selectedProducts.push(...valid);
//       this.cdr.detectChanges(); // Trigger UI update
//     });
//   }

//   loadSelectedProducts(ids: number[]) {
//     this.isLoading = true;
//     const uniqueIds = [...new Set(ids)];

//     forkJoin(
//       uniqueIds.map(id =>
//         this.productsService.getProductById(id).pipe(catchError(() => of(null)))
//       )
//     ).subscribe(products => {
//       this.selectedProducts = products.filter(p => p !== null) as GetProductDto[];
//       this.isLoading = false;
//       this.cdr.detectChanges();
//     });
//   }

//   removeProduct(productId: number) {
//     this.selectedProductsService.removeProductFromSelection(productId);
//   }

//   trackByProductId(index: number, product: GetProductDto): number {
//     return product.productId;
//   }

//   incrementQuantity(productId: number): void {
//     const current = this.getProductSelection(productId);
//     const newQty = current.orderedQuantity + 1;
//     this.updateOrderedQuantity(productId, newQty);
//   }

//   decrementQuantity(productId: number): void {
//     const current = this.getProductSelection(productId);

//     if (current.orderedQuantity <= 1) {
//       this.toastr.warning('To remove the product, use the remove button.');
//       return;
//     }

//     const newQty = current.orderedQuantity - 1;
//     this.updateOrderedQuantity(productId, newQty);
//   }

//   updateOrderedQuantity(productId: number, newQuantity: number): void {
//     if (newQuantity < 1) {
//       this.toastr.warning('Quantity must be at least 1.');
//       return;
//     }

//     this.selectedProductsService.updateSelection(productId, {
//       orderedQuantity: newQuantity
//     });
//   }

//   updateProductTemperature(productId: number, value: number): void {
//     this.selectedProductsService.updateSelection(productId, { temperature: value });
//   }

//   updateTemperatureType(productId: number, type: string): void {
//     this.selectedProductsService.updateSelection(productId, { temperatureType: type });
//   }

//   updatePrice(productId: number, value: number) {
//     if (value < 0) {
//       this.toastr.warning('Price cannot be negative.');
//       return;
//     }

//     this.selectedProductsService.updateSelection(productId, { price: value });
//   }

//   updateCost(productId: number, value: number) {
//     if (value < 0) {
//       this.toastr.warning('Cost cannot be negative.');
//       return;
//     }
//     this.selectedProductsService.updateSelection(productId, { cost: value });
//   }

//   updatePallets(productId: number, value: number) {
//     if (value < 0) {
//       this.toastr.warning('Pallets cannot be negative.');
//       return;
//     }
//     this.selectedProductsService.updateSelection(productId, { pallets: value });
//   }

//   updateUOM(productId: number, value: string) {
//     this.selectedProductsService.updateSelection(productId, { uom: value });
//   }

//   updateConventional(productId: number, value: boolean) {
//     this.selectedProductsService.updateSelection(productId, { conventional: value });
//   }

//   updateSelection(productId: number, updated: Partial<OrderProductSelection>) {
//     this.selectedProductsService.updateSelection(productId, updated);
//   }

//   getProductSelection(productId: number): OrderProductSelection {
//     const selection = this.selectedProductsService.orderProductSelections.find(p => p.productId === productId);

//     return selection ?? {
//       productId,
//       orderedQuantity: 1,
//       quantityUnit: '',
//       uom: null,
//       pallets: null,
//       requiresOrganicCertification: false,
//       organicCertificationVerified: false,
//       conventional: false,
//       price: 0,
//       cost: 0,
//       temperature: null,
//       temperatureType: 'F',
//       pickupNumber: null,
//       label: null
//     };
//   }

//   onNumericFocus(event: FocusEvent) {
//     const input = event.target as HTMLInputElement;

//     // Only auto-select if value is 0 or empty
//     if (input.value === '0' || input.value === '0.00') {
//       // Delay required so browser finishes focus
//       setTimeout(() => input.select(), 0);
//     }
//   }

//   parseCurrency(value: string | number): number {
//     if (value === null || value === '') return 0;
//     return Number(value.toString().replace(/[^0-9.]/g, '')) || 0;
//   }

//   formatCurrency(productId: number, field: 'price' | 'cost') {
//     const selection = this.getProductSelection(productId);
//     const value = selection[field];

//     this.updateSelection(productId, {
//       [field]: Number(value.toFixed(2))
//     });
//   }
// }
