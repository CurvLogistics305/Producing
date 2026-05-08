import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentDateCreatorComponent } from './shipment-start-date-creator.component';

describe('ShipmentDateCreatorComponent', () => {
  let component: ShipmentDateCreatorComponent;
  let fixture: ComponentFixture<ShipmentDateCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentDateCreatorComponent]
    })
      .compileComponents();

    fixture = TestBed.createComponent(ShipmentDateCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
