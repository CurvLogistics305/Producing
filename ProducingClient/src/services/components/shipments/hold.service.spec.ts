import { TestBed } from '@angular/core/testing';

import { HoldService } from './hold.service';

describe('HoldService', () => {
  let service: HoldService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(HoldService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
