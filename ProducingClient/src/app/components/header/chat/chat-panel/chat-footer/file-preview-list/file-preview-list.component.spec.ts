import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FilePreviewListComponent } from './file-preview-list.component';

describe('FilePreviewListComponent', () => {
  let component: FilePreviewListComponent;
  let fixture: ComponentFixture<FilePreviewListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FilePreviewListComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(FilePreviewListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
