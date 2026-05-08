import { TestBed } from '@angular/core/testing';

import { DocumentsDialogService } from './documents-dialog.service';

describe('DocumentsDialogService', () => {
  let service: DocumentsDialogService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DocumentsDialogService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
