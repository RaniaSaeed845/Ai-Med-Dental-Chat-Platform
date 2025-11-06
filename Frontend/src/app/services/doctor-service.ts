import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, forkJoin, Observable, retry, throwError } from 'rxjs';
import { DoctorProfile } from '../models/doctor-profile';
import { Course } from '../models/course';
import { SelectCourseResponse } from '../models/select-course-response';
import { DoctorCoursesResponse } from '../models/doctor-courses-response';
import { UpdateDoctorStatusRequest } from '../models/update-doctor-status-request';

@Injectable({
  providedIn: 'root'
})
export class DoctorService {
private readonly API_BASE = 'https://edubot.runasp.net/api';
private readonly apiUrl = `https://edubot.runasp.net/api/doctor`;
  
  constructor(private http: HttpClient) {}
  
  getDoctorProfile(): Observable<DoctorProfile> {
    return this.http.get<DoctorProfile>(`${this.API_BASE}/Doctor/profile`);
  }
  
  getAvailableCourses(): Observable<Course[]> {
    return this.http.get<Course[]>(`${this.API_BASE}/Doctor/available-courses`);
  }
  
  getDoctorData(): Observable<DoctorCoursesResponse> {
    return forkJoin({
      doctorProfile: this.getDoctorProfile(),
      courses: this.getAvailableCourses()
    });
  }
  
  selectCourse(courseId: number): Observable<SelectCourseResponse> {
    return this.http.post<SelectCourseResponse>(`${this.API_BASE}/Doctor/select-course`, courseId);
  }

  getAllDoctors(): Observable<DoctorProfile[]> {
    return this.http.get<DoctorProfile[]>(this.apiUrl).pipe(
      retry(2),
      catchError(this.handleError)
    );
  }

  /**
   * Get a specific doctor by ID
   * @param id Doctor ID
   * @returns Observable<Doctor>
   */
  getDoctorById(id: number): Observable<DoctorProfile> {
    return this.http.get<DoctorProfile>(`${this.apiUrl}/${id}`).pipe(
      retry(2),
      catchError(this.handleError)
    );
  }

  /**
   * Search doctors by name
   * @param name Search query
   * @returns Observable<Doctor[]>
   */
  searchDoctorsByName(name: string): Observable<DoctorProfile[]> {
    const params = new HttpParams().set('name', name);
    
    return this.http.get<DoctorProfile[]>(`${this.apiUrl}/search`, { params }).pipe(
      retry(2),
      catchError(this.handleError)
    );
  }

  /**
   * Update doctor status (active/inactive)
   * @param id Doctor ID
   * @param isActive New status
   * @returns Observable<void>
   */
  updateDoctorStatus(id: number, isActive: boolean): Observable<void> {
    const request: UpdateDoctorStatusRequest = { isActive };
    
    return this.http.put<void>(`${this.apiUrl}/${id}/status`, request).pipe(
      retry(1),
      catchError(this.handleError)
    );
  }

  /**
   * Delete a doctor
   * @param id Doctor ID
   * @returns Observable<void>
   */
  deleteDoctor(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      retry(1),
      catchError(this.handleError)
    );
  }

  /**
   * Create a new doctor (bonus method for future use)
   * @param doctor Doctor data
   * @returns Observable<Doctor>
   */
  createDoctor(doctor: Omit<DoctorProfile, 'id' | 'createdAt' | 'updatedAt'>): Observable<DoctorProfile> {
    return this.http.post<DoctorProfile>(this.apiUrl, doctor).pipe(
      retry(1),
      catchError(this.handleError)
    );
  }

  /**
   * Update doctor information (bonus method for future use)
   * @param id Doctor ID
   * @param doctor Updated doctor data
   * @returns Observable<Doctor>
   */
  updateDoctor(id: number, doctor: Partial<DoctorProfile>): Observable<DoctorProfile> {
    return this.http.put<DoctorProfile>(`${this.apiUrl}/${id}`, doctor).pipe(
      retry(1),
      catchError(this.handleError)
    );
  }

  /**
   * Get doctors statistics
   * @returns Observable<DoctorStats>
   */
  getDoctorStats(): Observable<{
    total: number;
    active: number;
    inactive: number;
    monthly: number;
  }> {
    return this.http.get<{
      total: number;
      active: number;
      inactive: number;
      monthly: number;
    }>(`${this.apiUrl}/stats`).pipe(
      retry(2),
      catchError(this.handleError)
    );
  }

  /**
   * Bulk operations for multiple doctors
   * @param doctorIds Array of doctor IDs
   * @param operation Operation to perform ('activate', 'deactivate', 'delete')
   * @returns Observable<void>
   */
  bulkOperation(doctorIds: number[], operation: 'activate' | 'deactivate' | 'delete'): Observable<void> {
    const payload = {
      doctorIds,
      operation
    };

    return this.http.post<void>(`${this.apiUrl}/bulk`, payload).pipe(
      retry(1),
      catchError(this.handleError)
    );
  }

  /**
   * Export doctors data
   * @param format Export format ('json', 'csv', 'excel')
   * @returns Observable<Blob>
   */
  exportDoctors(format: 'json' | 'csv' | 'excel' = 'json'): Observable<Blob> {
    const params = new HttpParams().set('format', format);
    
    return this.http.get(`${this.apiUrl}/export`, { 
      params, 
      responseType: 'blob' 
    }).pipe(
      retry(1),
      catchError(this.handleError)
    );
  }

  /**
   * Handle HTTP errors
   * @param error HTTP error response
   * @returns Observable never
   */
  private handleError(error: any): Observable<never> {
    let errorMessage = 'An unknown error occurred';
    
    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = `Client Error: ${error.error.message}`;
    } else {
      // Server-side error
      switch (error.status) {
        case 400:
          errorMessage = 'Bad Request: Please check your input';
          break;
        case 401:
          errorMessage = 'Unauthorized: Please log in again';
          break;
        case 403:
          errorMessage = 'Forbidden: You do not have permission to perform this action';
          break;
        case 404:
          errorMessage = 'Not Found: The requested resource was not found';
          break;
        case 409:
          errorMessage = 'Conflict: The resource already exists or conflicts with current state';
          break;
        case 422:
          errorMessage = 'Validation Error: Please check your input data';
          break;
        case 429:
          errorMessage = 'Too Many Requests: Please wait before trying again';
          break;
        case 500:
          errorMessage = 'Internal Server Error: Please try again later';
          break;
        case 503:
          errorMessage = 'Service Unavailable: The server is temporarily unavailable';
          break;
        default:
          errorMessage = `Server Error: ${error.status} - ${error.statusText}`;
      }
      
      // If server provides a custom error message, use it
      if (error.error && error.error.message) {
        errorMessage = error.error.message;
      }
    }
    
    console.error('Doctor Service Error:', {
      message: errorMessage,
      error: error,
      timestamp: new Date().toISOString()
    });
    
    return throwError(() => new Error(errorMessage));
  }
  
}
