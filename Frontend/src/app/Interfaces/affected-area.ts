import { FindingDetail } from "./finding-detail";

export interface AffectedArea {
  AreaDescription: string;
  Findings: FindingDetail[];
  Assessment: string;
  Severity: string;
  TreatmentOptions: { Treatment: string; Pros: string; Cons: string }[];
  Priority: 'high' | 'medium' | 'low';
  FollowUp: string;
  Explanation: string;
  ToothId: number;
}