import { TestBed } from '@angular/core/testing';

import { ShipmentEndDateService } from './shipment-end-date.service';

describe('ShipmentEndDateService', () => {
  let service: ShipmentEndDateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ShipmentEndDateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
