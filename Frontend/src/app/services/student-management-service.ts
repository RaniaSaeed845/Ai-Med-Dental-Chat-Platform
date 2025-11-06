import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, Observable, throwError } from 'rxjs';
import { Student, UpdateStudentStatusRequest } from '../models/student.interface';
import { ApiError } from '../models/api-error';

@Injectable({
  providedIn: 'root'
})
export class StudentManagementService {
  private readonly baseUrl = 'https://edubot.runasp.net/api/studentmanagement';

  constructor(private http: HttpClient) {}

  getStudents(): Observable<Student[]> {
    return this.http.get<Student[]>(this.baseUrl).pipe(
      catchError(this.handleError)
    );
  }

  getStudentById(id: number): Observable<Student> {
    return this.http.get<Student>(`${this.baseUrl}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  searchStudentsByName(name: string): Observable<Student[]> {
    const params = new HttpParams().set('name', name);
    return this.http.get<Student[]>(`${this.baseUrl}/search`, { params }).pipe(
      catchError(this.handleError)
    );
  }

  deleteStudent(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  updateStudentStatus(studentId: number, isActive: boolean): Observable<void> {
    const request: UpdateStudentStatusRequest = { isActive };
    return this.http.put<void>(`${this.baseUrl}/${studentId}/status`, request).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let apiError: ApiError = {
      message: 'An unknown error occurred',
      statusCode: error.status || 500
    };

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      apiError.message = error.error.message;
    } else {
      // Server-side error
      apiError.message = error.error?.message || error.message || 'Server error occurred';
      apiError.statusCode = error.status;
    }

    return throwError(() => apiError);
  }
}
