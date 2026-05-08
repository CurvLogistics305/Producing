import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DestinationCreatorComponent } from './destination-creator.component';

describe('DestinationCreatorComponent', () => {
  let component: DestinationCreatorComponent;
  let fixture: ComponentFixture<DestinationCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DestinationCreatorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DestinationCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
