import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UnifiedAnalysisResponse } from '../Interfaces/unified-analysis-response';
import { TreatmentPlanResponse } from '../Interfaces/treatment-plan-response';

@Injectable({
  providedIn: 'root'
})
export class AnalysisService {
  private baseApiUrl = 'https://edubot.runasp.net/api/analysis';
  private analyzeImageUrl = `${this.baseApiUrl}/analyze`;
  private treatmentPlanUrl = `${this.baseApiUrl}/treatment-plan`;

  constructor(private http: HttpClient) { }

  /**
   * تحليل صورة الأشعة للحصول على التشخيصات وكشف الأسنان
   * @param file صورة الأشعة
   * @param confidenceThreshold قيمة الثقة (0 -> 1)
   * @param symptoms أعراض المريض
   * @param medicalHistory التاريخ الطبي
   * @param patientAge عمر المريض
   * @param oralHygieneStatus حالة نظافة الفم
   * @returns استجابة تحتوي على التشخيصات ومعلومات الصورة وكشف الأسنان
   */
  analyzeImage(
    file: File,
    confidenceThreshold: number = 0.03,
    symptoms: string = '',
    medicalHistory: string = '',
    patientAge: number | null = null,
    oralHygieneStatus: string = ''
  ): Observable<Partial<UnifiedAnalysisResponse>> {
    const formData = new FormData();
    formData.append('Image', file);
    formData.append('ConfidenceThreshold', confidenceThreshold.toString());
    formData.append('Symptoms', symptoms);
    formData.append('MedicalHistory', medicalHistory);
    if (patientAge !== null) formData.append('PatientAge', patientAge.toString());
    formData.append('OralHygieneStatus', oralHygieneStatus);

    return this.http.post<Partial<UnifiedAnalysisResponse>>(this.analyzeImageUrl, formData);
  }

  /**
   * الحصول على الخطة العلاجية بناءً على التشخيصات
   * @param predictions التشخيصات الناتجة عن تحليل الصورة
   * @param toothDetections كشف الأسنان
   * @param symptoms أعراض المريض
   * @param medicalHistory التاريخ الطبي
   * @param patientAge عمر المريض
   * @param oralHygieneStatus حالة نظافة الفم
   * @returns الخطة العلاجية مع التنبيه (disclaimer)
   */
  getTreatmentPlan(
    predictions: any[],
    toothDetections: any[],
    symptoms: string = '',
    medicalHistory: string = '',
    patientAge: number | null = null,
    oralHygieneStatus: string = ''
  ): Observable<TreatmentPlanResponse> {
    const payload = {
      predictions,
      toothDetections,
      symptoms,
      medicalHistory,
      patientAge,
      oralHygieneStatus
    };

    return this.http.post<TreatmentPlanResponse>(this.treatmentPlanUrl, payload);
  }

  /**
   * يرفع صورة ويحصل على التحليل الكامل والخطة العلاجية في استدعاء واحد (للتوافق)
   * @param file صورة الأشعة
   * @param confidenceThreshold قيمة الثقة (0 -> 1)
   * @param symptoms أعراض المريض
   * @param medicalHistory التاريخ الطبي
   * @param patientAge عمر المريض
   * @param oralHygieneStatus حالة نظافة الفم
   * @returns استجابة موحدة تحتوي على التشخيصات والخطة العلاجية
   */
  analyzeAndGetPlan(
    file: File,
    confidenceThreshold: number = 0.03,
    symptoms: string = '',
    medicalHistory: string = '',
    patientAge: number | null = null,
    oralHygieneStatus: string = ''
  ): Observable<UnifiedAnalysisResponse> {
    return this.http.post<UnifiedAnalysisResponse>(`${this.baseApiUrl}/analyze-and-plan`, FormData);
  }
}