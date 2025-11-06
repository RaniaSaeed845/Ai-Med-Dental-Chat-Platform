import { AffectedArea } from "./affected-area";

export interface TreatmentPlanResponse {
  treatmentPlan: AffectedArea[];
  disclaimer: string;
}
