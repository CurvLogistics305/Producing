import { TestBed } from '@angular/core/testing';

import { OriginalAppointmentDateService } from './original-appointment-date.service';

describe('OriginalAppointmentDateService', () => {
  let service: OriginalAppointmentDateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OriginalAppointmentDateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
