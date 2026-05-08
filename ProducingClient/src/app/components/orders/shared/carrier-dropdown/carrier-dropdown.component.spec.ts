import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CarrierDropdownComponent } from './carrier-dropdown.component';

describe('CarrierDropdownComponent', () => {
  let component: CarrierDropdownComponent;
  let fixture: ComponentFixture<CarrierDropdownComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CarrierDropdownComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CarrierDropdownComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
