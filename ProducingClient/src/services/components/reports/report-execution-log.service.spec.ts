import { TestBed } from '@angular/core/testing';

import { ReportExecutionLogService } from './report-execution-log.service';

describe('ReportExecutionLogService', () => {
  let service: ReportExecutionLogService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ReportExecutionLogService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
