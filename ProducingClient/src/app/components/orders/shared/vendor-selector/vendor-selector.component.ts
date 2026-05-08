import { NgFor } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GetVendorDto } from 'src/DTOs/vendor/getVendorDto';
import { VendorService } from 'src/services/components/vendors/vendors.service';

@Component({
  selector: 'app-vendor-selector',
  standalone: true,
  imports: [
    FormsModule,
    NgFor
  ],
  templateUrl: './vendor-selector.component.html',
  styleUrl: './vendor-selector.component.css'
})
export class VendorSelectorComponent implements OnInit {
  vendors: GetVendorDto[] = [];
  selectedVendorId: number | null = null;

  @Input() selectedId: number | null = null;

  @Output() vendorSelected = new EventEmitter<number>();

  constructor(
    private vendorService: VendorService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadVendors();
  }

  loadVendors(): void {
    this.vendorService.getAllVendors().subscribe({
      next: (vendors) => (this.vendors = vendors),
      error: () => this.toastr.error('Failed to load vendors.')
    });
  }

  selectVendor(): void {
    if (this.selectedVendorId) {
      this.vendorSelected.emit(this.selectedVendorId);
    }
  }

  addVendorToList(newVendor: GetVendorDto): void {
    this.vendors.push(newVendor);
    this.selectedVendorId = newVendor.vendorId;
    this.vendorSelected.emit(this.selectedVendorId);
  }
}