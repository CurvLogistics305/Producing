import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FreightClassHandlerComponent } from './freight-class-handler.component';

describe('FreightClassHandlerComponent', () => {
  let component: FreightClassHandlerComponent;
  let fixture: ComponentFixture<FreightClassHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FreightClassHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(FreightClassHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
