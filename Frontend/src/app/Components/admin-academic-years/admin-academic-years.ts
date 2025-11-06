
import { Component, OnInit } from '@angular/core';
import { AcademicYearService, AcademicYear, AcademicYearCreate, AcademicYearUpdate } from '../../services/academic-year.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-admin-academic-years',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-academic-years.html'
})
export class AdminAcademicYearsComponent implements OnInit {
  academicYears: AcademicYear[] = [];
  newYear: AcademicYearCreate = { name: '' };
  editYear: AcademicYearUpdate = { name: '' };
  editingId: number | null = null;
  loading = false;

  constructor(private academicYearService: AcademicYearService) {}

  ngOnInit() {
    this.loadAcademicYears();
  }

  loadAcademicYears() {
    this.loading = true;
    this.academicYearService.getAll().subscribe({
      next: (data) => {
        this.academicYears = data;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  addYear() {
    if (!this.newYear.name.trim()) return;
    this.academicYearService.create(this.newYear).subscribe({
      next: () => {
        this.newYear.name = '';
        this.loadAcademicYears();
      }
    });
  }

  startEdit(year: AcademicYear) {
    this.editingId = year.id;
    this.editYear = { name: year.name };
  }

  saveEdit(id: number) {
    this.academicYearService.update(id, this.editYear).subscribe({
      next: () => {
        this.editingId = null;
        this.loadAcademicYears();
      }
    });
  }

  deleteYear(id: number) {
    if (!confirm('Are you sure you want to delete this academic year?')) return;
    this.academicYearService.delete(id).subscribe({
      next: () => this.loadAcademicYears()
    });
  }
}
