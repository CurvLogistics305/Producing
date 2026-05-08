import { TestBed } from '@angular/core/testing';

import { ProductNotesService } from './product-notes.service';

describe('ProductNotesService', () => {
  let service: ProductNotesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ProductNotesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
