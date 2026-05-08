import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentCardFooterComponent } from './shipment-card-footer.component';

describe('ShipmentCardFooterComponent', () => {
  let component: ShipmentCardFooterComponent;
  let fixture: ComponentFixture<ShipmentCardFooterComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentCardFooterComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentCardFooterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
