import { TestBed } from '@angular/core/testing';

import { QtyUnitService } from './qty-unit.service';

describe('QtyUnitService', () => {
  let service: QtyUnitService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(QtyUnitService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
