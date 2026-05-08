import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PickUpSelectorComponent } from './pick-up-selector.component';

describe('PickUpSelectorComponent', () => {
  let component: PickUpSelectorComponent;
  let fixture: ComponentFixture<PickUpSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PickUpSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(PickUpSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
