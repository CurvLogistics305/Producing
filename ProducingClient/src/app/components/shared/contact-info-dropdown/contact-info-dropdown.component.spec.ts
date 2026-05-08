import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ContactInfoDropdownComponent } from './contact-info-dropdown.component';

describe('ContactInfoDropdownComponent', () => {
  let component: ContactInfoDropdownComponent;
  let fixture: ComponentFixture<ContactInfoDropdownComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ContactInfoDropdownComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ContactInfoDropdownComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
