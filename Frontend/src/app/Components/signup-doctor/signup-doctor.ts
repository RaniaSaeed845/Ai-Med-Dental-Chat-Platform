import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators, FormGroup, ReactiveFormsModule, AbstractControl, ValidatorFn } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { DataService } from '../../services/data.service';

@Component({
  selector: 'app-signup-doctor',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './signup-doctor.html',
  styleUrl: './signup-doctor.css'
})
export class SignupDoctor implements OnInit {
  doctorForm: FormGroup;
  loading = false;
  errorMessage = '';
  showPassword = false;
  showConfirmPassword = false;

  facultyOptions: any[] = [];
  isFacultyOpen = false;
  selectedFaculty: any = null;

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
    this.doctorForm = this.fb.group({
      fullName: ['', Validators.required],
      phoneNumber: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      facultyId: [null, Validators.required],
      password: ['', [
        Validators.required, 
        Validators.minLength(6),
        SignupDoctor.hasUpperCase(),
        SignupDoctor.hasNonAlphanumeric()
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
    this.doctorForm.get('facultyId')?.setValue(option.value);
    this.doctorForm.get('facultyId')?.markAsTouched();
    this.isFacultyOpen = false;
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
    const password = this.doctorForm.get('password')?.value;
    const confirmPassword = this.doctorForm.get('confirmPassword')?.value;
    return password === confirmPassword;
  }

  async onSubmit() {
    console.log('Doctor Form Submitted:', this.doctorForm.value);

    // Mark all fields as touched to show validation errors
    this.markFormGroupTouched(this.doctorForm);

    // Check if form is invalid or passwords don't match
    if (this.doctorForm.invalid || !this.passwordsMatch()) {
      // Just return without setting errorMessage - inline validation will show the errors
      return;
    }

    const {
      fullName,
      phoneNumber,
      email,
      facultyId,
      password
    } = this.doctorForm.value;

    this.loading = true;
    this.errorMessage = '';

    try {
      // Register doctor in .NET backend
      const doctorData = {
        fullName,
        phoneNumber,
        email,
        facultyId,
        password
      };

      await this.dataService.registerDoctor(doctorData).toPromise();
      console.log('Doctor registered on backend');

      console.log('Doctor registration successful! Navigating to login page...');
      this.router.navigate(['/login']);

    } catch (error: any) {
      console.error("Doctor registration error:", error);
      this.loading = false; // Ensure loading is set to false on error

      if (error?.status === 400 && error?.error?.errors) {
        // Check for specific email already in use error from backend
        const emailErrors = error.error.errors.email || error.error.errors.Email;
        if (emailErrors && emailErrors.includes("Email is already registered.")) {
          this.doctorForm.get("email")?.setErrors({ emailAlreadyRegistered: true });
          this.doctorForm.get("email")?.markAsTouched();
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
    if (error?.error?.message) {
      return error.error.message;
    }
    
    // Handle specific backend validation errors
    if (error?.error?.errors) {
      const errors = error.error.errors;
      if (errors.Email || errors.email) {
        return 'Email validation failed. Please check your email address.';
      }
      if (errors.Password || errors.password) {
        return 'Password validation failed. Please check password requirements.';
      }
      if (errors.FacultyId || errors.facultyId) {
        return 'Faculty selection is required.';
      }
    }
    
    switch (error.status) {
      case 400:
        return 'Invalid registration data. Please check your inputs and try again.';
      case 409:
        return 'This email is already registered. Please use a different email.';
      case 422:
        return 'Validation failed. Please check all required fields.';
      case 500:
        return 'Server error. Please try again later.';
      case 0:
        return 'Network error. Please check your internet connection.';
      default:
        return error.message || 'Registration failed. Please try again.';
    }
  }

  // Additional validation helper methods
  isFieldInvalid(fieldName: string): boolean {
    const field = this.doctorForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }

  getFieldErrorMessage(fieldName: string): string {
    const field = this.doctorForm.get(fieldName);
    if (!field || !field.errors || !field.touched) {
      return '';
    }

    const errors = field.errors;
    
    switch (fieldName) {
      case 'fullName':
        if (errors['required']) return 'Full name is required';
        break;
      case 'phoneNumber':
        if (errors['required']) return 'Phone number is required';
        if (errors['pattern']) return 'Please enter a valid phone number';
        break;
      case 'email':
        if (errors['required']) return 'Email is required';
        if (errors['email']) return 'Please enter a valid email address';
        if (errors['emailAlreadyRegistered']) return 'This email is already registered';
        break;
      case 'facultyId':
        if (errors['required']) return 'Faculty selection is required';
        break;
      case 'password':
        if (errors['required']) return 'Password is required';
        if (errors['minlength']) return 'Password must be at least 6 characters long';
        if (errors['hasUpperCase']) return 'Password must contain at least one uppercase letter';
        if (errors['hasNonAlphanumeric']) return 'Password must contain at least one special character';
        break;
      case 'confirmPassword':
        if (errors['required']) return 'Confirm password is required';
        break;
    }
    
    return 'Invalid input';
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }
}

