import { Component, ElementRef, HostListener, OnInit, ViewChild } from '@angular/core';
import { Course } from '../../models/course';
import { DoctorProfile } from '../../models/doctor-profile';
import { HttpClient, HttpEventType, HttpHeaders } from '@angular/common/http';
import { ActivatedRoute, Router } from '@angular/router';
import { UploadResponse } from '../../models/upload-response';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-upload-pdf-component',
  imports: [CommonModule, FormsModule],
  templateUrl: './upload-pdf-component.html',
  styleUrl: './upload-pdf-component.css'
})
export class UploadPdfComponent implements OnInit {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  courses: Course[] = [];
  selectedCourseId: number | null = null;
  preSelectedCourseId: number | null = null;
  selectedFile: File | null = null;
  
  loading = false;
  uploading = false;
  uploadProgress = 0;
  errorMessage: string | null = null;
  successMessage: string | null = null;
  
  doctorProfile: DoctorProfile | null = null;
  isProfileMenuOpen = false;
  bookTitle: string = '';

  
  // Drag and drop states
  isDragOver = false;
  
  // File validation
  maxFileSize = 10 * 1024 * 1024; // 10MB
  allowedTypes = ['application/pdf'];

  constructor(
    private http: HttpClient,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    // Get the courseId from query parameters or localStorage
    this.route.queryParams.subscribe(params => {
      const courseIdFromQuery = params['courseId'];
      const courseIdFromStorage = localStorage.getItem('selectedCourseId');
      
      if (courseIdFromQuery) {
        this.preSelectedCourseId = parseInt(courseIdFromQuery, 10);
      } else if (courseIdFromStorage) {
        this.preSelectedCourseId = parseInt(courseIdFromStorage, 10);
      }
    });

    this.fetchAvailableCourses();
    this.fetchDoctorProfile();
  }

  private getAuthHeaders(): HttpHeaders | null {
    const token = localStorage.getItem('authToken');
    if (!token) {
      this.errorMessage = 'Authentication error. Please log in again.';
      return null;
    }
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  fetchAvailableCourses(): void {
    const headers = this.getAuthHeaders();
    if (!headers) return;

    this.http.get<Course[]>('https://edubot.runasp.net/api/Doctor/available-courses', { headers })
      .subscribe({
        next: (data) => {
          this.courses = data;
          
          // Auto-select the pre-selected course if it exists in the courses list
          if (this.preSelectedCourseId) {
            const courseExists = this.courses.find(course => course.id === this.preSelectedCourseId);
            if (courseExists) {
              this.selectedCourseId = this.preSelectedCourseId;
            }
          }
        },
        error: (err) => {
          this.errorMessage = 'Could not load your available courses.';
          console.error('Failed to fetch courses:', err);
        }
      });
  }

  fetchDoctorProfile(): void {
    const headers = this.getAuthHeaders();
    if (!headers) return;

    this.http.get<DoctorProfile>('https://edubot.runasp.net/api/Doctor/profile', { headers })
      .subscribe({
        next: (profile) => {
          this.doctorProfile = profile;
        },
        error: (err) => {
          console.error('Failed to fetch doctor profile:', err);
        }
      });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.handleFileSelection(input.files[0]);
    }
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragOver = true;
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragOver = false;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragOver = false;

    if (event.dataTransfer?.files && event.dataTransfer.files.length > 0) {
      this.handleFileSelection(event.dataTransfer.files[0]);
    }
  }

  private handleFileSelection(file: File): void {
    this.clearMessages();

    // Validate file type
    if (!this.allowedTypes.includes(file.type)) {
      this.errorMessage = 'Please select a PDF file only.';
      return;
    }

    // Validate file size
    if (file.size > this.maxFileSize) {
      this.errorMessage = 'File size must be less than 10MB.';
      return;
    }

    this.selectedFile = file;
  }

  triggerFileInput(): void {
    this.fileInput.nativeElement.click();
  }

  removeSelectedFile(): void {
    this.selectedFile = null;
    this.fileInput.nativeElement.value = '';
    this.clearMessages();
  }

uploadPDF(): void {
  if (!this.selectedFile || !this.selectedCourseId || !this.bookTitle.trim()) {
    this.errorMessage = 'Please select a course, choose a PDF file, and enter a book title.';
    return;
  }

  this.uploading = true;
  this.uploadProgress = 0;
  this.clearMessages();

  const headers = this.getAuthHeaders();
  if (!headers) {
    this.uploading = false;
    return;
  }

  const formData = new FormData();
  formData.append('file', this.selectedFile);
  formData.append('courseId', this.selectedCourseId.toString());
  formData.append('title', this.bookTitle.trim()); // 🟢 استعمل العنوان من input

  const uploadHeaders = new HttpHeaders({
    'Authorization': headers.get('Authorization') || ''
  });

  this.http.post<UploadResponse>('https://edubot.runasp.net/api/Pdf/upload-and-store', formData, {
    headers: uploadHeaders,
    reportProgress: true,
    observe: 'events'
  }).subscribe({
    next: (event) => {
      if (event.type === HttpEventType.UploadProgress) {
        if (event.total) {
          this.uploadProgress = Math.round(100 * event.loaded / event.total);
        }
      } else if (event.type === HttpEventType.Response) {
        this.uploading = false;
        this.uploadProgress = 100;

        const response = event.body;
        if (response?.success) {
          this.successMessage = response.message || 'PDF uploaded successfully!';
          this.selectedFile = null;
          this.bookTitle = ''; // 🟢 امسح العنوان بعد الرفع
          this.fileInput.nativeElement.value = '';
        } else {
          this.errorMessage = response?.message || 'Upload failed. Please try again.';
        }
      }
    },
    error: (err) => {
      this.uploading = false;
      this.uploadProgress = 0;
      this.errorMessage = err.error?.message || 'Upload failed. Please try again.';
      console.error('Upload error:', err);
    }
  });
}


  private clearMessages(): void {
    this.errorMessage = null;
    this.successMessage = null;
  }

  getSelectedCourseName(): string {
    const course = this.courses.find(c => c.id === this.selectedCourseId);
    return course ? course.name : '';
  }

  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  }

  toggleProfileMenu(event: MouseEvent): void {
    event.stopPropagation();
    this.isProfileMenuOpen = !this.isProfileMenuOpen;
  }

  logout(): void {
    localStorage.removeItem('authToken');
    localStorage.removeItem('selectedCourseId');
    this.router.navigate(['/login']);
  }

  backToDashboard(): void {
    this.router.navigate(['/DoctorCourseSelection']);
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (this.isProfileMenuOpen) {
      this.isProfileMenuOpen = false;
    }
  }
}
