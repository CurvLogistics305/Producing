import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-overlay-loader',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './overlay-loader.component.html',
  styleUrl: './overlay-loader.component.css'
})
export class OverlayLoaderComponent {
  @Input() message = 'Generating document...';
  @Input() visible = false;
}
