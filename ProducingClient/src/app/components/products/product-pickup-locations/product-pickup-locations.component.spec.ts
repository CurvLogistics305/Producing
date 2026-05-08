import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProductPickupLocationsComponent } from './product-pickup-locations.component';

describe('ProductPickupLocationsComponent', () => {
  let component: ProductPickupLocationsComponent;
  let fixture: ComponentFixture<ProductPickupLocationsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductPickupLocationsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ProductPickupLocationsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
