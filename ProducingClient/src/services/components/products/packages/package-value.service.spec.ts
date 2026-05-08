import { TestBed } from '@angular/core/testing';

import { PackageValueService } from './package-value.service';

describe('PackageValueService', () => {
  let service: PackageValueService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PackageValueService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
