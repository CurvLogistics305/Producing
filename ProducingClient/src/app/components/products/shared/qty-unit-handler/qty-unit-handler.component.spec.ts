import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QtyUnitHandlerComponent } from './qty-unit-handler.component';

describe('QtyUnitHandlerComponent', () => {
  let component: QtyUnitHandlerComponent;
  let fixture: ComponentFixture<QtyUnitHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [QtyUnitHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(QtyUnitHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
