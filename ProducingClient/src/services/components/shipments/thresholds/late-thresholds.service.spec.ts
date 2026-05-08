import { TestBed } from '@angular/core/testing';

import { LateThresholdsService } from './late-thresholds.service';

describe('LateThresholdsService', () => {
  let service: LateThresholdsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LateThresholdsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
