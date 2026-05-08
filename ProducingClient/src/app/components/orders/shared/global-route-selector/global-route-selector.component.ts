import { NgFor } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GetGlobalRouteDto } from 'src/DTOs/shipments/routes/globalRoute/getGlobalRouteDto';
import { GlobalRouteService } from 'src/services/components/shipments/routes/global-route.service';

@Component({
  selector: 'app-global-route-selector',
  standalone: true,
  imports: [FormsModule, NgFor],
  templateUrl: './global-route-selector.component.html',
  styleUrl: './global-route-selector.component.css'
})
export class GlobalRouteSelectorComponent implements OnInit {
  routes: GetGlobalRouteDto[] = [];
  selectedRouteId: number | null = null;

  @Output() routeSelected = new EventEmitter<number>();

  constructor(private globalRouteService: GlobalRouteService) { }

  ngOnInit(): void {
    this.loadRoutes();
  }

  loadRoutes() {
    this.globalRouteService.getAllGlobalRoutes().subscribe((routes) => {
      this.routes = routes;
    });
  }

  selectRoute(routeId: number) {
    this.selectedRouteId = routeId;
    this.routeSelected.emit(routeId);
  }
}