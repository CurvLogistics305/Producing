import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreditSupplierEditorComponent } from './credit-supplier-editor.component';

describe('CreditSupplierEditorComponent', () => {
  let component: CreditSupplierEditorComponent;
  let fixture: ComponentFixture<CreditSupplierEditorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreditSupplierEditorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreditSupplierEditorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
