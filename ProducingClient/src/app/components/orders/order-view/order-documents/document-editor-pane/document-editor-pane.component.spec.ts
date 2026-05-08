import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DocumentEditorPaneComponent } from './document-editor-pane.component';

describe('DocumentEditorPaneComponent', () => {
  let component: DocumentEditorPaneComponent;
  let fixture: ComponentFixture<DocumentEditorPaneComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DocumentEditorPaneComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DocumentEditorPaneComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
