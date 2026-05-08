import { TestBed } from '@angular/core/testing';

import { HoldCodeService } from './hold-code.service';

describe('HoldCodeService', () => {
  let service: HoldCodeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(HoldCodeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
