import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EquipmentAttributeSelectorComponent } from './equipment-attribute-selector.component';

describe('EquipmentAttributeSelectorComponent', () => {
  let component: EquipmentAttributeSelectorComponent;
  let fixture: ComponentFixture<EquipmentAttributeSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EquipmentAttributeSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(EquipmentAttributeSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
