import { TestBed } from '@angular/core/testing';

import { RoutingSequenceService } from './routing-sequence.service';

describe('RoutingSequenceService', () => {
  let service: RoutingSequenceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RoutingSequenceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
