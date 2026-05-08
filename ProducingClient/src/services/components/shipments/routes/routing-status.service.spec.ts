import { TestBed } from '@angular/core/testing';

import { RoutingStatusService } from './routing-status.service';

describe('RoutingStatusService', () => {
  let service: RoutingStatusService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RoutingStatusService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
