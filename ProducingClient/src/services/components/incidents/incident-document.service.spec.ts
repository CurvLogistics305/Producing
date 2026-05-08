import { TestBed } from '@angular/core/testing';

import { IncidentDocumentService } from './incident-document.service';

describe('IncidentDocumentService', () => {
  let service: IncidentDocumentService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(IncidentDocumentService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
