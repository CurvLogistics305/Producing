import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BusinessClaimSelectorComponent } from './business-claim-selector.component';

describe('BusinessClaimSelectorComponent', () => {
  let component: BusinessClaimSelectorComponent;
  let fixture: ComponentFixture<BusinessClaimSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BusinessClaimSelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(BusinessClaimSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
