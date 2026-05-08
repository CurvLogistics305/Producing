import { TestBed } from '@angular/core/testing';

import { ProductDeliveryLocationService } from './product-delivery-location.service';

describe('ProductDeliveryLocationService', () => {
  let service: ProductDeliveryLocationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ProductDeliveryLocationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
