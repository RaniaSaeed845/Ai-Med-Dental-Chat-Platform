
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth-service'; // adjust path

export interface AcademicYear {
  id: number;
  name: string;
  facultyId: number;
  facultyName: string;
  createdAt: string;
  updatedAt?: string;
  semestersCount: number;
}

export interface AcademicYearCreate {
  name: string;
}

export interface AcademicYearUpdate {
  name: string;
}

@Injectable({
  providedIn: 'root'
})
export class AcademicYearService {
  private apiUrl = 'https://edubot.runasp.net/api/AcademicYears';

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getAuthHeaders(): HttpHeaders {
    const token = this.authService.getToken();
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  getAll(): Observable<AcademicYear[]> {
    return this.http.get<AcademicYear[]>(this.apiUrl, { headers: this.getAuthHeaders() });
  }

  getById(id: number): Observable<AcademicYear> {
    return this.http.get<AcademicYear>(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() });
  }

  create(data: AcademicYearCreate): Observable<AcademicYear> {
    return this.http.post<AcademicYear>(this.apiUrl, data, { headers: this.getAuthHeaders() });
  }

  update(id: number, data: AcademicYearUpdate): Observable<AcademicYear> {
    return this.http.put<AcademicYear>(`${this.apiUrl}/${id}`, data, { headers: this.getAuthHeaders() });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() });
  }
}

