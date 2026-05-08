import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateContactAddressFormComponent } from './create-contact-address-form.component';

describe('CreateContactAddressFormComponent', () => {
  let component: CreateContactAddressFormComponent;
  let fixture: ComponentFixture<CreateContactAddressFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateContactAddressFormComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CreateContactAddressFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
