import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderListGridComponent } from './order-list-grid.component';

describe('OrderListGridComponent', () => {
  let component: OrderListGridComponent;
  let fixture: ComponentFixture<OrderListGridComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderListGridComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OrderListGridComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
