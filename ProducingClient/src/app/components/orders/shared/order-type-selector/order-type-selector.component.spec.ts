import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderTypeSelectorComponent } from './order-type-selector.component';

describe('OrderTypeSelectorComponent', () => {
  let component: OrderTypeSelectorComponent;
  let fixture: ComponentFixture<OrderTypeSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderTypeSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OrderTypeSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
