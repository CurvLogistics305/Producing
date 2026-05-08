import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SearchShipmentsComponent } from './shipments-search.component';

describe('SearchComponent', () => {
  let component: SearchShipmentsComponent;
  let fixture: ComponentFixture<SearchShipmentsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SearchShipmentsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(SearchShipmentsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
