// import { HttpClient } from "@angular/common/http";
// import { Injectable } from "@angular/core";
// import { Observable } from "rxjs";
// import { TreatmentPlanResponse } from "../Interfaces/treatment-plan-response";

// @Injectable({ providedIn: 'root' })
// export class TreatmentService {
//   private base = 'https://localhost:7230/api/Treatment';
//   constructor(private http: HttpClient) {}

//   generatePlan(input: {
//     patientAgeGroup?: string;
//     notes?: string;
//     predictions: Array<{ id: number; class: string; confidence: number; }>;
//   }): Observable<TreatmentPlanResponse> {
//     const payload = {
//       patientAgeGroup: input.patientAgeGroup ?? 'adult',
//       notes: input.notes ?? '',
//       predictions: input.predictions.map(p => ({
//         id:Number(p.id), 
//         class: p.class,      
//         confidence: p.confidence
//       }))
//     };
//     return this.http.post<TreatmentPlanResponse>(`${this.base}/plan`, payload);
//   }
// }