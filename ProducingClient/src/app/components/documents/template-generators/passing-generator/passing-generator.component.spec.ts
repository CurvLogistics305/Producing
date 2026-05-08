import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PassingGeneratorComponent } from './passing-generator.component';

describe('PassingGeneratorComponent', () => {
  let component: PassingGeneratorComponent;
  let fixture: ComponentFixture<PassingGeneratorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PassingGeneratorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PassingGeneratorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
