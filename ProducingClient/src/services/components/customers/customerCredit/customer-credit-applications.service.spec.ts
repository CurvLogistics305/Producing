import { TestBed } from '@angular/core/testing';

import { CustomerCreditApplicationsService } from './customer-credit-applications.service';

describe('CustomerCreditApplicationsService', () => {
  let service: CustomerCreditApplicationsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerCreditApplicationsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
