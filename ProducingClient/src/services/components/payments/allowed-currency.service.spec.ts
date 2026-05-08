import { TestBed } from '@angular/core/testing';

import { AllowedCurrencyService } from './allowed-currency.service';

describe('AllowedCurrencyService', () => {
  let service: AllowedCurrencyService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(AllowedCurrencyService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
