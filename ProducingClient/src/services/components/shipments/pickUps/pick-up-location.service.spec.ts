import { TestBed } from '@angular/core/testing';

import { PickUpLocationService } from './pick-up-location.service';

describe('PickUpLocationService', () => {
  let service: PickUpLocationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PickUpLocationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
