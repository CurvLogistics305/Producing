import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ToggleViewComponent } from 'src/app/components/shared/toggle-view/toggle-view.component';
import { FilterViewComponent } from './filter-view/filter-view.component';

@Component({
  standalone: true,
  imports: [CommonModule, ToggleViewComponent, FilterViewComponent],
  selector: 'app-shipment-table-header',
  templateUrl: './shipment-table-header.component.html',
  styleUrls: ['./shipment-table-header.component.css'],
})
export class ShipmentTableHeaderComponent {
  @Input() showTable: boolean = true; // Receive initial state from parent
  @Output() viewChanged = new EventEmitter<boolean>();

  onViewChanged(showTable: boolean): void {
    this.showTable = showTable;
    this.viewChanged.emit(this.showTable);
  }
}
