import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderStatusSelectorComponent } from './order-status-selector.component';

describe('OrderStatusSelectorComponent', () => {
  let component: OrderStatusSelectorComponent;
  let fixture: ComponentFixture<OrderStatusSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderStatusSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OrderStatusSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
