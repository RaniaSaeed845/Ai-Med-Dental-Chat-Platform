export interface TreatmentItem {
  predictionId: number;
  diagnosis: string;
  plan: string;
  steps?: string[];
  priority: 'low' | 'normal' | 'high';
}