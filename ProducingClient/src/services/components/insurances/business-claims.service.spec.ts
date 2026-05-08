import { TestBed } from '@angular/core/testing';

import { BusinessClaimsService } from './business-claims.service';

describe('BusinessClaimsService', () => {
  let service: BusinessClaimsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(BusinessClaimsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
