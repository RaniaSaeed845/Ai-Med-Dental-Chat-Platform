import { ToothDto } from "./tooth-dto";
import { TreatmentPlanResponse } from "./treatment-plan-response";

export interface UnifiedAnalysisResponse {
  predictions?: any[];
  toothDetections?: ToothDto[];
  originalImageInfo?: { width: number; height: number };
  treatmentPlan?: TreatmentPlanResponse;
}
