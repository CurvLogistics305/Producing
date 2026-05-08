import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SalesPeopleDetailComponent } from './sales-people-detail.component';

describe('SalesPeopleDetailComponent', () => {
  let component: SalesPeopleDetailComponent;
  let fixture: ComponentFixture<SalesPeopleDetailComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SalesPeopleDetailComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SalesPeopleDetailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
