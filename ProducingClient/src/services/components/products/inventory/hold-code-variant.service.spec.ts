import { TestBed } from '@angular/core/testing';

import { HoldCodeVariantService } from './hold-code-variant.service';

describe('HoldCodeVariantService', () => {
  let service: HoldCodeVariantService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(HoldCodeVariantService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
