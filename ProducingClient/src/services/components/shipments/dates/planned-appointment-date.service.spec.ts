import { TestBed } from '@angular/core/testing';

import { PlannedAppointmentDateService } from './planned-appointment-date.service';

describe('PlannedAppointmentDateService', () => {
  let service: PlannedAppointmentDateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PlannedAppointmentDateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
