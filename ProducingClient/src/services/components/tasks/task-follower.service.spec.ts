import { TestBed } from '@angular/core/testing';

import { TaskFollowerService } from './task-follower.service';

describe('TaskFollowerService', () => {
  let service: TaskFollowerService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TaskFollowerService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
