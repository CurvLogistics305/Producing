import { TestBed } from '@angular/core/testing';

import { LayoverTimesService } from './layover-times.service';

describe('LayoverTimesService', () => {
  let service: LayoverTimesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LayoverTimesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
