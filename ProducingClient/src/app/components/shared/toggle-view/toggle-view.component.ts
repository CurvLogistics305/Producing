import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-toggle-view',
  standalone: true,
  imports: [],
  templateUrl: './toggle-view.component.html',
  styleUrl: './toggle-view.component.css',
})
export class ToggleViewComponent {
  @Input() showTable: boolean = true;
  @Output() toggleView = new EventEmitter<boolean>();

  onToggleView(showTable: boolean) {
    this.toggleView.emit(showTable);
  }
}
