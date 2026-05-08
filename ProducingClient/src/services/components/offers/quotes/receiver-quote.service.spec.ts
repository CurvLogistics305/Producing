import { TestBed } from '@angular/core/testing';

import { ReceiverQuoteService } from './receiver-quote.service';

describe('ReceiverQuoteService', () => {
  let service: ReceiverQuoteService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ReceiverQuoteService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
