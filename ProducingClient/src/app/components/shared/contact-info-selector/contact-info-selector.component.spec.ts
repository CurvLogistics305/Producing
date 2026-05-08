import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ContactInfoSelectorComponent } from './contact-info-selector.component';

describe('ContactInfoSelectorComponent', () => {
  let component: ContactInfoSelectorComponent;
  let fixture: ComponentFixture<ContactInfoSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ContactInfoSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ContactInfoSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
