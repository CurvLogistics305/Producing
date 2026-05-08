import { TestBed } from '@angular/core/testing';

import { OrderCostService } from './order-cost.service';

describe('OrderCostService', () => {
  let service: OrderCostService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OrderCostService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
