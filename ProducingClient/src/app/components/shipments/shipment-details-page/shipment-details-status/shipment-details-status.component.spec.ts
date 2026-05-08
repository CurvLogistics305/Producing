import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentDetailsStatusComponent } from './shipment-details-status.component';

describe('ShipmentDetailsStatusComponent', () => {
  let component: ShipmentDetailsStatusComponent;
  let fixture: ComponentFixture<ShipmentDetailsStatusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentDetailsStatusComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentDetailsStatusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
