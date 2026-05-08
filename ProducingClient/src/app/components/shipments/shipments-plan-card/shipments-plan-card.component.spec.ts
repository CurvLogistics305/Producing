import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentsPlanCardComponent } from './shipments-plan-card.component';

describe('ShipmentsPlanCardComponent', () => {
  let component: ShipmentsPlanCardComponent;
  let fixture: ComponentFixture<ShipmentsPlanCardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentsPlanCardComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentsPlanCardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
