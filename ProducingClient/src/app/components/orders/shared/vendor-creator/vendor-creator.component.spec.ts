import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VendorCreatorComponent } from './vendor-creator.component';

describe('VendorCreatorComponent', () => {
  let component: VendorCreatorComponent;
  let fixture: ComponentFixture<VendorCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VendorCreatorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(VendorCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
