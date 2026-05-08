import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DirectionDropdownComponent } from './direction-dropdown.component';

describe('DirectionDropdownComponent', () => {
  let component: DirectionDropdownComponent;
  let fixture: ComponentFixture<DirectionDropdownComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DirectionDropdownComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DirectionDropdownComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
