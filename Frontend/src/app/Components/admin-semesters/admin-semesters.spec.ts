import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdminSemesters } from './admin-semesters';

describe('AdminSemesters', () => {
  let component: AdminSemesters;
  let fixture: ComponentFixture<AdminSemesters>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminSemesters]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AdminSemesters);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
