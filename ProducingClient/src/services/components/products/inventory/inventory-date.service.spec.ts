import { TestBed } from '@angular/core/testing';

import { InventoryDateService } from './inventory-date.service';

describe('InventoryDateService', () => {
  let service: InventoryDateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(InventoryDateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
