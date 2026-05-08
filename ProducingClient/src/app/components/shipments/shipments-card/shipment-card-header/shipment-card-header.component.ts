import { Component, Input } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';

@Component({
  selector: 'app-shipment-card-header',
  standalone: true,
  imports: [MatButtonModule, MatTooltipModule],
  templateUrl: './shipment-card-header.component.html',
  styleUrl: './shipment-card-header.component.css',
})
export class ShipmentCardHeaderComponent {
  @Input() shipmentId: number = 5001;

  constructor(public router: Router) {}

  navigateToDetails(event: Event): void {
    event.preventDefault(); // Add this to prevent default behavior
    event.stopPropagation(); // Add this to stop event bubbling

    console.log('Navigating to shipment:', this.shipmentId);
    this.router.navigate(['shipment', this.shipmentId]);
  }
}
