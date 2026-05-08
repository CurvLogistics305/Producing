import { TestBed } from '@angular/core/testing';

import { ReportTemplateService } from './report-template.service';

describe('ReportTemplateService', () => {
  let service: ReportTemplateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ReportTemplateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
