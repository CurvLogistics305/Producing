import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BolGeneratorComponent } from './bol-generator.component';

describe('BolGeneratorComponent', () => {
  let component: BolGeneratorComponent;
  let fixture: ComponentFixture<BolGeneratorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BolGeneratorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BolGeneratorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
