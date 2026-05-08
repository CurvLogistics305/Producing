import { TestBed } from '@angular/core/testing';

import { OrdersSharedStoreService } from './orders-shared-store.service';

describe('OrdersSharedStoreService', () => {
  let service: OrdersSharedStoreService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OrdersSharedStoreService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
