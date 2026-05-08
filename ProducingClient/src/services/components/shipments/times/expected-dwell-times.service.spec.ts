import { TestBed } from '@angular/core/testing';

import { ExpectedDwellTimesService } from './expected-dwell-times.service';

describe('ExpectedDwellTimesService', () => {
  let service: ExpectedDwellTimesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ExpectedDwellTimesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
