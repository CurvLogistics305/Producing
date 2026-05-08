import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-product-identification',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './product-identification.component.html',
  styleUrl: './product-identification.component.css'
})
export class ProductIdentificationComponent {
  customId: string = '';
  name: string = '';
  @Output() identificationUpdate = new EventEmitter<{
    customId: string;
    name: string;
  }>();
  onInputChange() {
    this.identificationUpdate.emit({
      customId: this.customId,
      name: this.name,
    });
  }
}
