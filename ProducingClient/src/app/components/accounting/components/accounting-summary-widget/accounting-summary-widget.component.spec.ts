import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountingSummaryWidgetComponent } from './accounting-summary-widget.component';

describe('AccountingSummaryWidgetComponent', () => {
  let component: AccountingSummaryWidgetComponent;
  let fixture: ComponentFixture<AccountingSummaryWidgetComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountingSummaryWidgetComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AccountingSummaryWidgetComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
