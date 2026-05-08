import { TestBed } from '@angular/core/testing';

import { LastFreeDayService } from './last-free-day.service';

describe('LastFreeDayService', () => {
  let service: LastFreeDayService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LastFreeDayService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
