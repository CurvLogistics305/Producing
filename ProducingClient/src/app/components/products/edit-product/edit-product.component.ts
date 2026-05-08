import { CommonModule } from '@angular/common';
import { Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Subject, filter, firstValueFrom, takeUntil } from 'rxjs';
import { GetCategoryDto } from 'src/DTOs/category/getCategoryDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { GetProductStatusDto } from 'src/DTOs/products/productStatus/getProductStatusDto';
import { UpdateProductDto } from 'src/DTOs/products/updateProductDto';
import { CategoryService } from 'src/services/components/categories/category.service';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { ProductStatusService } from 'src/services/components/products/product-status.service';
import { ProductsService } from 'src/services/components/products/products.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';
import { WeightHandlerComponent } from '../shared/weight-handler/weight-handler.component';

@Component({
  selector: 'app-edit-product',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    WeightHandlerComponent
  ],
  templateUrl: './edit-product.component.html',
  styleUrl: './edit-product.component.css'
})
export class EditProductComponent implements OnInit, OnDestroy {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  productId = 0;
  product!: GetProductDto;
  updateDto!: UpdateProductDto;

  categories: GetCategoryDto[] = [];
  productStatuses: GetProductStatusDto[] = [];
  countries: GetCountryDto[] = [];

  imageFile: File | null = null;
  imagePreviewUrl: string | null = null;
  validationErrors: string[] = [];
  isLoading = true;
  isSaving = false;
  hasChanges = false;
  currentUserId: string | null = null;

  private readonly destroy$ = new Subject<void>();

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly productsService: ProductsService,
    private readonly productStatusService: ProductStatusService,
    private readonly categoryService: CategoryService,
    private readonly countryService: CountryService,
    private readonly fileService: FileService,
    private readonly userService: UserService,
    private readonly toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        this.currentUserId = user?.userId ?? null;
      });

    this.productId = Number(this.route.snapshot.paramMap.get('productId'));
    if (!this.productId) {
      void this.router.navigate(['/products']);
      return;
    }

    this.loadDropdownData();
    this.loadProduct();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadDropdownData(): void {
    this.categoryService.getAllCategories().pipe(takeUntil(this.destroy$)).subscribe({
      next: categories => (this.categories = categories),
      error: () => this.toastr.error('Failed to load categories.')
    });

    this.productStatusService.getAllProductStatuses().pipe(takeUntil(this.destroy$)).subscribe({
      next: statuses => (this.productStatuses = statuses),
      error: () => this.toastr.error('Failed to load product statuses.')
    });

    this.countryService.getAllCountries().pipe(takeUntil(this.destroy$)).subscribe({
      next: countries => (this.countries = countries),
      error: () => this.toastr.error('Failed to load countries.')
    });
  }

  loadProduct(): void {
    this.productsService.getProductById(this.productId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: product => {
          this.product = product;
          this.imagePreviewUrl = product.imageUrl || null;
          this.updateDto = this.mapToUpdateDto(product);
          this.isLoading = false;
        },
        error: () => {
          this.toastr.error('Failed to load product.');
          void this.router.navigate(['/products']);
        }
      });
  }

  goBack(): void {
    void this.router.navigate(['/products/view', this.productId]);
  }

  markDirty(): void {
    this.hasChanges = true;
  }

  getSelectedStatusName(): string {
    return this.productStatuses.find(status => status.productStatusId === this.updateDto.productStatusId)?.statusName
      || this.product?.productStatus?.statusName
      || 'Unselected';
  }

  getSelectedCountryName(): string {
    return this.countries.find(country => country.countryId === this.updateDto.countryId)?.countryName
      || this.product?.country?.countryName
      || 'N/A';
  }

  getSelectedCategoryName(): string {
    return this.categories.find(category => category.categoryId === this.updateDto.categoryId)?.name
      || this.product?.category?.name
      || 'N/A';
  }

  getSelectedWeightLabel(): string {
    return this.updateDto.weightId ? `Weight #${this.updateDto.weightId}` : 'N/A';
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
      this.markDirty();
    } catch {
      this.toastr.error('Failed to load image preview.');
    }
  }

  onWeightSelected(weightId: number): void {
    this.updateDto.weightId = weightId;
    this.markDirty();
  }

  validateProduct(): string[] {
    const errors: string[] = [];

    if (!this.updateDto.name?.trim()) errors.push("You're missing the Product Name.");
    if (!this.updateDto.customId?.trim()) errors.push("You're missing the Custom ID.");
    if (!this.updateDto.productStatusId) errors.push("You're missing the Product Status.");
    if (!this.updateDto.countryId) errors.push("You're missing the Country of Origin.");
    if (!this.updateDto.weightId) errors.push("You're missing the Weight definition.");

    return errors;
  }

  async save(): Promise<void> {
    this.validationErrors = this.validateProduct();
    if (this.validationErrors.length > 0) {
      this.toastr.error('Please fix the errors below.');
      return;
    }

    try {
      this.isSaving = true;
      const userId = await this.requireCurrentUserId();

      let imageUrl = this.updateDto.imageUrl;
      if (this.imageFile) {
        const uploadedFile = await firstValueFrom(
          this.fileService.uploadFile(this.imageFile, 'ProductImage', userId)
        );
        imageUrl = this.fileService.constructFileUrl(uploadedFile.filePath);
      }

      const payload: UpdateProductDto = {
        ...this.updateDto,
        customId: this.updateDto.customId.trim(),
        name: this.updateDto.name.trim(),
        description: this.updateDto.description?.trim() || '',
        note: this.updateDto.note?.trim() || '',
        imageUrl,
        updatedById: userId
      };

      await firstValueFrom(this.productsService.updateProduct(this.productId, payload));
      this.productsService.invalidateCache();
      this.toastr.success('Product updated.');
      void this.router.navigate(['/products/view', this.productId]);
    } catch {
      this.toastr.error('Failed to update product.');
    } finally {
      this.isSaving = false;
    }
  }

  private mapToUpdateDto(product: GetProductDto): UpdateProductDto {
    return {
      createdById: product.createdById,
      createdDate: product.createdDate,
      updatedById: this.currentUserId ?? '',
      customId: product.customId,
      name: product.name,
      description: product.description || '',
      note: product.note || '',
      countryId: product.countryId,
      categoryId: product.categoryId,
      productStatusId: product.productStatusId,
      weightId: product.weightId,
      catchWeightType: product.catchWeightType || '',
      isOrganicCertified: product.isOrganicCertified,
      organicCertificationVerified: product.organicCertificationVerified,
      conventional: product.conventional,
      imageUrl: product.imageUrl || '',
      productDetailIds: product.productDetailIds ?? []
    };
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
