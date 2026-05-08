import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AppointmentAttributeHandlerComponent } from './appointment-attribute-handler.component';

describe('AppointmentAttributeHandlerComponent', () => {
  let component: AppointmentAttributeHandlerComponent;
  let fixture: ComponentFixture<AppointmentAttributeHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppointmentAttributeHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AppointmentAttributeHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
