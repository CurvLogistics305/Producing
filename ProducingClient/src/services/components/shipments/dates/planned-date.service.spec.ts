import { TestBed } from '@angular/core/testing';

import { PlannedDateService } from './planned-date.service';

describe('PlannedDateService', () => {
  let service: PlannedDateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PlannedDateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
