import { Component, OnDestroy, OnInit } from '@angular/core';
import { Student } from '../../models/student.interface';
import { ToastData } from '../../models/toast-data';
import { debounceTime, distinctUntilChanged, Subject, takeUntil } from 'rxjs';
import { StudentManagementService } from '../../services/student-management-service';
import { ApiError } from '../../models/api-error';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-student-management-component',
  imports: [CommonModule, FormsModule],
  templateUrl: './student-management-component.html',
  styleUrl: './student-management-component.css'
})
export class StudentManagementComponent implements OnInit, OnDestroy {
  students: Student[] = [];
  filteredStudents: Student[] = [];
  selectedStudent: Student | null = null;
  searchTerm = '';
  loading = false;
  error: string | null = null;
  showStudentModal = false;
  showDeleteConfirmModal = false;
  studentToDelete: Student | null = null;
  toast: ToastData = { message: '', type: 'info', show: false };

  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<string>();

  constructor(private studentService: StudentManagementService) {
    // Setup search debouncing
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      takeUntil(this.destroy$)
    ).subscribe(searchTerm => {
      this.performSearch(searchTerm);
    });
  }

  ngOnInit(): void {
    this.loadStudents();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadStudents(): void {
    this.loading = true;
    this.error = null;

    this.studentService.getStudents().pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (students) => {
        this.students = students;
        this.filteredStudents = students;
        this.loading = false;
      },
      error: (error: ApiError) => {
        this.error = error.message;
        this.loading = false;
        this.showToast('Failed to load students', 'error');
      }
    });
  }

  onSearchChange(searchTerm: string): void {
    this.searchTerm = searchTerm;
    if (searchTerm.trim()) {
      this.searchSubject.next(searchTerm.trim());
    } else {
      this.filteredStudents = this.students;
    }
  }

  private performSearch(searchTerm: string): void {
    if (!searchTerm.trim()) {
      this.filteredStudents = this.students;
      return;
    }

    this.loading = true;
    this.studentService.searchStudentsByName(searchTerm).pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (students) => {
        this.filteredStudents = students;
        this.loading = false;
      },
      error: (error: ApiError) => {
        this.error = error.message;
        this.loading = false;
        this.showToast('Search failed', 'error');
      }
    });
  }

  viewStudentDetails(studentId: number): void {
    this.loading = true;
    this.studentService.getStudentById(studentId).pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (student) => {
        this.selectedStudent = student;
        this.showStudentModal = true;
        this.loading = false;
      },
      error: (error: ApiError) => {
        this.error = error.message;
        this.loading = false;
        this.showToast('Failed to load student details', 'error');
      }
    });
  }

  confirmDelete(student: Student): void {
    this.studentToDelete = student;
    this.showDeleteConfirmModal = true;
  }

  deleteStudent(): void {
    if (!this.studentToDelete) return;

    this.loading = true;
    const studentId = this.studentToDelete.id;
    const studentName = this.studentToDelete.fullName;

    this.studentService.deleteStudent(studentId).pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: () => {
        this.students = this.students.filter(s => s.id !== studentId);
        this.filteredStudents = this.filteredStudents.filter(s => s.id !== studentId);
        this.showDeleteConfirmModal = false;
        this.studentToDelete = null;
        this.loading = false;
        this.showToast(`${studentName} has been deleted successfully`, 'success');
      },
      error: (error: ApiError) => {
        this.error = error.message;
        this.loading = false;
        this.showToast('Failed to delete student', 'error');
      }
    });
  }

  toggleStudentStatus(student: Student): void {
    const newStatus = !student.isActive;
    this.studentService.updateStudentStatus(student.id, newStatus).pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: () => {
        student.isActive = newStatus;
        const statusText = newStatus ? 'activated' : 'deactivated';
        this.showToast(`${student.fullName} has been ${statusText}`, 'success');
      },
      error: (error: ApiError) => {
        this.showToast('Failed to update student status', 'error');
      }
    });
  }

  closeStudentModal(): void {
    this.showStudentModal = false;
    this.selectedStudent = null;
  }

  closeDeleteModal(): void {
    this.showDeleteConfirmModal = false;
    this.studentToDelete = null;
  }

  clearSearch(): void {
    this.searchTerm = '';
    this.filteredStudents = this.students;
  }

  refreshData(): void {
    this.searchTerm = '';
    this.loadStudents();
  }

  private showToast(message: string, type: ToastData['type']): void {
    this.toast = { message, type, show: true };
    setTimeout(() => {
      this.toast.show = false;
    }, 4000);
  }

  getStudentInitials(fullName: string): string {
  if (!fullName) return '';
  return fullName
    .split(' ')
    .filter(n => n) 
    .map(n => n[0])
    .join('')
    .substring(0, 2)
    .toUpperCase();
}

}
