import { TestBed } from '@angular/core/testing';

import { SpecialConditionService } from './special-condition.service';

describe('SpecialConditionService', () => {
  let service: SpecialConditionService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SpecialConditionService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
