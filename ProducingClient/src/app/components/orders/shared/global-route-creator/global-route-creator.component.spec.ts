import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GlobalRouteCreatorComponent } from './global-route-creator.component';

describe('GlobalRouteCreatorComponent', () => {
  let component: GlobalRouteCreatorComponent;
  let fixture: ComponentFixture<GlobalRouteCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GlobalRouteCreatorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(GlobalRouteCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
