import { TestBed } from '@angular/core/testing';

import { LocationInfosService } from './location-infos.service';

describe('LocationInfosService', () => {
  let service: LocationInfosService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LocationInfosService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
