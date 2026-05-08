import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { ContactInfoDropdownComponent } from 'src/app/components/shared/contact-info-dropdown/contact-info-dropdown.component';
import { CreateVendorDto } from 'src/DTOs/vendor/createVendorDto';
import { GetVendorDto } from 'src/DTOs/vendor/getVendorDto';
import { VendorService } from 'src/services/components/vendors/vendors.service';

@Component({
  selector: 'app-vendor-creator',
  standalone: true,
  imports: [
    FormsModule,
    ContactInfoDropdownComponent
  ],
  templateUrl: './vendor-creator.component.html',
  styleUrl: './vendor-creator.component.css'
})
export class VendorCreatorComponent {
  vendorName: string = '';
  contactInfoId: number | null = null;

  @Output() vendorCreated = new EventEmitter<GetVendorDto>();

  constructor(
    private vendorService: VendorService,
    private toastr: ToastrService
  ) { }
  
  createVendor(): void {
    if (!this.vendorName.trim() || !this.contactInfoId) {
      this.toastr.error('Vendor name and contact information are required.');
      return;
    }

    const newVendor: CreateVendorDto = {
      name: this.vendorName,
      contactInfoId: this.contactInfoId
    };

    this.vendorService.createVendor(newVendor).subscribe({
      next: (createdVendor) => {
        this.toastr.success('Vendor created successfully!');
        this.vendorCreated.emit(createdVendor);
        this.resetForm();
      },
      error: () => this.toastr.error('Failed to create vendor.')
    });
  }

  resetForm(): void {
    this.vendorName = '';
    this.contactInfoId = null;
  }
}