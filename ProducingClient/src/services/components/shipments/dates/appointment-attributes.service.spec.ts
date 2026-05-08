import { TestBed } from '@angular/core/testing';

import { AppointmentAttributesService } from './appointment-attributes.service';

describe('AppointmentAttributesService', () => {
  let service: AppointmentAttributesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(AppointmentAttributesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
