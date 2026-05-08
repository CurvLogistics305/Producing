import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RecentPostedOrdersComponent } from './recent-posted-orders.component';

describe('RecentPostedOrdersComponent', () => {
  let component: RecentPostedOrdersComponent;
  let fixture: ComponentFixture<RecentPostedOrdersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RecentPostedOrdersComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RecentPostedOrdersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
