import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentDetailsMapComponent } from './shipment-details-map.component';

describe('ShipmentDetailsMapComponent', () => {
  let component: ShipmentDetailsMapComponent;
  let fixture: ComponentFixture<ShipmentDetailsMapComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentDetailsMapComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentDetailsMapComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
