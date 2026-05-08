import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input } from '@angular/core';
import { FormsModule, NG_VALUE_ACCESSOR, ControlValueAccessor } from '@angular/forms';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';

@Component({
  selector: 'app-create-contact-email-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './create-contact-email-form.component.html',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CreateContactEmailFormComponent),
      multi: true,
    },
  ]
})
export class CreateContactEmailFormComponent implements ControlValueAccessor {
  emails: GetEmailDto[] = [];

  @Input() ownerType: 'contact' | 'customer' | 'carrier' = 'contact';
  @Input() ownerId: number | null = null;

  writeValue(value: GetEmailDto[]): void {
    this.emails = value || [];
  }

  propagateChange: any = () => { };
  registerOnChange(fn: any): void {
    this.propagateChange = fn;
  }
  registerOnTouched(): void { }

  markPrimary(index: number): void {
    this.emails.forEach((e, i) => (e.isPrimary = i === index));
    this.propagateChange(this.emails);
  }

  addEmail(): void {
    this.emails.push({
      emailId: 0,
      emailAddress: '',
      type: 'Work',
      isPrimary: this.emails.length === 0,

      contactInfoId: this.ownerType === 'contact' ? this.ownerId ?? 0 : null,
      customerId: this.ownerType === 'customer' ? this.ownerId ?? 0 : null,
      carrierId: this.ownerType === 'carrier' ? this.ownerId ?? 0 : null,

      createdDate: undefined,
    });
    this.propagateChange(this.emails);
  }

  removeEmail(index: number): void {
    this.emails.splice(index, 1);
    this.propagateChange(this.emails);
  }
}