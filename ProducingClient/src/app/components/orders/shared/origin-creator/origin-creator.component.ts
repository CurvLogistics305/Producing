import { NgFor } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateAddressDto } from 'src/DTOs/contacts/address/createAddressDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { CreateOriginDto } from 'src/DTOs/shipments/origin/createOriginDto';
import { GetOriginDto } from 'src/DTOs/shipments/origin/getOriginDto';
import { AddressService } from 'src/services/components/contactInfo/address.service';
import { OriginService } from 'src/services/components/shipments/origin.service';

@Component({
  selector: 'app-origin-creator',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './origin-creator.component.html',
  styleUrl: './origin-creator.component.css'
})
export class OriginCreatorComponent {
  @Output() originCreated = new EventEmitter<GetOriginDto>();

  newOrigin: CreateOriginDto = { name: '', timeZone: '', addressId: 0 };
  newAddress: CreateAddressDto = {
    line1: '',
    line2: '',
    city: '',
    state: '',
    zip: '',
    lon: 0,
    lat: 0,
    type: '',
    isPrimary: true,
    countryId: 0,
    contactInfoId: 0
  };

  constructor(
    private originService: OriginService,
    private addressService: AddressService,
    private toastr: ToastrService
  ) { }

  createOrigin(): void {
    if (!this.newOrigin.name || !this.newOrigin.timeZone || !this.newAddress.line1) {
      this.toastr.warning('All fields are required.');
      return;
    }

    // Create address first
    this.addressService.createAddress(this.newAddress).subscribe({
      next: (createdAddress: GetAddressDto) => {
        this.newOrigin.addressId = createdAddress.addressId; // Use the created address ID

        // Create origin with the new address ID
        this.originService.createOrigin(this.newOrigin).subscribe({
          next: (createdOriginId: number) => {
            this.toastr.success('Origin created successfully.');

            // Emit the actual created origin with proper IDs
            const createdOrigin: GetOriginDto = {
              originId: createdOriginId, // Use the correct origin ID from API
              name: this.newOrigin.name,
              timeZone: this.newOrigin.timeZone,
              addressId: createdAddress.addressId // Use the correct address ID
            };

            this.originCreated.emit(createdOrigin); // Emit the created origin object
            this.resetForm();
          },
          error: () => this.toastr.error('Failed to create origin.')
        });
      },
      error: () => this.toastr.error('Failed to create address.')
    });
  }

  resetForm(): void {
    this.newOrigin = { name: '', timeZone: '', addressId: 0 };
    this.newAddress = {
      line1: '',
      line2: '',
      city: '',
      state: '',
      zip: '',
      lon: 0,
      lat: 0,
      type: '',
      isPrimary: true,
      countryId: 0,
      contactInfoId: 0
    };
  }
}