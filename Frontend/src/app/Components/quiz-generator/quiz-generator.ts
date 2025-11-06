import { Component, OnInit } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { HostListener } from '@angular/core';
//istall jspdf and html2canvas
import jsPDF from 'jspdf';
import html2canvas from 'html2canvas';

interface DoctorProfile {
  fullName: string;
  email: string;
}

interface Course {
  id: number;
  name: string;
  // if we need to this data later
  // semester: string;
  // academicYear: string;
}

interface Topic {
  id: number;
  title: string;
}

interface McqQuestion {
  questionText: string;
  options: string[];
  correctAnswer: string;
}

@Component({
  selector: 'app-quiz-generator',
  imports: [ CommonModule, FormsModule],
  templateUrl: './quiz-generator.html',
   styleUrl: './quiz-generator.css'
 })
export class QuizGenerator implements OnInit {

 
   courses: Course[] = [];
  topics: Topic[] = [];
  selectedCourseId: number | null = null;
  selectedTopicId: number | null = null;
  numberOfQuestions: number | null = 5;
  preSelectedCourseId: number | null = null; // Store the pre-selected course ID

  
  loading = false;
  errorMessage: string | null = null;
  generatedQuestions: McqQuestion[] = [];

  copyButtonText = 'Copy Quiz';
  copyButtonState: 'idle' | 'copied' = 'idle';

  printButtonText = 'Print';
  printButtonState: 'idle' | 'printing' = 'idle';

  doctorProfile: DoctorProfile | null = null;
  isProfileMenuOpen = false;

  constructor(
    private http: HttpClient,
    private router: Router,
    private route: ActivatedRoute // Add ActivatedRoute to get query parameters
  ) { }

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

