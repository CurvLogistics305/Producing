import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomerCreditApplicationsComponent } from './customer-credit-applications.component';

describe('CustomerCreditApplicationsComponent', () => {
  let component: CustomerCreditApplicationsComponent;
  let fixture: ComponentFixture<CustomerCreditApplicationsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerCreditApplicationsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomerCreditApplicationsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
