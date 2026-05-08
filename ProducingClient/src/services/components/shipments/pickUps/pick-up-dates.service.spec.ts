import { TestBed } from '@angular/core/testing';

import { PickUpDatesService } from './pick-up-dates.service';

describe('PickUpDatesService', () => {
  let service: PickUpDatesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PickUpDatesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
