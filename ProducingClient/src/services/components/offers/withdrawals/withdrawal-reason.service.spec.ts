import { TestBed } from '@angular/core/testing';

import { WithdrawalReasonService } from './withdrawal-reason.service';

describe('WithdrawalReasonService', () => {
  let service: WithdrawalReasonService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(WithdrawalReasonService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
