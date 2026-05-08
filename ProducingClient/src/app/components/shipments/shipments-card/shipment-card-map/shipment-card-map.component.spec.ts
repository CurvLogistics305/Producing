import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentCardMapComponent } from './shipment-card-map.component';

describe('ShipmentCardMapComponent', () => {
  let component: ShipmentCardMapComponent;
  let fixture: ComponentFixture<ShipmentCardMapComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentCardMapComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentCardMapComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
