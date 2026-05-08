import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransportationCreatorComponent } from './transportation-creator.component';

describe('TransportationCreatorComponent', () => {
  let component: TransportationCreatorComponent;
  let fixture: ComponentFixture<TransportationCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TransportationCreatorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TransportationCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
