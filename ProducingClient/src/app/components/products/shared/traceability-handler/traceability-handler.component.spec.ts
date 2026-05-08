import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TraceabilityHandlerComponent } from './traceability-handler.component';

describe('TraceabilityHandlerComponent', () => {
  let component: TraceabilityHandlerComponent;
  let fixture: ComponentFixture<TraceabilityHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TraceabilityHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(TraceabilityHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
