import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QuickbooksCallbackComponent } from './quickbooks-callback.component';

describe('QuickbooksCallbackComponent', () => {
  let component: QuickbooksCallbackComponent;
  let fixture: ComponentFixture<QuickbooksCallbackComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [QuickbooksCallbackComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(QuickbooksCallbackComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
