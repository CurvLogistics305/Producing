import { TestBed } from '@angular/core/testing';

import { ReportVersionService } from './report-version.service';

describe('ReportVersionService', () => {
  let service: ReportVersionService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ReportVersionService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
