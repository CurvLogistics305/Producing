import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderNavigatorLegacyComponent } from './order-navigator-legacy.component';

describe('OrderNavigatorLegacyComponent', () => {
  let component: OrderNavigatorLegacyComponent;
  let fixture: ComponentFixture<OrderNavigatorLegacyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderNavigatorLegacyComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OrderNavigatorLegacyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
