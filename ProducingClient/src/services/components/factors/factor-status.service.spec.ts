import { TestBed } from '@angular/core/testing';

import { FactorStatusService } from './factor-status.service';

describe('FactorStatusService', () => {
  let service: FactorStatusService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FactorStatusService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
