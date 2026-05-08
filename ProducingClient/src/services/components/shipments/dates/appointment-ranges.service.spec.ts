import { TestBed } from '@angular/core/testing';

import { AppointmentRangesService } from './appointment-ranges.service';

describe('AppointmentRangesService', () => {
  let service: AppointmentRangesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(AppointmentRangesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
