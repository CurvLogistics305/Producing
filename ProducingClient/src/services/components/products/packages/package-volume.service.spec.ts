import { TestBed } from '@angular/core/testing';

import { PackageVolumeService } from './package-volume.service';

describe('PackageVolumeService', () => {
  let service: PackageVolumeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PackageVolumeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
