import { TestBed } from '@angular/core/testing';

import { CarrierContactService } from './carrier-contact.service';

describe('CarrierContactService', () => {
  let service: CarrierContactService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CarrierContactService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
