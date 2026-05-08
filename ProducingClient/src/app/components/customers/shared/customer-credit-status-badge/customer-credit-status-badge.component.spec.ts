import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomerCreditStatusBadgeComponent } from './customer-credit-status-badge.component';

describe('CustomerCreditStatusBadgeComponent', () => {
  let component: CustomerCreditStatusBadgeComponent;
  let fixture: ComponentFixture<CustomerCreditStatusBadgeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerCreditStatusBadgeComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomerCreditStatusBadgeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
