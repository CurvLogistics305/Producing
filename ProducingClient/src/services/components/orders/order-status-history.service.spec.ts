import { TestBed } from '@angular/core/testing';

import { OrderStatusHistoryService } from './order-status-history.service';

describe('OrderStatusHistoryService', () => {
  let service: OrderStatusHistoryService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OrderStatusHistoryService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
