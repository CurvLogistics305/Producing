import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CostLineItemSelectorComponent } from './cost-line-item-selector.component';

describe('CostLineItemSelectorComponent', () => {
  let component: CostLineItemSelectorComponent;
  let fixture: ComponentFixture<CostLineItemSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CostLineItemSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CostLineItemSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
