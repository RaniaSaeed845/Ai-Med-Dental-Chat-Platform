// import { Component, OnInit } from '@angular/core';
// import { FormBuilder, Validators, FormGroup, ReactiveFormsModule, AbstractControl, ValidatorFn } from '@angular/forms';
// import { CommonModule } from '@angular/common';
// import { Router, RouterLink } from '@angular/router';

// import { DataService } from '../../services/data.service';

// @Component({
//   selector: 'app-signup',
//   standalone: true,
//   imports: [CommonModule, ReactiveFormsModule, RouterLink],
//   templateUrl: './signup.html',
//   styleUrl: './signup.css'
// })
// export class Signup implements OnInit {
//   signupForm: FormGroup;
//   loading = false;
//   errorMessage = '';
//   showPassword = false;
//   showConfirmPassword = false;

//   facultyOptions: any[] = [];
//   academicYearOptions: any[] = [];
//   termOptions: any[] = [];

//   isFacultyOpen = false;
//   isYearOpen = false;
//   isTermOpen = false;

//   selectedFaculty: any = null;
//   selectedYear: any = null;
//   selectedTerm: any = null;

//   // Custom validator for uppercase characters
//   static hasUpperCase(): ValidatorFn {
//     return (control: AbstractControl): { [key: string]: any } | null => {
//       const value = control.value;
//       if (!value) {
//         return null;
//       }
//       const hasUpperCase = /[A-Z]/.test(value);
//       return hasUpperCase ? null : { hasUpperCase: { value: control.value } };
//     };
//   }

//   // Custom validator for non-alphanumeric characters
//   static hasNonAlphanumeric(): ValidatorFn {
//     return (control: AbstractControl): { [key: string]: any } | null => {
//       const value = control.value;
//       if (!value) {
//         return null;
//       }
//       const hasNonAlphanumeric = /[^a-zA-Z0-9]/.test(value);
//       return hasNonAlphanumeric ? null : { hasNonAlphanumeric: { value: control.value } };
//     };
//   }

//   constructor(
//     private fb: FormBuilder,
//     private router: Router,
//     private dataService: DataService
//   ) {
//     this.signupForm = this.fb.group({
//       fullName: ['', Validators.required],
//       phone: ['', Validators.required],
//       universityEmail: ['', [Validators.required, Validators.email]],
//       faculty: [null, Validators.required],
//       academicYear: [null, Validators.required],
//       term: [null, Validators.required],
//       password: ['', [
//         Validators.required, 
//         Validators.minLength(6),
//         Signup.hasUpperCase(),
//         Signup.hasNonAlphanumeric()
//       ]],
//       confirmPassword: ['', Validators.required],
//     });
//   }

//   ngOnInit() {
//     this.loadFaculties();
//   }

//   loadFaculties() {
//     this.dataService.getFaculties().subscribe({
//       next: (faculties) => {
//         this.facultyOptions = faculties.map((f: any) => ({
//           label: f.name,
//           value: f.id
//         }));
//       },
//       error: () => this.errorMessage = 'Failed to load faculties'
//     });
//   }

//   selectFaculty(option: any) {
//     this.selectedFaculty = option;
//     this.signupForm.get('faculty')?.setValue(option.value);
//     this.signupForm.get('faculty')?.markAsTouched();
//     this.isFacultyOpen = false;

//     this.academicYearOptions = [];
//     this.termOptions = [];
//     this.signupForm.get('academicYear')?.reset();
//     this.signupForm.get('term')?.reset();
//     this.selectedYear = null;
//     this.selectedTerm = null;

//     this.dataService.getAcademicYears(option.value).subscribe({
//       next: (years) => {
//         this.academicYearOptions = years.map((y: any) => ({
//           label: y.name,
//           value: y.id
//         }));
//       },
//       error: () => this.errorMessage = 'Failed to load academic years'
//     });
//   }

//   selectAcademicYear(option: any) {
//     this.selectedYear = option;
//     this.signupForm.get('academicYear')?.setValue(option.value);
//     this.signupForm.get('academicYear')?.markAsTouched();
//     this.isYearOpen = false;

//     this.termOptions = [];
//     this.signupForm.get('term')?.reset();
//     this.selectedTerm = null;

//     this.dataService.getSemesters(option.value).subscribe({
//       next: (terms) => {
//         this.termOptions = terms.map((t: any) => ({
//           label: t.name,
//           value: t.id
//         }));
//       },
//       error: () => this.errorMessage = 'Failed to load terms'
//     });
//   }

//   selectTerm(option: any) {
//     this.selectedTerm = option;
//     this.signupForm.get('term')?.setValue(option.value);
//     this.signupForm.get('term')?.markAsTouched();
//     this.isTermOpen = false;
//   }

