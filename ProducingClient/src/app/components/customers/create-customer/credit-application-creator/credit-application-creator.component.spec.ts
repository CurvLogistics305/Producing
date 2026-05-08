import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreditApplicationCreatorComponent } from './credit-application-creator.component';

describe('CreditApplicationCreatorComponent', () => {
  let component: CreditApplicationCreatorComponent;
  let fixture: ComponentFixture<CreditApplicationCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreditApplicationCreatorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreditApplicationCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
