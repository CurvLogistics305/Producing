import { TestBed } from '@angular/core/testing';

import { PickUpsService } from './pick-ups.service';

describe('PickUpsService', () => {
  let service: PickUpsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PickUpsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
