import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreditSupplierListComponent } from './credit-supplier-list.component';

describe('CreditSupplierListComponent', () => {
  let component: CreditSupplierListComponent;
  let fixture: ComponentFixture<CreditSupplierListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreditSupplierListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreditSupplierListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
