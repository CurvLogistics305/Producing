import { TestBed } from '@angular/core/testing';

import { SteamShipLineService } from './steam-ship-line.service';

describe('SteamShipLineService', () => {
  let service: SteamShipLineService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SteamShipLineService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
