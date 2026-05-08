import { TestBed } from '@angular/core/testing';

import { StopLevelFragmentDistanceService } from './stop-level-fragment-distance.service';

describe('StopLevelFragmentDistanceService', () => {
  let service: StopLevelFragmentDistanceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StopLevelFragmentDistanceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
