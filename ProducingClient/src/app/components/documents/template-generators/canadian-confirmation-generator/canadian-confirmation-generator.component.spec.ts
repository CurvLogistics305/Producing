import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CanadianConfirmationGeneratorComponent } from './canadian-confirmation-generator.component';

describe('CanadianConfirmationGeneratorComponent', () => {
  let component: CanadianConfirmationGeneratorComponent;
  let fixture: ComponentFixture<CanadianConfirmationGeneratorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CanadianConfirmationGeneratorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CanadianConfirmationGeneratorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
