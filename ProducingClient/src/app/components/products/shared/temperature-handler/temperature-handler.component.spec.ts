import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TemperatureHandlerComponent } from './temperature-handler.component';

describe('TemperatureHandlerComponent', () => {
  let component: TemperatureHandlerComponent;
  let fixture: ComponentFixture<TemperatureHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TemperatureHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(TemperatureHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
