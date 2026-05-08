import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BuyerConfirmationGeneratorComponent } from './buyer-confirmation-generator.component';

describe('BuyerConfirmationGeneratorComponent', () => {
  let component: BuyerConfirmationGeneratorComponent;
  let fixture: ComponentFixture<BuyerConfirmationGeneratorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BuyerConfirmationGeneratorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BuyerConfirmationGeneratorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
