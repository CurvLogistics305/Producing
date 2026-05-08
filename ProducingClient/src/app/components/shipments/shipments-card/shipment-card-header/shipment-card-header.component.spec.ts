import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentCardHeaderComponent } from './shipment-card-header.component';

describe('ShipmentCardHeaderComponent', () => {
  let component: ShipmentCardHeaderComponent;
  let fixture: ComponentFixture<ShipmentCardHeaderComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentCardHeaderComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentCardHeaderComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
