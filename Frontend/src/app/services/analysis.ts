// import { Injectable } from '@angular/core';
// import { HttpClient } from '@angular/common/http';
// import { Observable } from 'rxjs';

// @Injectable({
//   providedIn: 'root'
// })
// export class AnalysisService {

//   private apiUrl = 'https://localhost:7230/api/analysis/analyze-and-plan';

//   constructor(private http: HttpClient) { }

//   /**
//    * يرفع صورة الأشعة مع بارامترات اختيارية
//    * @param file صورة الأشعة
//    * @param confidenceThreshold قيمة الثقة (0 → 1)
//    */
//   analyzeImage(file: File, confidenceThreshold: number = 0.24): Observable<any> {
//     const formData = new FormData();
//     formData.append('Image', file);

//     // ✅ لازم الاسم هنا يطابق الباك اند parameter
//     formData.append('ConfidenceThreshold', confidenceThreshold.toString());

//     return this.http.post<any>(this.apiUrl, formData);
//   }
// }
