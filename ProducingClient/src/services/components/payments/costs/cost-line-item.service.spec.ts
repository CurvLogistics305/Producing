import { TestBed } from '@angular/core/testing';

import { CostLineItemService } from './cost-line-item.service';

describe('CostLineItemService', () => {
  let service: CostLineItemService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CostLineItemService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
