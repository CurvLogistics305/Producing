import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DimensionsHandlerComponent } from './dimensions-handler.component';

describe('DimensionsHandlerComponent', () => {
  let component: DimensionsHandlerComponent;
  let fixture: ComponentFixture<DimensionsHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DimensionsHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DimensionsHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
