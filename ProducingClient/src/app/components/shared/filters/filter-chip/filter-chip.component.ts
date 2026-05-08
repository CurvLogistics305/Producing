import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-filter-chip',
  standalone: true,
  templateUrl: './filter-chip.component.html',
  styleUrls: ['./filter-chip.component.css'],
})
export class FilterChipComponent {
  @Input() key: string = '';
  @Input() label: string = '';
  @Input() value: any;

  @Output() removed = new EventEmitter<string>();

  remove(): void {
    this.removed.emit(this.key);
  }
}