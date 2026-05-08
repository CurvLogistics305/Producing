import { TestBed } from '@angular/core/testing';

import { QuickbooksTokenService } from './quickbooks-token.service';

describe('QuickbooksTokenService', () => {
  let service: QuickbooksTokenService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(QuickbooksTokenService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
