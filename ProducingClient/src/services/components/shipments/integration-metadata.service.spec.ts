import { TestBed } from '@angular/core/testing';

import { IntegrationMetadataService } from './integration-metadata.service';

describe('IntegrationMetadataService', () => {
  let service: IntegrationMetadataService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(IntegrationMetadataService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
