import { TestBed } from '@angular/core/testing';

import { CostLineItemsService } from './cost-line-items.service';

describe('CostLineItemsService', () => {
  let service: CostLineItemsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CostLineItemsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
