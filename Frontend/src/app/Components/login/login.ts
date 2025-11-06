import { Component } from '@angular/core';
import { FormBuilder, Validators, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { DataService } from '../../services/data.service'; 
import { jwtDecode } from 'jwt-decode';

interface JwtPayload {
  role: string;
  [key: string]: any;
}

@Component({
  selector: 'app-login',
  standalone: true, 
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  loginForm: FormGroup;
  loading = false;
  showPassword = false;
  errorMessage = ''; 

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private dataService: DataService 
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  // Method to mark all form controls as touched to trigger validation display
  private markFormGroupTouched(formGroup: FormGroup) {
    Object.keys(formGroup.controls).forEach(field => {
      const control = formGroup.get(field);
      control?.markAsTouched({ onlySelf: true });
    });
  }

  async onLogin(): Promise<void> {
    this.markFormGroupTouched(this.loginForm);

    if (this.loginForm.invalid) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    const { email, password } = this.loginForm.value;

    try {
      const response = await this.dataService.login({ email, password }).toPromise();
      console.log('Login successful:', response);

      // Store the token
      localStorage.setItem('authToken', response.token);

      // Decode token to get role
      const decoded = jwtDecode<JwtPayload>(response.token);
      const role = decoded.role;

      console.log('Decoded role:', role);

      // Navigate based on role
      if (role === 'STUDENT') {
       this.router.navigate(['/CourseSelection']);
      } 
      else if (role === 'DOCTOR') {
       this.router.navigate(['/DoctorCourseSelection']);
       } 
      else if (role === 'ADMIN') {
       this.router.navigate(['/dashboard']); 
       } 
       else {
       this.router.navigate(['/unauthorized']);
       }

    } catch (error: any) {
      console.error('Login failed:', error);

      if (error?.error?.message) {
        this.errorMessage = error.error.message;
      } else if (error.code) {
        switch (error.code) {
          case 'auth/user-not-found':
          case 'auth/wrong-password':
          case 'auth/invalid-credential':
            this.errorMessage = 'Invalid email or password. Please try again.';
            break;
          case 'auth/too-many-requests':
            this.errorMessage = 'Too many login attempts. Please try again later.';
            break;
          default:
            this.errorMessage = 'An unexpected error occurred. Please try again.';
            break;
        }
      } else {
        this.errorMessage = 'An unexpected error occurred. Please try again.';
      }

    } finally {
      this.loading = false;
    }
  }
}
