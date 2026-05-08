import { TestBed } from '@angular/core/testing';

import { ShipmentAttributeService } from './shipment-attribute.service';

describe('ShipmentAttributeService', () => {
  let service: ShipmentAttributeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ShipmentAttributeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
