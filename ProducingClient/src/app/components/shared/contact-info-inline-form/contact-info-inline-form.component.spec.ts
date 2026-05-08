import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ContactInfoInlineFormComponent } from './contact-info-inline-form.component';

describe('ContactInfoInlineFormComponent', () => {
  let component: ContactInfoInlineFormComponent;
  let fixture: ComponentFixture<ContactInfoInlineFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ContactInfoInlineFormComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ContactInfoInlineFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
