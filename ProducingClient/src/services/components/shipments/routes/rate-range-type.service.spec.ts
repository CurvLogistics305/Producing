import { TestBed } from '@angular/core/testing';

import { RateRangeTypeService } from './rate-range-type.service';

describe('RateRangeTypeService', () => {
  let service: RateRangeTypeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RateRangeTypeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
