import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DirectionCreatorComponent } from './direction-creator.component';

describe('DirectionCreatorComponent', () => {
  let component: DirectionCreatorComponent;
  let fixture: ComponentFixture<DirectionCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DirectionCreatorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DirectionCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
