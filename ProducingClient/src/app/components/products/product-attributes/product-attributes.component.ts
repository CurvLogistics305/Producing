import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateAttributeDto } from 'src/DTOs/products/attribute/createAttributeDto';

@Component({
  selector: 'app-product-attributes',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './product-attributes.component.html',
  styleUrl: './product-attributes.component.css'
})
export class ProductAttributesComponent {
  attributes: CreateAttributeDto[] = [];
  value: boolean = false;

  @Output() attributeUpdate = new EventEmitter<CreateAttributeDto[]>();
  isFragile: boolean = false;
  isPriority: boolean = false;
  isTemperatureControlled: boolean = false;
  requiresSignature: boolean = false;
  isExpress: boolean = false;
  hasSpecialHandling: boolean = false;
  isInsured: boolean = false;
  isInternational: boolean = false;

  onAttributeChange(name: string, value: boolean) {
    const newAttribute: CreateAttributeDto = {
      name: name,
      value: value,
    };

    const existingIndex = this.attributes.findIndex((a) => a.name === name);
    if (existingIndex >= 0) {
      this.attributes[existingIndex] = newAttribute;
    } else {
      this.attributes.push(newAttribute);
    }

    this.attributeUpdate.emit(this.attributes);
  }
}