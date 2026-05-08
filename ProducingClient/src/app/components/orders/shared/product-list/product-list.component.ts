import { NgFor } from '@angular/common';
import { Component, input, Input, OnInit } from '@angular/core';
import {
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
} from '@angular/forms';
@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [ReactiveFormsModule, NgFor],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.css',
})
export class ProductListComponent implements OnInit {
  @Input() formArray!: FormArray; // Input for FormArray

  constructor(private fb: FormBuilder) {}

  ngOnInit(): void {
    if (!this.formArray) {
      console.error('FormArray is undefined or null');
    }
  }
  // Add a product to the FormArray
  addProduct() {
    const productGroup = this.fb.group({
      name: [''],
      quantity: [1],
      price: [0],
    });
    this.formArray.push(productGroup);
  }

  // Remove a product from the FormArray
  removeProduct(index: number) {
    this.formArray.removeAt(index);
  }
}
