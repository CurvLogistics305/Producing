import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomerShipmentsCardComponent } from './customer-shipments-card.component';

describe('CustomerShipmentsCardComponent', () => {
  let component: CustomerShipmentsCardComponent;
  let fixture: ComponentFixture<CustomerShipmentsCardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerShipmentsCardComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CustomerShipmentsCardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
