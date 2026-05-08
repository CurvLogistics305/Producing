import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input } from '@angular/core';
import { FormsModule, NG_VALUE_ACCESSOR, ControlValueAccessor } from '@angular/forms';
import { CountryDropdownComponent } from 'src/app/components/shared/country-dropdown/country-dropdown.component';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';

@Component({
  selector: 'app-create-contact-address-form',
  standalone: true,
  imports: [CommonModule, FormsModule, CountryDropdownComponent],
  templateUrl: './create-contact-address-form.component.html',
  styleUrl: './create-contact-address-form.component.css',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CreateContactAddressFormComponent),
      multi: true,
    },
  ]
})
export class CreateContactAddressFormComponent implements ControlValueAccessor {
  addresses: GetAddressDto[] = [];

  @Input() ownerType: 'contact' | 'customer' | 'carrier' = 'contact';
  @Input() ownerId: number | null = null;

  touched: { [key: number]: boolean } = {};

  markTouched(i: number) {
    this.touched[i] = true;
  }

  writeValue(value: GetAddressDto[]): void {
    this.addresses = value || [];
  }

  propagateChange: any = () => { };
  registerOnChange(fn: any): void {
    this.propagateChange = fn;
  }
  registerOnTouched(): void { }

  markPrimary(index: number): void {
    this.addresses.forEach((a, i) => (a.isPrimary = i === index));
    this.propagateChange(this.addresses);
  }

  isFieldInvalid(value: any): boolean {
    return value === null || value === undefined || value === '';
  }

  // Returns true only if every address is valid
  isValid(): boolean {
    return this.addresses.every(a =>
      a.city?.trim() &&
      a.state?.trim() &&
      a.zip?.trim() &&
      a.countryId !== null &&
      a.countryId !== undefined &&
      a.countryId > 0
    );
  }

  // Expose validity to parent forms
  validateBeforeSubmit(): boolean {
    const valid = this.isValid();
    this.propagateChange(this.addresses);
    return valid;
  }

  addAddress(): void {
    this.addresses.push({
      addressId: 0,
      line1: '',
      line2: '',
      city: '',
      state: '',
      zip: '',
      lon: 0,
      lat: 0,
      type: 'Work',
      isPrimary: this.addresses.length === 0,
      deleted: false,
      countryId: null,

      contactInfoId: this.ownerType === 'contact' ? this.ownerId ?? 0 : null,
      customerId: this.ownerType === 'customer' ? this.ownerId ?? 0 : null,
      carrierId: this.ownerType === 'carrier' ? this.ownerId ?? 0 : null,

      createdDate: undefined,
      billingIds: []
    });
    this.propagateChange(this.addresses);
  }

  removeAddress(index: number): void {
    this.addresses.splice(index, 1);
    this.propagateChange(this.addresses);
  }
}
