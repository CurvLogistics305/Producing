import { TestBed } from '@angular/core/testing';

import { ShipmentDateService } from './shipment-start-date.service';

describe('ShipmentDateService', () => {
  let service: ShipmentDateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ShipmentDateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
