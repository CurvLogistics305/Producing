import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ContactsListTableComponent } from './contacts-list-table.component';

describe('ContactsListTableComponent', () => {
  let component: ContactsListTableComponent;
  let fixture: ComponentFixture<ContactsListTableComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ContactsListTableComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ContactsListTableComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
