import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input } from '@angular/core';
import { FormsModule, NG_VALUE_ACCESSOR, ControlValueAccessor } from '@angular/forms';
import { CountryDropdownComponent } from 'src/app/components/shared/country-dropdown/country-dropdown.component';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';

@Component({
  selector: 'app-create-contact-phone-form',
  standalone: true,
  imports: [CommonModule, FormsModule, CountryDropdownComponent],
  templateUrl: './create-contact-phone-form.component.html',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CreateContactPhoneFormComponent),
      multi: true,
    },
  ]
})
export class CreateContactPhoneFormComponent implements ControlValueAccessor {
  phones: GetPhoneDto[] = [];

  @Input() ownerType: 'contact' | 'customer' | 'carrier' = 'contact';
  @Input() ownerId: number | null = null;

  writeValue(value: GetPhoneDto[]): void {
    this.phones = value || [];
  }

  propagateChange: any = () => { };
  registerOnChange(fn: any): void {
    this.propagateChange = fn;
  }
  registerOnTouched(): void { }

  markPrimary(index: number): void {
    this.phones.forEach((p, i) => (p.isPrimary = i === index));
    this.propagateChange(this.phones);
  }

  addPhone(): void {
    this.phones.push({
      phoneId: 0,
      number: '',
      extension: '',
      type: 'Work',
      isPrimary: this.phones.length === 0,
      deleted: false,
      countryId: null,

      contactInfoId: this.ownerType === 'contact' ? this.ownerId ?? 0 : null,
      customerId: this.ownerType === 'customer' ? this.ownerId ?? 0 : null,
      carrierId: this.ownerType === 'carrier' ? this.ownerId ?? 0 : null,

      createdDate: undefined,
    });
    this.propagateChange(this.phones);
  }

  removePhone(index: number): void {
    this.phones.splice(index, 1);
    this.propagateChange(this.phones);
  }
}