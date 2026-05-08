import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BuyerBalanceSummaryComponent } from './buyer-balance-summary.component';

describe('BuyerBalanceSummaryComponent', () => {
  let component: BuyerBalanceSummaryComponent;
  let fixture: ComponentFixture<BuyerBalanceSummaryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BuyerBalanceSummaryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BuyerBalanceSummaryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
