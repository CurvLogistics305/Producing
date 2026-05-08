import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WeightHandlerComponent } from './weight-handler.component';

describe('WeightHandlerComponent', () => {
  let component: WeightHandlerComponent;
  let fixture: ComponentFixture<WeightHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WeightHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(WeightHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
