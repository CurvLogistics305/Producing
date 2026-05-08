import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DocTypeCreatorComponent } from './doc-type-creator.component';

describe('DocTypeCreatorComponent', () => {
  let component: DocTypeCreatorComponent;
  let fixture: ComponentFixture<DocTypeCreatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DocTypeCreatorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DocTypeCreatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
