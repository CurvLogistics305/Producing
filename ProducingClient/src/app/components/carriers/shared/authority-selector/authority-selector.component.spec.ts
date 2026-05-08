import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AuthoritySelectorComponent } from './authority-selector.component';

describe('AuthoritySelectorComponent', () => {
  let component: AuthoritySelectorComponent;
  let fixture: ComponentFixture<AuthoritySelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AuthoritySelectorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AuthoritySelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
