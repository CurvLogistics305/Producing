import { TestBed } from '@angular/core/testing';

import { RoutingGuideService } from './routing-guide.service';

describe('RoutingGuideService', () => {
  let service: RoutingGuideService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RoutingGuideService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
