import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomerCreditApplicationDetailsComponent } from './customer-credit-application-details.component';

describe('CustomerCreditApplicationDetailsComponent', () => {
  let component: CustomerCreditApplicationDetailsComponent;
  let fixture: ComponentFixture<CustomerCreditApplicationDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerCreditApplicationDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomerCreditApplicationDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
