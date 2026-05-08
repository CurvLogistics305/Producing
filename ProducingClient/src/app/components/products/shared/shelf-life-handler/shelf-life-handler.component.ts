import { NgIf, NgFor } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateShelfLifeDto } from 'src/DTOs/products/shelfLife/createShelfLifeDto';
import { GetShelfLifeDto } from 'src/DTOs/products/shelfLife/getShelfLifeDto';
import { ShelfLifeService } from 'src/services/components/products/shelf-life.service';

@Component({
  selector: 'app-shelf-life-handler',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './shelf-life-handler.component.html',
  styleUrl: './shelf-life-handler.component.css'
})
export class ShelfLifeHandlerComponent implements OnInit {
  shelfLives: GetShelfLifeDto[] = [];
  selectedShelfLifeId: number | null = null;

  creatingNewShelfLife = false;
  newShelfLife: CreateShelfLifeDto = { value: 0, shelfLifeType: '' };

  @Output() shelfLifeSelected = new EventEmitter<number>();

  constructor(
    private shelfLifeService: ShelfLifeService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadShelfLives();
  }

  loadShelfLives(): void {
    this.shelfLifeService.getAllShelfLives().subscribe({
      next: (data) => (this.shelfLives = data),
      error: () => this.toastr.error('Failed to load shelf life options')
    });
  }

  onShelfLifeSelected(): void {
    this.shelfLifeSelected.emit(this.selectedShelfLifeId ?? undefined);
  }

  toggleCreateNew(): void {
    this.creatingNewShelfLife = !this.creatingNewShelfLife;
  }

  createShelfLife(): void {
    if (!this.newShelfLife.value || !this.newShelfLife.shelfLifeType) {
      this.toastr.warning('Value and Type are required');
      return;
    }

    this.shelfLifeService.createShelfLife(this.newShelfLife).subscribe({
      next: (createdShelfLife) => {
        this.toastr.success('Shelf Life created successfully!');
        this.creatingNewShelfLife = false;
        this.newShelfLife = { value: 0, shelfLifeType: '' };
        this.loadShelfLives();
        this.selectedShelfLifeId = createdShelfLife.shelfLifeId;
        this.onShelfLifeSelected();
      },
      error: () => this.toastr.error('Failed to create shelf life')
    });
  }
}
