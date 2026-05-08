import { NgIf, NgFor } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateFreightClassDto } from 'src/DTOs/products/freightClass/createFreightClassDto';
import { GetFreightClassDto } from 'src/DTOs/products/freightClass/getFreightClassDto';
import { FreightClassService } from 'src/services/components/products/freight-class.service';

@Component({
  selector: 'app-freight-class-handler',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './freight-class-handler.component.html',
  styleUrl: './freight-class-handler.component.css'
})
export class FreightClassHandlerComponent implements OnInit {
  freightClasses: GetFreightClassDto[] = [];
  selectedFreightClassId: number | null = null;

  addingNewFreightClass = false;
  newFreightClass: CreateFreightClassDto = { key: "", value: 0 };

  @Output() freightClassSelected = new EventEmitter<number>();

  constructor(
    private freightClassService: FreightClassService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.loadFreightClasses();
  }

  loadFreightClasses() {
    this.freightClassService.getAllFreightClasses().subscribe({
      next: (data) => (this.freightClasses = data),
      error: () => this.toastr.error("Failed to load freight classes.")
    });
  }

  onFreightClassSelected() {
    this.freightClassSelected.emit(this.selectedFreightClassId ?? undefined);
  }

  toggleNewFreightClass() {
    this.addingNewFreightClass = !this.addingNewFreightClass;
  }

  createFreightClass() {
    if (!this.newFreightClass.key || this.newFreightClass.value <= 0) {
      this.toastr.error("Key and Value are required.");
      return;
    }

    this.freightClassService.createFreightClass(this.newFreightClass).subscribe({
      next: (createdFreightClass) => {
        this.toastr.success("Freight class created successfully!");
        this.newFreightClass = { key: "", value: 0 };
        this.addingNewFreightClass = false;
        this.loadFreightClasses();
        this.selectedFreightClassId = createdFreightClass.freightClassId;
        this.onFreightClassSelected();
      },
      error: () => this.toastr.error("Failed to create freight class.")
    });
  }
}