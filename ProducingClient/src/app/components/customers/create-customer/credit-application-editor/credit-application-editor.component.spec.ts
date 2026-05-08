import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreditApplicationEditorComponent } from './credit-application-editor.component';

describe('CreditApplicationEditorComponent', () => {
  let component: CreditApplicationEditorComponent;
  let fixture: ComponentFixture<CreditApplicationEditorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreditApplicationEditorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreditApplicationEditorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
