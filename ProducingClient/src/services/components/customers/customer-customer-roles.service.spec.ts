import { TestBed } from '@angular/core/testing';

import { CustomerCustomerRolesService } from './customer-customer-roles.service';

describe('CustomerCustomerRolesService', () => {
  let service: CustomerCustomerRolesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerCustomerRolesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
