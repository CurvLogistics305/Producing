import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GlobalRouteSelectorComponent } from './global-route-selector.component';

describe('GlobalRouteSelectorComponent', () => {
  let component: GlobalRouteSelectorComponent;
  let fixture: ComponentFixture<GlobalRouteSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GlobalRouteSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(GlobalRouteSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
