import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CommoditiesHandlerComponent } from './commodities-handler.component';

describe('CommoditiesHandlerComponent', () => {
  let component: CommoditiesHandlerComponent;
  let fixture: ComponentFixture<CommoditiesHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CommoditiesHandlerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CommoditiesHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
