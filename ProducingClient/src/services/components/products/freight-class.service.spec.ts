import { TestBed } from '@angular/core/testing';

import { FreightClassService } from './freight-class.service';

describe('FreightClassService', () => {
  let service: FreightClassService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FreightClassService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
