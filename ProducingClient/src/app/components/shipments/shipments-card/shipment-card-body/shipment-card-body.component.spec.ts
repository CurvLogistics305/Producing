import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentCardBodyComponent } from './shipment-card-body.component';

describe('ShipmentCardBodyComponent', () => {
  let component: ShipmentCardBodyComponent;
  let fixture: ComponentFixture<ShipmentCardBodyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentCardBodyComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentCardBodyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
