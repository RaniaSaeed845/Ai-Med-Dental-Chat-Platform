import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { DoctorCoursesResponse } from '../../models/doctor-courses-response';
import { Course } from '../../models/course';
import { DoctorService } from '../../services/doctor-service';
import { AuthService } from '../../services/auth-service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-dashboard-component',
  imports: [CommonModule],
  templateUrl: './doctorCourseSelectionPage.html',
  styleUrl: './doctorCourseSelectionPage.css'
})
export class doctorCourseSelectionPage implements OnInit {
  @ViewChild('actionButtonsSection') actionButtonsSection!: ElementRef;

  doctorData: DoctorCoursesResponse | null = null;
  selectedCourse: Course | null = null;
  loading = true;
  error: string | null = null;
  sidebarOpen = false;
  buttonPulse = false;
  isProcessing = false;

  constructor(
    private doctorService: DoctorService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadDoctorData();
  }

  loadDoctorData(): void {
    this.loading = true;
    this.error = null;
    
    this.doctorService.getDoctorData().subscribe({
      next: (data) => {
        this.doctorData = data;
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Failed to load data. Please try again.';
        this.loading = false;
        console.error('Error loading doctor data:', error);
      }
    });
  }

  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }

  closeSidebar(): void {
    this.sidebarOpen = false;
  }

  selectCourse(course: Course): void {
    this.selectedCourse = course;
    
    // Trigger pulse animation
    this.buttonPulse = true;
    setTimeout(() => {
      this.buttonPulse = false;
    }, 1200);

    // Scroll to action buttons section
    setTimeout(() => {
      if (this.actionButtonsSection) {
        this.actionButtonsSection.nativeElement.scrollIntoView({ 
          behavior: 'smooth', 
          block: 'center' 
        });
      }
    }, 100);
  }

  navigateToGenerateExam(): void {
    if (this.selectedCourse) {
      this.isProcessing = true;
      
      // Store the selected course ID for use in the topics page
      localStorage.setItem('selectedCourseId', this.selectedCourse.id.toString());
      
      // Navigate to the topics page that will consume the topics endpoint
      this.router.navigate(['/QuizGenerator'], { 
        queryParams: { courseId: this.selectedCourse.id }
      });
      
      this.isProcessing = false;
    }
  }

  navigateToUploadPDF(): void {
    if (this.selectedCourse) {
      this.isProcessing = true;
      
      // Store the selected course ID for potential use in the upload page
      localStorage.setItem('selectedCourseId', this.selectedCourse.id.toString());
      
      // Navigate to the PDF upload page
      this.router.navigate(['/upload-pdf'], { 
        queryParams: { courseId: this.selectedCourse.id }
      });
      
      this.isProcessing = false;
    }
  }

  getCourseIcon(courseName: string): string {
    const icons: { [key: string]: string } = {
      'Crown Part1': '🦷',
      'Prosthesis Part1': '🔬',
      'Operative Part1': '🔍',
      'Endo Part1': '📚',
      'Surgery Part1': '🦴',
      'Xray Part1': '📡',
      'Orthodontics Part1': '🦷',
      'Crown Part2': '🦷',
      'Prosthesis Part2': '🔬',
      'Operative Part2': '🔍',
      'Endo Part2': '📚',
      'Surgery Part2': '🦴',
      'Xray Part2': '📡',
      'Orthodontics Part2': '🦷'
    };
    return icons[courseName] || '📖';
  }

  getDoctorInitials(doctorName: string): string {
    if (!doctorName || doctorName.trim() === '') {
      return 'DR';
    }
    return doctorName.split(' ').map(n => n[0]).join('').toUpperCase();
  }

  logout(): void {
    this.authService.logout();
  }
}