import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VolumeHandlerComponent } from './volume-handler.component';

describe('VolumeHandlerComponent', () => {
  let component: VolumeHandlerComponent;
  let fixture: ComponentFixture<VolumeHandlerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VolumeHandlerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(VolumeHandlerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
