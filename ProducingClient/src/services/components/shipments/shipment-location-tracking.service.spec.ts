import { TestBed } from '@angular/core/testing';

import { ShipmentLocationTrackingService } from './shipment-location-tracking.service';

describe('ShipmentLocationTrackingService', () => {
  let service: ShipmentLocationTrackingService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ShipmentLocationTrackingService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
