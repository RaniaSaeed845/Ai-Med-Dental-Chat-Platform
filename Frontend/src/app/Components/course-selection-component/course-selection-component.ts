import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { StudentCoursesResponse } from '../../models/student-courses-response';
import { Course } from '../../models/course';
import { Router } from '@angular/router';
import { NewStudentService } from '../../services/Newstudent-service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-course-selection-component',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './course-selection-component.html',
  styleUrl: './course-selection-component.css'
})
export class CourseSelectionComponent implements OnInit {
  @ViewChild('startStudySection') startStudySection!: ElementRef;

  studentData: StudentCoursesResponse | null = null;
  selectedCourse: Course | null = null;
  loading = true;
  error: string | null = null;
  sidebarOpen = false;
  buttonPulse = false;

  studentId!: number;

  constructor(
    private studentService: NewStudentService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadStudentCourses();
  }

  

  loadStudentCourses(): void {
    this.loading = true;
    this.error = null;
    this.studentService.getStudentCourses().subscribe({
      next: (data) => {
        this.studentData = data;
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Failed to load courses. Please try again.';
        this.loading = false;
        console.error('Error loading courses:', error);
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
    
    // Trigger button pulse animation using CSS classes
    this.buttonPulse = true;
    setTimeout(() => {
      this.buttonPulse = false;
    }, 1200);

    // Smooth scroll to Start Study button
    setTimeout(() => {
      if (this.startStudySection) {
        this.startStudySection.nativeElement.scrollIntoView({ 
          behavior: 'smooth', 
          block: 'center' 
        });
      }
    }, 100);
  }

startStudy(): void {
  if (this.selectedCourse) {
    this.studentService.updateSelectedCourse(this.selectedCourse.id).subscribe({
      next: (res: any) => {
        if (res.success) {
          this.router.navigate(['/ChatPage']);
        } else {
          alert(res.message || 'Course selection failed');
        }
      },
      error: (err) => {
        console.error('Failed to select course:', err);
        alert(err.error?.message || 'An error occurred while selecting the course');
      }
    });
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

  getStudentInitials(studentName: string): string {
    if (!studentName || studentName.trim() === '') {
      return ''; 
    }
    return studentName.split(' ').map(n => n[0]).join('');
  }

    logout() {
    console.log('Logging out...');
    localStorage.removeItem('authToken'); 
    this.router.navigate(['/login']); 
  }
}

