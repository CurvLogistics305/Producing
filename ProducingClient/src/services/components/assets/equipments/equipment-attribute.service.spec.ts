import { TestBed } from '@angular/core/testing';

import { EquipmentAttributeService } from './equipment-attribute.service';

describe('EquipmentAttributeService', () => {
  let service: EquipmentAttributeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(EquipmentAttributeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
