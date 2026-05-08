import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DirectChatsComponent } from './direct-chats.component';

describe('DirectChatsComponent', () => {
  let component: DirectChatsComponent;
  let fixture: ComponentFixture<DirectChatsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DirectChatsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DirectChatsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
