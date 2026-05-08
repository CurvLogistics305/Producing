import { TestBed } from '@angular/core/testing';

import { ModeInfoService } from './mode-info.service';

describe('ModeInfoService', () => {
  let service: ModeInfoService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ModeInfoService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
