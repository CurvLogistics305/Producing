import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentTableHeaderComponent } from './shipment-table-header.component';

describe('ShipmentTableHeaderComponent', () => {
  let component: ShipmentTableHeaderComponent;
  let fixture: ComponentFixture<ShipmentTableHeaderComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentTableHeaderComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentTableHeaderComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
