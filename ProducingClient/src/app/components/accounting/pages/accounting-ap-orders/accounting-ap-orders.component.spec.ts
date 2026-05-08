import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountingApOrdersComponent } from './accounting-ap-orders.component';

describe('AccountingApOrdersComponent', () => {
  let component: AccountingApOrdersComponent;
  let fixture: ComponentFixture<AccountingApOrdersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountingApOrdersComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AccountingApOrdersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
