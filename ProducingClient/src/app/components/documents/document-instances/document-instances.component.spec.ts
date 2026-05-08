import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DocumentInstancesComponent } from './document-instances.component';

describe('DocumentInstancesComponent', () => {
  let component: DocumentInstancesComponent;
  let fixture: ComponentFixture<DocumentInstancesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DocumentInstancesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DocumentInstancesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
