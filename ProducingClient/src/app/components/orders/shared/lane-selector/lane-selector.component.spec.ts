import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LaneSelectorComponent } from './lane-selector.component';

describe('LaneSelectorComponent', () => {
  let component: LaneSelectorComponent;
  let fixture: ComponentFixture<LaneSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LaneSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(LaneSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