//   // Method to mark all form controls as touched to trigger validation display
//   private markFormGroupTouched(formGroup: FormGroup) {
//     Object.keys(formGroup.controls).forEach(field => {
//       const control = formGroup.get(field);
//       control?.markAsTouched({ onlySelf: true });
//     });
//   }

//   // Method to check if passwords match
//   passwordsMatch(): boolean {
//     const password = this.signupForm.get('password')?.value;
//     const confirmPassword = this.signupForm.get('confirmPassword')?.value;
//     return password === confirmPassword;
//   }

//  async onSubmit() {
//   console.log('Form Submitted:', this.signupForm.value);

//   // Mark all fields as touched to show validation errors
//   this.markFormGroupTouched(this.signupForm);

//   // Check if form is invalid or passwords don't match
//   if (this.signupForm.invalid || !this.passwordsMatch()) {
//     // Just return without setting errorMessage - inline validation will show the errors
//     return;
//   }

//   const {
//     fullName,
//     phone,
//     universityEmail,
//     faculty,
//     academicYear,
//     term,
//     password,
//     confirmPassword
//   } = this.signupForm.value;

//   this.loading = true;
//   this.errorMessage = '';

//   try {
//     // 2. Register user in .NET backend
//     const studentData = {
//       fullName,
//       phoneNumber: phone,
//       email: universityEmail,
//       facultyId: faculty,
//       academicYearId: academicYear,
//       semesterId: term,
//       password,
//       confirmPassword
//     };

//     await this.dataService.registerStudent(studentData).toPromise();
//     console.log('Registered on backend');

    
//     console.log('Registration successful! Navigating to chat page...');
//     this.router.navigate(['/login']);

//   } catch (error: any) {
//     console.error('Registration error:', error);
//     // Only show server-side errors, not form validation errors
//     if (error?.status === 400 && error?.error?.errors) {
//       // You can handle server errors here if needed, but not display them in the general error message
//       console.error('Server validation errors:', error.error.errors);
//     } else {
//       // Handle other server errors
//       console.error('Server error:', this.getErrorMessage(error));
//     }
//   } finally {
//     this.loading = false;
//   }
// }


//   private getErrorMessage(error: any): string {
//     switch (error.code) {
//       case 'auth/email-already-in-use':
//         return 'This email is already registered.';
//       case 'auth/weak-password':
//         return 'Password is too weak.';
//       case 'auth/invalid-email':
//         return 'Enter a valid email.';
//       default:
//         return error.message || 'Signup failed.';
//     }
//   }

//   togglePasswordVisibility() {
//     this.showPassword = !this.showPassword;
//   }

//   toggleConfirmPasswordVisibility() {
//     this.showConfirmPassword = !this.showConfirmPassword;
//   }
// }

import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators, FormGroup, ReactiveFormsModule, AbstractControl, ValidatorFn } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { DataService } from '../../services/data.service';

@Component({
  selector: 'app-signup',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './signup.html',
  styleUrl: './signup.css'
})
export class Signup implements OnInit {
  signupForm: FormGroup;
  loading = false;
  errorMessage = '';
  showPassword = false;
  showConfirmPassword = false;

  facultyOptions: any[] = [];
  academicYearOptions: any[] = [];
  termOptions: any[] = [];

  isFacultyOpen = false;
  isYearOpen = false;
  isTermOpen = false;

  selectedFaculty: any = null;
  selectedYear: any = null;
  selectedTerm: any = null;

