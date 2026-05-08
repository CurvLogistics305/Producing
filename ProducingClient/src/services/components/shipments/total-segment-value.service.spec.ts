import { TestBed } from '@angular/core/testing';

import { TotalSegmentValueService } from './total-segment-value.service';

describe('TotalSegmentValueService', () => {
  let service: TotalSegmentValueService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TotalSegmentValueService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
