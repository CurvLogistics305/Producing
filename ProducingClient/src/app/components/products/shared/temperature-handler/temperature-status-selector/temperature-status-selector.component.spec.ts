import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TemperatureStatusSelectorComponent } from './temperature-status-selector.component';

describe('TemperatureStatusSelectorComponent', () => {
  let component: TemperatureStatusSelectorComponent;
  let fixture: ComponentFixture<TemperatureStatusSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TemperatureStatusSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(TemperatureStatusSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