  // Custom validator for uppercase characters
  static hasUpperCase(): ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
      const value = control.value;
      if (!value) {
        return null;
      }
      const hasUpperCase = /[A-Z]/.test(value);
      return hasUpperCase ? null : { hasUpperCase: { value: control.value } };
    };
  }

  // Custom validator for non-alphanumeric characters
  static hasNonAlphanumeric(): ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
      const value = control.value;
      if (!value) {
        return null;
      }
      const hasNonAlphanumeric = /[^a-zA-Z0-9]/.test(value);
      return hasNonAlphanumeric ? null : { hasNonAlphanumeric: { value: control.value } };
    };
  }

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private dataService: DataService
  ) {
    this.signupForm = this.fb.group({
      fullName: ['', Validators.required],
      phone: ['', Validators.required],
      universityEmail: ['', [Validators.required, Validators.email]],
      faculty: [null, Validators.required],
      academicYear: [null, Validators.required],
      term: [null, Validators.required],
      password: ['', [
        Validators.required, 
        Validators.minLength(6),
        Signup.hasUpperCase(),
        Signup.hasNonAlphanumeric()
      ]],
      confirmPassword: ['', Validators.required],
    });
  }

  ngOnInit() {
    this.loadFaculties();
  }

  loadFaculties() {
    this.dataService.getFaculties().subscribe({
      next: (faculties) => {
        this.facultyOptions = faculties.map((f: any) => ({
          label: f.name,
          value: f.id
        }));
      },
      error: () => this.errorMessage = 'Failed to load faculties'
    });
  }

  selectFaculty(option: any) {
    this.selectedFaculty = option;
    this.signupForm.get('faculty')?.setValue(option.value);
    this.signupForm.get('faculty')?.markAsTouched();
    this.isFacultyOpen = false;

    this.academicYearOptions = [];
    this.termOptions = [];
    this.signupForm.get('academicYear')?.reset();
    this.signupForm.get('term')?.reset();
    this.selectedYear = null;
    this.selectedTerm = null;

    this.dataService.getAcademicYears(option.value).subscribe({
      next: (years) => {
        this.academicYearOptions = years.map((y: any) => ({
          label: y.name,
          value: y.id
        }));
      },
      error: () => this.errorMessage = 'Failed to load academic years'
    });
  }

  selectAcademicYear(option: any) {
    this.selectedYear = option;
    this.signupForm.get('academicYear')?.setValue(option.value);
    this.signupForm.get('academicYear')?.markAsTouched();
    this.isYearOpen = false;

    this.termOptions = [];
    this.signupForm.get('term')?.reset();
    this.selectedTerm = null;

    this.dataService.getSemesters(option.value).subscribe({
      next: (terms) => {
        this.termOptions = terms.map((t: any) => ({
          label: t.name,
          value: t.id
        }));
      },
      error: () => this.errorMessage = 'Failed to load terms'
    });
  }

  selectTerm(option: any) {
    this.selectedTerm = option;
    this.signupForm.get('term')?.setValue(option.value);
    this.signupForm.get('term')?.markAsTouched();
    this.isTermOpen = false;
  }

  // Method to mark all form controls as touched to trigger validation display
  private markFormGroupTouched(formGroup: FormGroup) {
    Object.keys(formGroup.controls).forEach(field => {
      const control = formGroup.get(field);
      control?.markAsTouched({ onlySelf: true });
    });
  }

  // Method to check if passwords match
  passwordsMatch(): boolean {
    const password = this.signupForm.get('password')?.value;
    const confirmPassword = this.signupForm.get('confirmPassword')?.value;
    return password === confirmPassword;
  }

 async onSubmit() {
  console.log('Form Submitted:', this.signupForm.value);

  // Mark all fields as touched to show validation errors
  this.markFormGroupTouched(this.signupForm);

  // Check if form is invalid or passwords don't match
  if (this.signupForm.invalid || !this.passwordsMatch()) {
    // Just return without setting errorMessage - inline validation will show the errors
    return;
  }

  const {
    fullName,
    phone,
    universityEmail,
    faculty,
    academicYear,
    term,
    password,
    confirmPassword
  } = this.signupForm.value;

  this.loading = true;
  this.errorMessage = '';

  try {
    // 2. Register user in .NET backend
    const studentData = {
      fullName,
      phoneNumber: phone,
      email: universityEmail,
      facultyId: faculty,
      academicYearId: academicYear,
      semesterId: term,
      password,
      confirmPassword
    };

    await this.dataService.registerStudent(studentData).toPromise();
    console.log('Registered on backend');

    
    console.log('Registration successful! Navigating to Login page...');
    this.router.navigate(['/login']);

  } catch (error: any) {
    console.error("Registration error:", error);
    this.loading = false; // Ensure loading is set to false on error

    if (error?.status === 400 && error?.error?.errors) {
      // Check for specific email already in use error from backend
      const emailErrors = error.error.errors.email || error.error.errors.Email;
      if (emailErrors && emailErrors.includes("Email is already registered.")) {
        this.signupForm.get("universityEmail")?.setErrors({ emailAlreadyRegistered: true });
        this.signupForm.get("universityEmail")?.markAsTouched();
      } else {
        // Handle other server validation errors by logging them
        console.error("Server validation errors:", error.error.errors);
      }
    } else {
      // Handle other server errors (e.g., network issues, 500 errors)
      this.errorMessage = this.getErrorMessage(error); // Re-enable general error message for non-validation errors
    }
  } finally {
    this.loading = false;
  }
}


  private getErrorMessage(error: any): string {
    switch (error.code) {
      case 'auth/email-already-in-use':
        return 'This email is already registered.';
      case 'auth/weak-password':
        return 'Password is too weak.';
      case 'auth/invalid-email':
        return 'Enter a valid email.';
      default:
        return error.message || 'Signup failed.';
    }
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }
}



