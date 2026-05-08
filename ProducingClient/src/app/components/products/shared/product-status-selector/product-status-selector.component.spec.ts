import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProductStatusSelectorComponent } from './product-status-selector.component';

describe('ProductStatusSelectorComponent', () => {
  let component: ProductStatusSelectorComponent;
  let fixture: ComponentFixture<ProductStatusSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductStatusSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ProductStatusSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
