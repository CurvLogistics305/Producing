import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomerMessengerComponent } from './customer-messenger.component';

describe('CustomerMessengerComponent', () => {
  let component: CustomerMessengerComponent;
  let fixture: ComponentFixture<CustomerMessengerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerMessengerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CustomerMessengerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
