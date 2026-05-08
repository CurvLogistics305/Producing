import { TestBed } from '@angular/core/testing';

import { CustomerRolesService } from './customer-roles.service';

describe('CustomerRolesService', () => {
  let service: CustomerRolesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerRolesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
