import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShipmentsWidgetComponent } from './shipments-widget.component';

describe('ShipmentsWidgetComponent', () => {
  let component: ShipmentsWidgetComponent;
  let fixture: ComponentFixture<ShipmentsWidgetComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShipmentsWidgetComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShipmentsWidgetComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
