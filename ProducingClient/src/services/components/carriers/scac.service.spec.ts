import { TestBed } from '@angular/core/testing';

import { ScacService } from './scac.service';

describe('ScacService', () => {
  let service: ScacService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ScacService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
