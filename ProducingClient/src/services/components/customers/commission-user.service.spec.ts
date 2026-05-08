import { TestBed } from '@angular/core/testing';

import { CommissionUserService } from './commission-user.service';

describe('CommissionUserService', () => {
  let service: CommissionUserService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CommissionUserService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
