import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CostSelectorComponent } from './cost-selector.component';

describe('CostSelectorComponent', () => {
  let component: CostSelectorComponent;
  let fixture: ComponentFixture<CostSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CostSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CostSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
