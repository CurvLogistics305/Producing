import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentsBillCardComponent } from './shipments-bill-card.component';

describe('ShipmentsBillCardComponent', () => {
  let component: ShipmentsBillCardComponent;
  let fixture: ComponentFixture<ShipmentsBillCardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentsBillCardComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentsBillCardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
