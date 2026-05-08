import { TestBed } from '@angular/core/testing';

import { CustomerCreditStatusesService } from './customer-credit-statuses.service';

describe('CustomerCreditStatusesService', () => {
  let service: CustomerCreditStatusesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerCreditStatusesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
