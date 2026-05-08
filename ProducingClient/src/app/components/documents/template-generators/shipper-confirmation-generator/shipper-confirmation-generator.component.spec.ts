import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipperConfirmationGeneratorComponent } from './shipper-confirmation-generator.component';

describe('ShipperConfirmationGeneratorComponent', () => {
  let component: ShipperConfirmationGeneratorComponent;
  let fixture: ComponentFixture<ShipperConfirmationGeneratorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipperConfirmationGeneratorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ShipperConfirmationGeneratorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
