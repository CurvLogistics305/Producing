import { TestBed } from '@angular/core/testing';

import { ProductPickUpLocationService } from './product-pick-up-location.service';

describe('ProductPickUpLocationService', () => {
  let service: ProductPickUpLocationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ProductPickUpLocationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
