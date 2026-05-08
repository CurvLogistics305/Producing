import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ReportTemplateManagerComponent } from './report-template-manager.component';

describe('ReportTemplateManagerComponent', () => {
  let component: ReportTemplateManagerComponent;
  let fixture: ComponentFixture<ReportTemplateManagerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReportTemplateManagerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ReportTemplateManagerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
