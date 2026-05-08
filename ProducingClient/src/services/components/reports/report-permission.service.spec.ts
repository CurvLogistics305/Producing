import { TestBed } from '@angular/core/testing';

import { ReportPermissionService } from './report-permission.service';

describe('ReportPermissionService', () => {
  let service: ReportPermissionService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ReportPermissionService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
