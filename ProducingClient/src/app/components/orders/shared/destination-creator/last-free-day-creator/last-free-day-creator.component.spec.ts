import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LastFreeDayCreatorComponent } from './last-free-day-creator.component';

describe('LastFreeDayCreatorComponent', () => {
  let component: LastFreeDayCreatorComponent;
  let fixture: ComponentFixture<LastFreeDayCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LastFreeDayCreatorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(LastFreeDayCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
