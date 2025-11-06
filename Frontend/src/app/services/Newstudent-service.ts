import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { StudentCoursesResponse } from '../models/student-courses-response';

@Injectable({
  providedIn: 'root'
})
export class NewStudentService {
  private baseUrl = 'https://edubot.runasp.net';
  token: string;

  constructor(private http: HttpClient) {
    this.token = localStorage.getItem('authToken') || '';
  }

getStudentCourses(): Observable<StudentCoursesResponse> {

  const headers = new HttpHeaders({
    'Authorization': `Bearer ${this.token}`
  });

  return this.http.get<StudentCoursesResponse>(`${this.baseUrl}/api/student/courses`, { headers });
}


updateSelectedCourse(courseId: number) {

  const headers = new HttpHeaders({
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${this.token}`
  });

  return this.http.post(`${this.baseUrl}/api/student/select-course`, { courseId }, { headers });
}



}
