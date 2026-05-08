import { TestBed } from '@angular/core/testing';

import { RouteStepService } from './route-step.service';

describe('RouteStepService', () => {
  let service: RouteStepService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RouteStepService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
