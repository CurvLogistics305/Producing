import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateContactEmailFormComponent } from './create-contact-email-form.component';

describe('CreateContactEmailFormComponent', () => {
  let component: CreateContactEmailFormComponent;
  let fixture: ComponentFixture<CreateContactEmailFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateContactEmailFormComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CreateContactEmailFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
