import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FileJacketGeneratorComponent } from './file-jacket-generator.component';

describe('FileJacketGeneratorComponent', () => {
  let component: FileJacketGeneratorComponent;
  let fixture: ComponentFixture<FileJacketGeneratorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FileJacketGeneratorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FileJacketGeneratorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
