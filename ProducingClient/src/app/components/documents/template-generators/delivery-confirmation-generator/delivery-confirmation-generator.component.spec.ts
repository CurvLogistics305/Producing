import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DeliveryConfirmationGeneratorComponent } from './delivery-confirmation-generator.component';

describe('DeliveryConfirmationGeneratorComponent', () => {
  let component: DeliveryConfirmationGeneratorComponent;
  let fixture: ComponentFixture<DeliveryConfirmationGeneratorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DeliveryConfirmationGeneratorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DeliveryConfirmationGeneratorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
