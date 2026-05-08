import { TestBed } from '@angular/core/testing';

import { ShelfLifeService } from './shelf-life.service';

describe('ShelfLifeService', () => {
  let service: ShelfLifeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ShelfLifeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
