import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdminAcademicYears } from './admin-academic-years';

describe('AdminAcademicYears', () => {
  let component: AdminAcademicYears;
  let fixture: ComponentFixture<AdminAcademicYears>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminAcademicYears]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AdminAcademicYears);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
