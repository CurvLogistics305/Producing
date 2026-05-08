import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShelfLifeHandlerComponent } from './shelf-life-handler.component';

describe('ShelfLifeHandlerComponent', () => {
  let component: ShelfLifeHandlerComponent;
  let fixture: ComponentFixture<ShelfLifeHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShelfLifeHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShelfLifeHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
