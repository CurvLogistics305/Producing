import { TestBed } from '@angular/core/testing';

import { LastEtaDetailService } from './last-eta-detail.service';

describe('LastEtaDetailService', () => {
  let service: LastEtaDetailService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LastEtaDetailService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
