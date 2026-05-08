import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomersListTableComponent } from './customers-list-table.component';

describe('CustomersListTableComponent', () => {
  let component: CustomersListTableComponent;
  let fixture: ComponentFixture<CustomersListTableComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomersListTableComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CustomersListTableComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