    this.fetchAvailableCourses(); // load courses available to doctor
    this.fetchDoctorProfile(); // load doctor profile
  }

  private getAuthHeaders(): HttpHeaders | null {
    const token = localStorage.getItem('authToken');
    if (!token) {
      this.errorMessage = 'Authentication error. Please log in again.';
      return null;
    }
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  // 1. end point to fetch available courses
  fetchAvailableCourses(): void {
    const headers = this.getAuthHeaders();
    if (!headers) return;

    // Endpoint 
    this.http.get<Course[]>('https://edubot.runasp.net/api/Doctor/available-courses', { headers } )
      .subscribe({
        next: (data) => {
          this.courses = data;
          
          // Auto-select the pre-selected course if it exists in the courses list
          if (this.preSelectedCourseId) {
            const courseExists = this.courses.find(course => course.id === this.preSelectedCourseId);
            if (courseExists) {
              this.selectedCourseId = this.preSelectedCourseId;
              // Automatically load topics for the pre-selected course
              this.fetchTopicsForCourse(this.preSelectedCourseId);
            }
          }
        },
        error: (err) => {
          this.errorMessage = 'Could not load your available courses.';
          console.error('Failed to fetch courses:', err);
        }
      });
  }

  // 2. change event for course selection
  onCourseChange(): void {
    this.topics = []; // delete previous topics
    this.selectedTopicId = null; // reset selected topic
    if (this.selectedCourseId) {
      this.fetchTopicsForCourse(this.selectedCourseId);
    }
  }

  // 3. end point to fetch topics for selected course
  fetchTopicsForCourse(courseId: number): void {
    const headers = this.getAuthHeaders();
    if (!headers) return;

    // Endpoint to fetch topics
    this.http.get<Topic[]>(`https://edubot.runasp.net/api/Doctor/topics/${courseId}`, { headers } )
      .subscribe({
        next: (data) => {
          this.topics = data;
        },
        error: (err) => {
          this.errorMessage = 'Could not load topics for the selected course.';
          console.error('Failed to fetch topics:', err);
        }
      });
  }

  // 4. end point to generate quiz questions
  generateQuiz(): void {
    if (!this.selectedTopicId || !this.numberOfQuestions) {
      this.errorMessage = 'Please select a course, a topic, and enter the number of questions.';
      return;
    }

    this.loading = true;
    this.errorMessage = null;
    this.generatedQuestions = [];

    const headers = this.getAuthHeaders();
    if (!headers) {
      this.loading = false;
      return;
    }

    const requestBody = {
      topicId: this.selectedTopicId,
      numberOfQuestions: this.numberOfQuestions
    };

    this.http.post<McqQuestion[]>('https://edubot.runasp.net/api/Quiz/generate-mcq', requestBody, { headers } )
      .subscribe({
        next: (questions) => {
          console.log(" Questions received from backend:", questions);
          this.generatedQuestions = questions;
          this.loading = false;
          
        },
        error: (err) => {
          this.errorMessage = err.error?.message || 'An unknown error occurred while generating the quiz.';
          this.loading = false;
        }
      });
  }
  
copyQuizToClipboard(): void {
  if (this.generatedQuestions.length === 0) return;

  
  const quizText = this.generatedQuestions.map((q, i) => {
  const optionsText = q.options.map(opt => `- ${opt}`).join('\n');
  
  return `${i + 1}. ${q.questionText}\n${optionsText}\n\nCorrect Answer: ${q.correctAnswer}`;
  }).join('\n\n----------------------------------------\n\n');


  navigator.clipboard.writeText(quizText).then(() => {
  
    this.copyButtonText = 'Copied!';
    this.copyButtonState = 'copied';

    setTimeout(() => {
      this.copyButtonText = 'Copy Quiz';
      this.copyButtonState = 'idle';
    }, 2000);

  }).catch(err => {
    console.error('Failed to copy quiz to clipboard:', err);
  });
}

fetchDoctorProfile(): void {
  const headers = this.getAuthHeaders();
  if (!headers) return;

  this.http.get<DoctorProfile>('https://edubot.runasp.net/api/Doctor/profile', { headers } )
    .subscribe({
      next: (profile) => {
        this.doctorProfile = profile;
      },
      error: (err) => {
        console.error('Failed to fetch doctor profile:', err);
      }
    });
}

toggleProfileMenu(event: MouseEvent): void {
  event.stopPropagation();
  this.isProfileMenuOpen = !this.isProfileMenuOpen;
}

logout(): void {
  localStorage.removeItem('authToken');
  localStorage.removeItem('selectedCourseId'); // Clean up stored course ID
  this.router.navigate(['/login']);
}

@HostListener('document:click', ['$event'])
onDocumentClick(event: MouseEvent): void {
  if (this.isProfileMenuOpen) {
    this.isProfileMenuOpen = false;
  }
}

// Add a back to dashboard method
backToDashboard(): void {
  this.router.navigate(['/DoctorCourseSelection']);
}

//  async printQuizAsPdf(): Promise<void> {
//     const printableContent = document.getElementById('printable-quiz');
//     if (!printableContent) {
//       console.error('Printable content not found!');
//       return;
//     }

//     this.printButtonState = 'printing';
//     this.printButtonText = 'Printing...';

   
//     printableContent.classList.remove('hidden');
//     printableContent.style.position = 'absolute';
//     printableContent.style.left = '-9999px';

//     try {
//         const canvas = await html2canvas(printableContent, { scale: 2 });
//         const imgData = canvas.toDataURL('image/png');
//         const pdf = new jsPDF({
//             orientation: 'p',
//             unit: 'px',
//             format: [canvas.width, canvas.height]
//         });

//         pdf.addImage(imgData, 'PNG', 0, 0, canvas.width, canvas.height);
//         pdf.save('quiz.pdf');
//         this.printButtonText = 'Printed!';

//     } catch (error) {
//         console.error('Error generating PDF:', error);
//         this.errorMessage = 'Failed to generate PDF. Please try again.';
//         this.printButtonText = 'Print'; 
//     } finally {
//         printableContent.classList.add('hidden');
//         printableContent.style.position = '';
//         printableContent.style.left = '';

//         setTimeout(() => {
//             this.printButtonState = 'idle';
//             this.printButtonText = 'Print';
//         }, 2000);
//     }
// }

}