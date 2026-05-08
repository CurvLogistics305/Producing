import { TestBed } from '@angular/core/testing';

import { CarrierStatusService } from './carrier-status.service';

describe('CarrierStatusService', () => {
  let service: CarrierStatusService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CarrierStatusService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
