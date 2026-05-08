import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateContactPhoneFormComponent } from './create-contact-phone-form.component';

describe('CreateContactPhoneFormComponent', () => {
  let component: CreateContactPhoneFormComponent;
  let fixture: ComponentFixture<CreateContactPhoneFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateContactPhoneFormComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CreateContactPhoneFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
