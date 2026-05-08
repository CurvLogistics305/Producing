import { TestBed } from '@angular/core/testing';

import { FragmentDistanceService } from './fragment-distance.service';

describe('FragmentDistanceService', () => {
  let service: FragmentDistanceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FragmentDistanceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
