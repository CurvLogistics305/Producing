import { TestBed } from '@angular/core/testing';

import { OrderSharesService } from './order-shares.service';

describe('OrderSharesService', () => {
  let service: OrderSharesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OrderSharesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
