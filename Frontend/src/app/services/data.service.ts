import { Injectable } from '@angular/core';
import { HttpClient ,HttpHeaders} from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth-service';
//---1
export interface Semester {
  id: number;
  name: string;
  academicYearId: number;
 
}

export interface AcademicYear {
  id: number;
  name: string;
}


@Injectable({ providedIn: 'root' })
export class DataService {
  private baseUrl = 'https://edubot.runasp.net/api'; 
//2--add authService to the constructor
  constructor(private http: HttpClient , private authService: AuthService) {}

    getFaculties(): Observable<any[]> {
        return this.http.get<any[]>(`${this.baseUrl}/GeneralData/faculties`);
    }

    getAcademicYears(facultyId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/GeneralData/academic-years/${facultyId}`);
    }

    getSemesters(academicYearId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/GeneralData/semesters/${academicYearId}`);
    }

    registerStudent(studentData: any) {

    return this.http.post(`${this.baseUrl}/Auth/register-student`, studentData);
    }
     login(credentials: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/Auth/login`, credentials );

    }
    
    registerDoctor(doctorData: any): Observable<any> {
  const url = `https://edubot.runasp.net/api/Auth/register-doctor`;
  return this.http.post(url, doctorData);
}
// 3---
getSemestersForAdmin(): Observable<Semester[]> {
    const token = this.authService.getToken();
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });

  
    return this.http.get<Semester[]>(`${this.baseUrl}/Semesters`, { headers } );
  }
//4--add method to delete semester
   deleteSemester(id: number): Observable<any> {
    const token = this.authService.getToken();
    const headers = new HttpHeaders({ 'Authorization': `Bearer ${token}` });
    return this.http.delete(`${this.baseUrl}/Semesters/${id}`, { headers } );
  }
//5--add method to create semester
createSemester(data: { name: string, academicYearId: number }): Observable<any> {
    const token = this.authService.getToken();
    const headers = new HttpHeaders({ 'Authorization': `Bearer ${token}` });
    
    return this.http.post(`${this.baseUrl}/Semesters/academic-year/${data.academicYearId}`, { name: data.name }, { headers } );
  }
//6--add method to update semester
  updateSemester(id: number, data: { name: string }): Observable<any> {
    const token = this.authService.getToken();
    const headers = new HttpHeaders({ 'Authorization': `Bearer ${token}` });
    return this.http.put(`${this.baseUrl}/Semesters/${id}`, data, { headers } );
  }
//7--add method to get academic years for admin
  getAcademicYearsForAdmin(): Observable<AcademicYear[]> {
    const token = this.authService.getToken();
    const headers = new HttpHeaders({ 'Authorization': `Bearer ${token}` });
    return this.http.get<AcademicYear[]>(`${this.baseUrl}/AcademicYears`, { headers } );
  }
}