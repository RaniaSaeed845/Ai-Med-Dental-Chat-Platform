import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Course } from '../../models/course';
import { SemesterDto } from '../../models/semester-dto';
import { CreateCourseRequest } from '../../models/create-course-request';
import { catchError, Observable, throwError } from 'rxjs';
import { UpdateCourseRequest } from '../../models/update-course-request';
import { CommonModule } from '@angular/common';
import { DataService } from '../../services/data.service';

@Component({
  selector: 'app-course-management-component',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './course-management-component.html',
  styleUrl: './course-management-component.css'
})
export class CourseManagementComponent {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);
  private dataService = inject(DataService);
  
  // API base URL - adjust this to match your backend
  private readonly apiUrl = 'https://edubot.runasp.net/api/courses';
  
  // Component state
  courses: Course[] = [];
  semesters: SemesterDto[] = [];
  selectedSemesterId: number | null = null;
  isLoading = false;
  error: string | null = null;
  success: string | null = null;
  
  // Modal state
  isModalOpen = false;
  isEditMode = false;
  editingCourseId: number | null = null;
  
  // Form
  courseForm: FormGroup;
  errorMessage: string = '';
  
  constructor() {
    this.courseForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      semesterIds: [[], Validators.required]
    });
  }
  
  ngOnInit(): void {
    this.loadSemesters();
  }
  
  // API Methods
  private createCourse(request: CreateCourseRequest): Observable<Course> {
    return this.http.post<Course>(this.apiUrl, request)
      .pipe(catchError(this.handleError.bind(this)));
  }
  
  private updateCourse(request: UpdateCourseRequest): Observable<Course> {
    return this.http.put<Course>(this.apiUrl, request)
      .pipe(catchError(this.handleError.bind(this)));
  }
  
  private deleteCourse(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`)
      .pipe(catchError(this.handleError.bind(this)));
  }
  
  private getCourseById(id: number): Observable<Course> {
    return this.http.get<Course>(`${this.apiUrl}/${id}`)
      .pipe(catchError(this.handleError.bind(this)));
  }
  
  private getCoursesBySemester(semesterId: number): Observable<Course[]> {
    return this.http.get<Course[]>(`${this.apiUrl}/BySemester/${semesterId}`)
      .pipe(catchError(this.handleError.bind(this)));
  }
  
  // Load semesters from service
  loadSemesters(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.dataService.getSemestersForAdmin().subscribe({
      next: (data) => {
        this.semesters = data;
        this.isLoading = false;
      },
      error: (err) => {
        this.errorMessage = 'Failed to load semesters. You might not be authorized.';
        this.isLoading = false;
      }
    });
  }
  
  // Event Handlers
  onSemesterChange(semesterId: number): void {
    this.selectedSemesterId = semesterId;
    if (semesterId) {
      this.loadCoursesBySemester(semesterId);
    } else {
      this.courses = [];
    }
  }
  
  loadCoursesBySemester(semesterId: number): void {
    this.isLoading = true;
    this.error = null;
    
    this.getCoursesBySemester(semesterId).subscribe({
      next: (courses) => {
        this.courses = courses;
        this.isLoading = false;
      },
      error: (error) => {
        this.error = 'Failed to load courses';
        this.isLoading = false;
      }
    });
  }
  
  openCreateModal(): void {
    this.isEditMode = false;
    this.editingCourseId = null;
    this.courseForm.reset();
    this.courseForm.patchValue({ 
      semesterIds: this.selectedSemesterId ? [this.selectedSemesterId] : [] 
    });
    this.isModalOpen = true;
    this.clearMessages();
  }
  
  openEditModal(course: Course): void {
    this.isEditMode = true;
    this.editingCourseId = course.id;
    this.courseForm.patchValue({
      name: course.name,
      semesterIds: course.semesterIds || []
    });
    this.isModalOpen = true;
    this.clearMessages();
  }
  
  closeModal(): void {
    this.isModalOpen = false;
    this.courseForm.reset();
    this.clearMessages();
  }
  
  onSubmit(): void {
    if (this.courseForm.valid) {
      const formValue = this.courseForm.value;
      
      if (this.isEditMode && this.editingCourseId) {
        this.updateExistingCourse({
          id: this.editingCourseId,
          ...formValue
        });
      } else {
        this.createNewCourse(formValue);
      }
    } else {
      this.markFormGroupTouched();
    }
  }
  
  private createNewCourse(request: CreateCourseRequest): void {
    this.isLoading = true;
    this.createCourse(request).subscribe({
      next: (course) => {
        // Add course to list if it belongs to currently selected semester
        if (this.selectedSemesterId && course.semesterIds?.includes(this.selectedSemesterId)) {
          this.courses.push(course);
        }
        this.success = 'Course created successfully!';
        this.closeModal();
        this.isLoading = false;
        // Auto-dismiss success message after 5 seconds
        setTimeout(() => this.success = null, 5000);
      },
      error: (error) => {
        this.error = 'Failed to create course';
        this.isLoading = false;
      }
    });
  }
  
  private updateExistingCourse(request: UpdateCourseRequest): void {
    this.isLoading = true;
    this.updateCourse(request).subscribe({
      next: (updatedCourse) => {
        const index = this.courses.findIndex(c => c.id === updatedCourse.id);
        
        // Check if updated course still belongs to selected semester
        if (this.selectedSemesterId && updatedCourse.semesterIds?.includes(this.selectedSemesterId)) {
          if (index !== -1) {
            this.courses[index] = updatedCourse;
          } else {
            this.courses.push(updatedCourse);
          }
        } else if (index !== -1) {
          // Remove from list if no longer in selected semester
          this.courses.splice(index, 1);
        }
        
        this.success = 'Course updated successfully!';
        this.closeModal();
        this.isLoading = false;
        // Auto-dismiss success message after 5 seconds
        setTimeout(() => this.success = null, 5000);
      },
      error: (error) => {
        this.error = 'Failed to update course';
        this.isLoading = false;
      }
    });
  }
  
  deleteCourseConfirm(course: Course): void {
    if (confirm(`Are you sure you want to delete "${course.name}"?`)) {
      this.isLoading = true;
      this.deleteCourse(course.id).subscribe({
        next: () => {
          this.courses = this.courses.filter(c => c.id !== course.id);
          this.success = 'Course deleted successfully!';
          this.isLoading = false;
          // Auto-dismiss success message after 5 seconds
          setTimeout(() => this.success = null, 5000);
        },
        error: (error) => {
          this.error = 'Failed to delete course';
          this.isLoading = false;
        }
      });
    }
  }
  
  // Semester selection helpers
  isSemesterSelected(semesterId: number): boolean {
    const selectedIds = this.courseForm.get('semesterIds')?.value || [];
    return selectedIds.includes(semesterId);
  }
  
  toggleSemester(semesterId: number): void {
    const selectedIds = this.courseForm.get('semesterIds')?.value || [];
    const index = selectedIds.indexOf(semesterId);
    
    if (index > -1) {
      // Remove semester
      selectedIds.splice(index, 1);
    } else {
      // Add semester
      selectedIds.push(semesterId);
    }
    
    this.courseForm.patchValue({ semesterIds: [...selectedIds] });
  }
  
  getSemesterName(semesterId: number): string {
    const semester = this.semesters.find(s => s.id === semesterId);
    return semester ? semester.name : `Semester ${semesterId}`;
  }
  
  // Helper Methods
  private handleError(error: HttpErrorResponse) {
    console.error('An error occurred:', error);
    return throwError(() => error);
  }
  
  private markFormGroupTouched(): void {
    Object.keys(this.courseForm.controls).forEach(key => {
      const control = this.courseForm.get(key);
      control?.markAsTouched();
    });
  }
  
  isFieldInvalid(fieldName: string): boolean {
    const field = this.courseForm.get(fieldName);
    return !!(field?.invalid && (field?.dirty || field?.touched));
  }
  
  getFieldError(fieldName: string): string {
    const field = this.courseForm.get(fieldName);
    if (field?.errors && (field?.dirty || field?.touched)) {
      if (field.errors['required']) return `${this.getFieldLabel(fieldName)} is required`;
      if (field.errors['minlength']) return `${this.getFieldLabel(fieldName)} must be at least ${field.errors['minlength'].requiredLength} characters`;
      if (field.errors['min']) return `${this.getFieldLabel(fieldName)} must be at least ${field.errors['min'].min}`;
      if (field.errors['max']) return `${this.getFieldLabel(fieldName)} cannot exceed ${field.errors['max'].max}`;
    }
    return '';
  }
  
  private getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      name: 'Course Name',
      code: 'Course Code',
      description: 'Description',
      credits: 'Credits',
      semesterIds: 'At least one semester'
    };
    return labels[fieldName] || fieldName;
  }
  
  private clearMessages(): void {
    this.error = null;
    this.success = null;
  }
}