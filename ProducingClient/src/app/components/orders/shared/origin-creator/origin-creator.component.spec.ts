import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OriginCreatorComponent } from './origin-creator.component';

describe('OriginCreatorComponent', () => {
  let component: OriginCreatorComponent;
  let fixture: ComponentFixture<OriginCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OriginCreatorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OriginCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
