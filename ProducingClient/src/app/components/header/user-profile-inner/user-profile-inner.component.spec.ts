import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserProfileInnerComponent } from './user-profile-inner.component';

describe('UserProfileInnerComponent', () => {
  let component: UserProfileInnerComponent;
  let fixture: ComponentFixture<UserProfileInnerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserProfileInnerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(UserProfileInnerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
