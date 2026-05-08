import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ParentOrderDropdownComponent } from './parent-order-dropdown.component';

describe('ParentOrderDropdownComponent', () => {
  let component: ParentOrderDropdownComponent;
  let fixture: ComponentFixture<ParentOrderDropdownComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ParentOrderDropdownComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ParentOrderDropdownComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
