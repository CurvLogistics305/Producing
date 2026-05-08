import { TestBed } from '@angular/core/testing';

import { CreditSupplierReferencesService } from './credit-supplier-references.service';

describe('CreditSupplierReferencesService', () => {
  let service: CreditSupplierReferencesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CreditSupplierReferencesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
