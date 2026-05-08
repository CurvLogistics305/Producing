import { NgIf, NgFor } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateCategoryDto } from 'src/DTOs/category/createCategoryDto';
import { GetCategoryDto } from 'src/DTOs/category/getCategoryDto';
import { UpdateCategoryDto } from 'src/DTOs/category/updateCategoryDto';
import { JwtService } from 'src/services/auth/jwt.service';
import { CategoryService } from 'src/services/components/categories/category.service';

@Component({
  selector: 'app-product-category-selector',
  standalone: true,
  imports: [
    FormsModule,
    NgIf,
    NgFor
  ],
  templateUrl: './product-category-selector.component.html',
  styleUrl: './product-category-selector.component.css'
})
export class ProductCategorySelectorComponent implements OnInit {
  @Output() productCategorySelected = new EventEmitter<number>();

  productCategories: GetCategoryDto[] = [];
  selectedCategoryId: number | undefined; // optional

  // Admin/SuperAdmin
  canManageCategories = false;

  // UI state
  editingCategory = false;
  creatingNewCategory = false;

  // models
  editCategory: UpdateCategoryDto = { name: '' };
  newCategory: CreateCategoryDto = { name: '' };

  constructor(
    private categoryService: CategoryService,
    private toastr: ToastrService,
    private jwtService: JwtService
  ) { }

  ngOnInit(): void {
    this.canManageCategories =
      this.jwtService.hasRole('Admin') ||
      this.jwtService.hasRole('SuperAdmin');

    this.loadCategories();
  }

  loadCategories() {
    this.categoryService.getAllCategories().subscribe({
      next: (categories) => (this.productCategories = categories),
      error: () => this.toastr.error('Failed to load product categories.')
    });
  }

  emitSelection() {
    if (this.selectedCategoryId) {
      this.productCategorySelected.emit(this.selectedCategoryId);
    } else {
      // optional: emit 0 or do nothing
      // this.productCategorySelected.emit(0);
    }
  }

  // --- CREATE ---
  toggleCreateCategory(event?: Event) {
    event?.preventDefault();
    this.creatingNewCategory = true;
    this.editingCategory = false;
  }

  cancelCreateCategory(event?: Event) {
    event?.preventDefault();
    this.creatingNewCategory = false;
    this.newCategory = { name: '' };
  }

  createProductCategory() {
    if (!this.canManageCategories) return;

    if (!this.newCategory.name?.trim()) {
      this.toastr.error('Product category name cannot be empty.');
      return;
    }

    const dto: CreateCategoryDto = { name: this.newCategory.name.trim() };

    this.categoryService.createCategory(dto).subscribe({
      next: (createdCategory: GetCategoryDto) => {
        this.productCategories = [...this.productCategories, createdCategory];
        this.selectedCategoryId = createdCategory.categoryId;
        this.emitSelection();

        this.toastr.success('Product category created!');
        this.cancelCreateCategory();
      },
      error: () => this.toastr.error('Failed to create product category.')
    });
  }

  // --- EDIT ---
  startEditCategory() {
    if (!this.canManageCategories) return;
    if (!this.selectedCategoryId) return;

    const selected = this.productCategories.find(c => c.categoryId === this.selectedCategoryId);
    if (!selected) return;

    this.editCategory = { name: selected.name };
    this.editingCategory = true;
    this.creatingNewCategory = false;
  }

  cancelEditCategory() {
    this.editingCategory = false;
    this.editCategory = { name: '' };
  }

  updateProductCategory() {
    if (!this.canManageCategories) return;
    const id = this.selectedCategoryId;
    if (!id) return;

    if (!this.editCategory.name?.trim()) {
      this.toastr.error('Category name cannot be empty.');
      return;
    }

    this.categoryService.updateCategory(id, { name: this.editCategory.name.trim() }).subscribe({
      next: () => {
        const index = this.productCategories.findIndex(c => c.categoryId === id);
        if (index !== -1) {
          const updated: GetCategoryDto = {
            ...this.productCategories[index],
            name: this.editCategory.name.trim()
          };

          this.productCategories = [
            ...this.productCategories.slice(0, index),
            updated,
            ...this.productCategories.slice(index + 1)
          ];
        }

        this.toastr.success('Product category updated!');
        this.cancelEditCategory();
      },
      error: () => this.toastr.error('Failed to update product category.')
    });
  }
}
// export class ProductCategorySelectorComponent implements OnInit {
//   @Output() productCategorySelected = new EventEmitter<number>();

//   productCategories: GetCategoryDto[] = [];
//   selectedCategoryId: number | null = null;
//   isCreatingNew = false;
//   newCategoryName = '';

//   constructor(
//     private categoryService: CategoryService,
//     private toastr: ToastrService
//   ) { }

//   ngOnInit(): void {
//     this.loadCategories();
//   }

//   loadCategories() {
//     this.categoryService.getAllCategories().subscribe({
//       next: (categories) => this.productCategories = categories,
//       error: () => this.toastr.error('Failed to load product categories.')
//     });
//   }

//   emitSelection() {
//     if (this.selectedCategoryId !== null) {
//       this.productCategorySelected.emit(this.selectedCategoryId);
//     }
//   }

//   toggleCreate() {
//     this.isCreatingNew = !this.isCreatingNew;
//   }

//   createProductCategory() {
//     if (!this.newCategoryName.trim()) {
//       this.toastr.error('Product category name cannot be empty.');
//       return;
//     }

//     const dto: CreateCategoryDto = {
//       name: this.newCategoryName.trim()
//     };

//     this.categoryService.createCategory(dto).subscribe({
//       next: (createdCategory: GetCategoryDto) => {
//         // const newCategory: GetCategoryDto = {
//         //   categoryId: createdId,
//         //   name: this.newCategoryName.trim()
//         // };

//         this.productCategories = [...this.productCategories, createdCategory];
//         this.selectedCategoryId = createdCategory.categoryId;
//         this.emitSelection();

//         this.toastr.success('Product category created!');
//         this.newCategoryName = '';
//         this.isCreatingNew = false;
//       },
//       error: () => this.toastr.error('Failed to create product category.')
//     });
//   }
// }
