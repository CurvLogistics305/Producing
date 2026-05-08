import { TestBed } from '@angular/core/testing';

import { MonetaryValueService } from './monetary-value.service';

describe('MonetaryValueService', () => {
  let service: MonetaryValueService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MonetaryValueService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
