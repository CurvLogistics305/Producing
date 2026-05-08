import { TestBed } from '@angular/core/testing';

import { RateRangeService } from './rate-range.service';

describe('RateRangeService', () => {
  let service: RateRangeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RateRangeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
