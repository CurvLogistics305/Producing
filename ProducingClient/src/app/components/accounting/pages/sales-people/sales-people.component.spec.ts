import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SalesPeopleComponent } from './sales-people.component';

describe('SalesPeopleComponent', () => {
  let component: SalesPeopleComponent;
  let fixture: ComponentFixture<SalesPeopleComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SalesPeopleComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SalesPeopleComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
