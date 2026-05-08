import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LocationInfoSelectorComponent } from './location-info-selector.component';

describe('LocationInfoSelectorComponent', () => {
  let component: LocationInfoSelectorComponent;
  let fixture: ComponentFixture<LocationInfoSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LocationInfoSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(LocationInfoSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
