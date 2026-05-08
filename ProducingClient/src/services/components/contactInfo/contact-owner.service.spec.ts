import { TestBed } from '@angular/core/testing';

import { ContactOwnerService } from './contact-owner.service';

describe('ContactOwnerService', () => {
  let service: ContactOwnerService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ContactOwnerService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
