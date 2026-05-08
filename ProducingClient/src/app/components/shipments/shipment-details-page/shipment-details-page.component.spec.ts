import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentDetailsPageComponent } from './shipment-details-page.component';

describe('ShipmentDetailsPageComponent', () => {
  let component: ShipmentDetailsPageComponent;
  let fixture: ComponentFixture<ShipmentDetailsPageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentDetailsPageComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentDetailsPageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
