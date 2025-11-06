import { Component } from '@angular/core';
import { OnInit } from '@angular/core';
import { DataService, Semester,AcademicYear } from '../../services/data.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-admin-semesters',
  imports: [FormsModule, CommonModule],
  templateUrl: './admin-semesters.html',
  styleUrl: './admin-semesters.css'
})
export class AdminSemesters implements OnInit {
semesters: Semester[] = [];
  isLoading = true;
  errorMessage = '';

  academicYears: AcademicYear[] = [];
  isFormVisible = false;
  newSemesterName = '';
  newSemesterAcademicYearId: number | null = null; //

  editingSemesterId: number | null = null;
  editingSemesterName = '';

  constructor(private dataService: DataService) { }

  ngOnInit(): void {
    this.loadSemesters();
    this.loadAcademicYears();
  }

  loadSemesters(): void {
    this.isLoading = true;
    this.errorMessage = '';

    // Call the service method to get semesters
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

  deleteSemester(id: number): void {
  
    if (confirm('Are you sure you want to delete this semester?')) {
      this.dataService.deleteSemester(id).subscribe({
        next: () => {
          console.log('Semester deleted successfully');
         
          this.loadSemesters(); 
        },
        error: (err) => {
          this.errorMessage = 'Failed to delete semester.';
          console.error(err);
        }
      });
    }
  }
toggleAddForm(): void {
    this.isFormVisible = !this.isFormVisible;
  
    this.newSemesterName = '';
    this.newSemesterAcademicYearId = null;
  }

  onAddSubmit(): void {
    if (!this.newSemesterName || !this.newSemesterAcademicYearId) {
      alert('Please fill all fields.');
      return;
    }

    const data = {
      name: this.newSemesterName,
      academicYearId: this.newSemesterAcademicYearId
    };

    this.dataService.createSemester(data).subscribe({
      next: () => {
        console.log('Semester added successfully');
        this.loadSemesters(); 
        this.toggleAddForm(); 
      },
      error: (err) => {
        this.errorMessage = 'Failed to add semester.';
        console.error(err);
      }
    });
  }
  

  startEdit(semester: Semester): void {
    this.editingSemesterId = semester.id;
    this.editingSemesterName = semester.name;
  }

  cancelEdit(): void {
    this.editingSemesterId = null;
    this.editingSemesterName = '';
  }

  onEditSubmit(id: number): void {
    if (!this.editingSemesterName) {
      alert('Name cannot be empty.');
      return;
    }
    this.dataService.updateSemester(id, { name: this.editingSemesterName }).subscribe({
      next: () => {
        this.loadSemesters();
        this.cancelEdit();
      },
      error: (err) => {
        this.errorMessage = 'Failed to update semester.';
        console.error(err);
      }
    });
  }

  loadAcademicYears(): void {
    this.dataService.getAcademicYearsForAdmin().subscribe(data => {
      this.academicYears = data;
    });
  }

  getYearName(yearId: number): string {
    const year = this.academicYears.find(y => y.id === yearId);
    return year ? year.name : 'Loading...';
  }
}
