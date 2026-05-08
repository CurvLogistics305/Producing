import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderSharingComponent } from './order-sharing.component';

describe('OrderSharingComponent', () => {
  let component: OrderSharingComponent;
  let fixture: ComponentFixture<OrderSharingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderSharingComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OrderSharingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
