import { TestBed } from '@angular/core/testing';

import { LtlShipmentServiceWrapperService } from './ltl-shipment-service-wrapper.service';

describe('LtlShipmentServiceWrapperService', () => {
  let service: LtlShipmentServiceWrapperService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LtlShipmentServiceWrapperService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
