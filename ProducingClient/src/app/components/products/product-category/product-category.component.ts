import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GetCategoryDto } from 'src/DTOs/category/getCategoryDto';
import { CategoryService } from 'src/services/components/categories/category.service';

@Component({
  selector: 'app-product-category',
  standalone: true,
  imports: [FormsModule, NgFor, NgIf],
  templateUrl: './product-category.component.html',
  styleUrl: './product-category.component.css'
})
export class ProductCategoryComponent implements OnInit {
  categoryId: number = 0;
  categories: GetCategoryDto[] = [];
  loading = false;
  errorMessage: string | null = null;

  @Output() categoryUpdate = new EventEmitter<number>();

  constructor(private categoryService: CategoryService) { }

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories() {
    this.loading = true;
    this.categoryService.getAllCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading categories:', err);
        this.errorMessage = 'Failed to load categories';
        this.loading = false;
      }
    });
  }

  onCategoryChange() {
    this.categoryUpdate.emit(this.categoryId);
  }
}