import { TestBed } from '@angular/core/testing';

import { DocumentInstanceService } from './document-instance.service';

describe('DocumentInstanceService', () => {
  let service: DocumentInstanceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DocumentInstanceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
