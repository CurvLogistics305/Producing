import { TestBed } from '@angular/core/testing';

import { TemperatureStatusService } from './temperature-status.service';

describe('TemperatureStatusService', () => {
  let service: TemperatureStatusService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TemperatureStatusService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
