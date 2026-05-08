import { TestBed } from '@angular/core/testing';

import { FlexAttributeService } from './flex-attribute.service';

describe('FlexAttributeService', () => {
  let service: FlexAttributeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FlexAttributeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
