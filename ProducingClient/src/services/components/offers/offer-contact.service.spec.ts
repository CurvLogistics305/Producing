import { TestBed } from '@angular/core/testing';

import { OfferContactService } from './offer-contact.service';

describe('OfferContactService', () => {
  let service: OfferContactService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OfferContactService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
