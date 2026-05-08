import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SpecialConditionsHandlerComponent } from './special-conditions-handler.component';

describe('SpecialConditionsHandlerComponent', () => {
  let component: SpecialConditionsHandlerComponent;
  let fixture: ComponentFixture<SpecialConditionsHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SpecialConditionsHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(SpecialConditionsHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
