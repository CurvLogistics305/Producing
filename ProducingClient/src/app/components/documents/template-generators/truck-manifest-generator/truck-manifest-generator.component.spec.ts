import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TruckManifestGeneratorComponent } from './truck-manifest-generator.component';

describe('TruckManifestGeneratorComponent', () => {
  let component: TruckManifestGeneratorComponent;
  let fixture: ComponentFixture<TruckManifestGeneratorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TruckManifestGeneratorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TruckManifestGeneratorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
