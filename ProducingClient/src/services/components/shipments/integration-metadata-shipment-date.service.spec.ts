import { TestBed } from '@angular/core/testing';

import { IntegrationMetadataShipmentDateService } from './integration-metadata-shipment-date.service';

describe('IntegrationMetadataShipmentDateService', () => {
  let service: IntegrationMetadataShipmentDateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(IntegrationMetadataShipmentDateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
