import { TestBed } from '@angular/core/testing';

import { RunningLateService } from './running-late.service';

describe('RunningLateService', () => {
  let service: RunningLateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RunningLateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
