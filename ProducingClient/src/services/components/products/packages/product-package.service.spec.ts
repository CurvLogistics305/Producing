import { TestBed } from '@angular/core/testing';

import { ProductPackageService } from './product-package.service';

describe('ProductPackageService', () => {
  let service: ProductPackageService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ProductPackageService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
