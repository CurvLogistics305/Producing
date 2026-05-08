import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddToGroupModalComponent } from './add-to-group-modal.component';

describe('AddToGroupModalComponent', () => {
  let component: AddToGroupModalComponent;
  let fixture: ComponentFixture<AddToGroupModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddToGroupModalComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AddToGroupModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
