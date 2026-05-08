import { CommonModule } from '@angular/common';
import { Component, ElementRef, EventEmitter, Input, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Subject, filter, firstValueFrom, takeUntil } from 'rxjs';
import { GetCategoryDto } from 'src/DTOs/category/getCategoryDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { CreateCompleteProductDto } from 'src/DTOs/products/createCompleteProductDto';
import { CreateProductDto } from 'src/DTOs/products/createProductDto';
import { GetWeightDto } from 'src/DTOs/products/metrics/weight/getWeightDto';
import { GetProductStatusDto } from 'src/DTOs/products/productStatus/getProductStatusDto';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { CategoryService } from 'src/services/components/categories/category.service';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { ProductStatusService } from 'src/services/components/products/product-status.service';
import { ProductsService } from 'src/services/components/products/products.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';
import { WeightHandlerComponent } from '../shared/weight-handler/weight-handler.component';

@Component({
  selector: 'app-create-product',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    WeightHandlerComponent
  ],
  templateUrl: './create-product.component.html',
  styleUrl: './create-product.component.css'
})
export class CreateProductComponent implements OnInit, OnDestroy {
  @Input() returnToList = true;
  @Output() productCreated = new EventEmitter<GetProductDto>();

  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  productDto: CreateProductDto = {
    customId: '',
    name: '',
    description: '',
    note: '',
    categoryId: undefined,
    productStatusId: 0,
    countryId: 0,
    weightId: 0,
    catchWeightType: '',
    isOrganicCertified: false,
    organicCertificationVerified: false,
    conventional: false,
    imageUrl: '',
    authorId: ''
  };

  categories: GetCategoryDto[] = [];
  productStatuses: GetProductStatusDto[] = [];
  countries: GetCountryDto[] = [];

  imageFile: File | null = null;
  imagePreviewUrl: string | null = null;
  validationErrors: string[] = [];
  isLoading = false;
  currentUserId: string | null = null;

  private readonly destroy$ = new Subject<void>();

  constructor(
    private readonly productsService: ProductsService,
    private readonly productStatusService: ProductStatusService,
    private readonly categoryService: CategoryService,
    private readonly countryService: CountryService,
    private readonly fileService: FileService,
    private readonly userService: UserService,
    private readonly toastr: ToastrService,
    private readonly router: Router
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        this.currentUserId = user?.userId ?? null;
      });

    this.loadDropdownData();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadDropdownData(): void {
    this.categoryService.getAllCategories()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: categories => (this.categories = categories),
        error: () => this.toastr.error('Failed to load categories.')
      });

    this.productStatusService.getAllProductStatuses()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: statuses => (this.productStatuses = statuses),
        error: () => this.toastr.error('Failed to load product statuses.')
      });

    this.countryService.getAllCountries()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: countries => (this.countries = countries),
        error: () => this.toastr.error('Failed to load countries.')
      });
  }

  goBack(): void {
    if (this.returnToList) {
      void this.router.navigate(['/products']);
    }
  }

  getSelectedStatusName(): string {
    return this.productStatuses.find(status => status.productStatusId === this.productDto.productStatusId)?.statusName || 'Unselected';
  }

  getSelectedCountryName(): string {
    return this.countries.find(country => country.countryId === this.productDto.countryId)?.countryName || 'N/A';
  }

  getSelectedCategoryName(): string {
    return this.categories.find(category => category.categoryId === this.productDto.categoryId)?.name || 'N/A';
  }

  getSelectedWeightLabel(): string {
    return this.productDto.weightId ? `Weight #${this.productDto.weightId}` : 'N/A';
  }

  triggerFileInput(): void {
    this.fileInput.nativeElement.click();
  }

  async onImageSelect(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.toastr.error('Image size must be less than 5MB.');
      return;
    }

    try {
      this.imagePreviewUrl = await this.fileService.generatePreview(file);
      this.imageFile = file;
    } catch {
      this.toastr.error('Failed to load image preview.');
    }
  }

  onWeightSelected(weightId: number): void {
    this.productDto.weightId = weightId;
  }

  validateProduct(): string[] {
    const errors: string[] = [];

    if (!this.productDto.name?.trim()) {
      errors.push("You're missing the Product Name.");
    }

    if (!this.productDto.customId?.trim()) {
      errors.push("You're missing the Custom ID.");
    }

    if (!this.productDto.productStatusId) {
      errors.push("You're missing the Product Status.");
    }

    if (!this.productDto.countryId) {
      errors.push("You're missing the Country of Origin.");
    }

    if (!this.productDto.weightId) {
      errors.push("You're missing the Weight definition.");
    }

    return errors;
  }

  async onSubmit(): Promise<void> {
    this.validationErrors = this.validateProduct();

    if (this.validationErrors.length > 0) {
      this.toastr.error('Please fix the errors below.');
      return;
    }

    try {
      this.isLoading = true;
      const userId = await this.requireCurrentUserId();

      let imageUrl = this.productDto.imageUrl;
      if (this.imageFile) {
        const uploadedFile = await firstValueFrom(
          this.fileService.uploadFile(this.imageFile, 'ProductImage', userId)
        );
        imageUrl = this.fileService.constructFileUrl(uploadedFile.filePath);
      }

      const completeProductDto: CreateCompleteProductDto = {
        customId: this.productDto.customId.trim(),
        name: this.productDto.name.trim(),
        description: this.productDto.description?.trim() || '',
        note: this.productDto.note?.trim() || '',
        imageUrl,
        categoryId: this.productDto.categoryId,
        productStatusId: this.productDto.productStatusId,
        countryId: this.productDto.countryId,
        weightId: this.productDto.weightId,
        catchWeightType: this.productDto.catchWeightType?.trim() || '',
        isOrganicCertified: this.productDto.isOrganicCertified,
        organicCertificationVerified: this.productDto.organicCertificationVerified,
        conventional: this.productDto.conventional,
        createdById: userId
      };

      const created = await firstValueFrom(
        this.productsService.createCompleteProduct(completeProductDto)
      );

      this.toastr.success(`Product "${created.name}" created successfully.`);
      this.productsService.addProductToList(created);

      if (this.returnToList) {
        void this.router.navigate(['/products/view', created.productId]);
      } else {
        this.productCreated.emit(created);
      }
    } catch {
      this.toastr.error('Failed to create product.');
    } finally {
      this.isLoading = false;
    }
  }

  private async requireCurrentUserId(): Promise<string> {
    if (this.currentUserId) {
      return this.currentUserId;
    }

    const user = await firstValueFrom(
      this.userService.currentUser$.pipe(
        filter((currentUser): currentUser is NonNullable<typeof currentUser> => !!currentUser?.userId)
      )
    );

    this.currentUserId = user.userId;
    return user.userId;
  }
}
