import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateDocumentTemplateComponent } from './create-document-template.component';

describe('CreateDocumentTemplateComponent', () => {
  let component: CreateDocumentTemplateComponent;
  let fixture: ComponentFixture<CreateDocumentTemplateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateDocumentTemplateComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreateDocumentTemplateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
