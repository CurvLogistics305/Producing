import { CommonModule, NgFor } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GetDirectionDto } from 'src/DTOs/orders/directions/getDirectionDto';
import { DirectionService } from 'src/services/components/orders/direction.service';

@Component({
  selector: 'app-direction-dropdown',
  standalone: true,
  imports: [CommonModule, FormsModule, NgFor],
  templateUrl: './direction-dropdown.component.html',
  styleUrl: './direction-dropdown.component.css'
})
export class DirectionDropdownComponent implements OnInit {
  @Input() value: number | null = null;
  @Output() valueChange = new EventEmitter<number>();

  directions: GetDirectionDto[] = [];

  constructor(private directionService: DirectionService) { }

  ngOnInit(): void {
    this.directionService.getAllDirections().subscribe({
      next: (dirs) => this.directions = dirs
    });
  }
}