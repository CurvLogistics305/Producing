import { TestBed } from '@angular/core/testing';

import { DeliveryDatesService } from './delivery-dates.service';

describe('DeliveryDatesService', () => {
  let service: DeliveryDatesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DeliveryDatesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
