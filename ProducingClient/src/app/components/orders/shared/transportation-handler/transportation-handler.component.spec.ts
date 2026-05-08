import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransportationHandlerComponent } from './transportation-handler.component';

describe('TransportationHandlerComponent', () => {
  let component: TransportationHandlerComponent;
  let fixture: ComponentFixture<TransportationHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TransportationHandlerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TransportationHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
