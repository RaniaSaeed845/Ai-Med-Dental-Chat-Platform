import { CommonModule } from '@angular/common';
import { Component, Input, ViewChild, ElementRef, OnChanges, SimpleChanges, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { debounceTime } from 'rxjs/operators';

import { AnalysisService } from '../../services/analysis-service';
import { UnifiedAnalysisResponse } from '../../Interfaces/unified-analysis-response';

@Component({
  selector: 'app-xray-result',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './xray-result.html',
  styleUrls: ['./xray-result.css'],
  providers: [AnalysisService]
})
export class XrayResult implements OnChanges {
  @Input() imageFile: File | null = null;
  @Input() symptoms: string = '';
  @Input() medicalHistory: string = '';
  @Input() patientAge: number | null = null;
  @Input() oralHygieneStatus: string = '';
  imageUrl: string = '';
  predictions: any[] = [];
  originalImageInfo: { width: number; height: number } | null = null;
  treatmentPlan: any[] = [];
  scaledPredictions: any[] = [];
  selectedPrediction: any | null = null;
  toothDetections: any[] = [];
  scaledToothDetections: any[] = [];
  selectedTooth: any | null = null;
  showToothModal: boolean = false;
  selectedToothInfo: any | null = null;
  loadingPredictions: boolean = false;
  loadingTreatmentPlan: boolean = false;
  error: string = '';
  minConfidence: number = 0.03;
  private imageRef!: ElementRef<HTMLImageElement>;
  treatmentDisclaimer: string = '';

  @ViewChild('analyzedImage') set analyzedImageRef(ref: ElementRef<HTMLImageElement>) {
    if (ref) {
      this.imageRef = ref;
      this.imageRef.nativeElement.onload = () => setTimeout(() => this.calculateScaling(), 0);
      if (this.imageRef.nativeElement.complete) {
        setTimeout(() => this.calculateScaling(), 0);
      }
    }
  }

  constructor(
    private analysisService: AnalysisService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['imageFile'] && changes['imageFile'].currentValue) {
      this.startAnalysis();
    }
  }

  startAnalysis(): void {
    if (!this.imageFile) {
      this.error = 'Please upload an X-ray image.';
      this.loadingPredictions = false;
      this.loadingTreatmentPlan = false;
      return;
    }
    if (this.patientAge !== null && (this.patientAge <= 0 || this.patientAge > 120)) {
      this.error = 'Please enter a valid age between 1 and 120.';
      this.loadingPredictions = false;
      this.loadingTreatmentPlan = false;
      return;
    }

    this.loadingPredictions = true;
    this.error = '';
    this.predictions = [];
    this.treatmentPlan = [];
    this.scaledPredictions = [];
    this.toothDetections = [];
    this.scaledToothDetections = [];
    this.treatmentDisclaimer = '';
    this.imageUrl = URL.createObjectURL(this.imageFile);

    this.analysisService.analyzeImage(
      this.imageFile,
      this.minConfidence,
      this.symptoms || 'Not specified',
      this.medicalHistory || 'Not specified',
      this.patientAge,
      this.oralHygieneStatus || 'Not specified'
    ).subscribe({
      next: (res: Partial<UnifiedAnalysisResponse>) => {
        console.log('Image Analysis Response Received:', res);
        this.predictions = res.predictions || [];
        this.originalImageInfo = res.originalImageInfo ?? null; // Convert undefined to null
        this.toothDetections = res.toothDetections || [];
        this.loadingPredictions = false;
        this.calculateScaling();
        this.cdr.detectChanges();

        // استدعاء الخطة العلاجية بعد الحصول على التشخيصات
        this.loadTreatmentPlan();
      },
      error: (err) => {
        const errorMessage = err.status === 400 ? err.error?.message || 'Image is required.' : 'Analysis failed. Check your connection or try again later.';
        this.error = errorMessage;
        this.loadingPredictions = false;
        this.loadingTreatmentPlan = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadTreatmentPlan(): void {
    this.loadingTreatmentPlan = true;
    this.analysisService.getTreatmentPlan(
      this.predictions,
      this.toothDetections,
      this.symptoms || 'Not specified',
      this.medicalHistory || 'Not specified',
      this.patientAge,
      this.oralHygieneStatus || 'Not specified'
    ).subscribe({
      next: (res) => {
        console.log('Treatment Plan Response Received:', res);
        this.treatmentPlan = (res.treatmentPlan || []).map(area => ({
          AreaDescription: area.AreaDescription || 'Not specified',
          Findings: area.Findings || [],
          Assessment: area.Assessment || 'Not specified',
          Severity: area.Severity || 'Unknown',
          TreatmentOptions: this.formatTreatmentOptions(area.TreatmentOptions || []),
          Priority: area.Priority?.toLowerCase() as 'high' | 'medium' | 'low' || 'medium',
          FollowUp: area.FollowUp || 'Not specified',
          Explanation: area.Explanation || 'No explanation provided',
          ToothId: area.ToothId || 0
        }));
        this.treatmentDisclaimer = res.disclaimer || '';
        this.loadingTreatmentPlan = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Failed to load treatment plan. Please try again later.';
        this.loadingTreatmentPlan = false;
        this.cdr.detectChanges();
      }
    });
  }

  formatTreatmentOptions(options: any[]): { treatment: string, pros: string, cons: string }[] {
    if (!options || !Array.isArray(options)) return [];
    return options
      .map(option => {
        if (typeof option === 'string') {
          return { treatment: option, pros: 'Not specified', cons: 'Not specified' };
        }
        if (typeof option === 'object' && option !== null) {
          return {
            treatment: option.Treatment || option.name || option.option || 'Unknown',
            pros: option.Pros || 'Not specified',
            cons: option.Cons || 'Not specified'
          };
        }
        return null;
      })
      .filter((option): option is { treatment: string, pros: string, cons: string } => option !== null);
  }

  get treatmentPlanSorted() {
    if (!this.treatmentPlan) return [];
    const priorityOrder: Record<string, number> = { high: 1, medium: 2, low: 3 };
    return [...this.treatmentPlan].sort((a, b) => (priorityOrder[a.Priority.toLowerCase()] || 99) - (priorityOrder[b.Priority.toLowerCase()] || 99));
  }

  reanalyzeWithNewConfidence(): void {
    if (this.imageFile) {
      this.startAnalysis();
    }
  }

  calculateScaling(): void {
    if (!this.imageRef?.nativeElement || !this.originalImageInfo) {
      this.scaledPredictions = [];
      this.scaledToothDetections = [];
      return;
    }

    const displayedImage = this.imageRef.nativeElement;
    const originalWidth = this.originalImageInfo.width || 1;
    const originalHeight = this.originalImageInfo.height || 1;

    const scaleX = displayedImage.clientWidth / originalWidth;
    const scaleY = displayedImage.clientHeight / originalHeight;

    this.scaledPredictions = this.predictions.map(pred => ({
      ...pred,
      scaledX: (pred.x - pred.width / 2) * scaleX,
      scaledY: (pred.y - pred.height / 2) * scaleY,
      scaledWidth: pred.width * scaleX,
      scaledHeight: pred.height * scaleY,
      lowConfidence: pred.confidence < 0.5 // Add low-confidence flag for styling
    }));

    this.scaledToothDetections = this.toothDetections.map(tooth => ({
      ...tooth,
      scaledX: tooth.x * scaleX,
      scaledY: tooth.y * scaleY,
      scaledWidth: tooth.width * scaleX,
      scaledHeight: tooth.height * scaleY
    }));
  }

  get filteredPredictions(): any[] {
    if (!this.scaledPredictions) return [];
    return this.scaledPredictions.filter(p => p.confidence >= this.minConfidence);
  }

  get sortedFilteredPredictions(): any[] {
    if (!this.scaledPredictions) return [];

    return this.scaledPredictions
      .filter(p => p.confidence >= this.minConfidence)
      .sort((a, b) => {
        const areaA = a.scaledWidth * a.scaledHeight;
        const areaB = b.scaledWidth * b.scaledHeight;

        if (Math.abs(areaA - areaB) > 100) {
          return areaB - areaA;
        }

        return a.confidence - b.confidence;
      });
  }

  getZIndex(pred: any): number {
    const area = pred.scaledWidth * pred.scaledHeight;
    const confidenceBoost = pred.confidence ? pred.confidence * 100 : 0;
    let zIndex = Math.max(100, Math.round((10000 / area) + confidenceBoost));
    return Math.min(zIndex, 9999);
  }

  getBoxSize(pred: any): string {
    const area = pred.scaledWidth * pred.scaledHeight;
    if (area < 500) return 'small';
    if (area < 1500) return 'medium';
    return 'large';
  }

  getPredictionArea(pred: any): number {
    return Math.round(pred.scaledWidth * pred.scaledHeight);
  }

  highlightPrediction(pred: any): void {
    console.log('Highlighting:', pred.class);
  }

  unhighlightPrediction(): void {
    console.log('Unhighlighting');
  }

  getPredictionTrackBy = (_: number, pred: any): string => {
    return `${pred.class}_${pred.scaledX}_${pred.scaledY}_${pred.confidence}`;
  }

  getToothTrackBy = (_: number, tooth: any): string => {
    return `${tooth.toothId}_${tooth.scaledX}_${tooth.scaledY}`;
  }

  private preventEventBubbling(event: MouseEvent): void {
    event.stopPropagation();
    event.preventDefault();
  }

  openToothModal(tooth: any, event: MouseEvent): void {
    this.preventEventBubbling(event);

    setTimeout(() => {
      console.log('Opening modal for tooth:', tooth);

      const relatedArea = this.treatmentPlan?.find(area => area.ToothId === Number(tooth.toothId));

      this.selectedToothInfo = {
        toothId: tooth.toothId || 'Not specified',
        toothName: tooth.toothName || 'Not specified',
        diagnosis: relatedArea?.Findings?.map((f: any) => f.class).join(', ') || 'Not specified',
        confidence: relatedArea?.Findings?.[0]?.confidence || 0,
        area: this.getPredictionArea(tooth),
        position: `X: ${Math.round(tooth.scaledX)}, Y: ${Math.round(tooth.scaledY)}`,
        treatmentOptions: this.formatTreatmentOptions(relatedArea?.TreatmentOptions || []),
        explanation: relatedArea?.Explanation || 'No explanation available',
        severity: relatedArea?.Severity || 'Not specified',
        followUp: relatedArea?.FollowUp || 'Not specified'
      };

      this.showToothModal = true;
      this.selectedTooth = tooth;
      this.selectedPrediction = null;
      this.cdr.detectChanges();
    }, 0);
  }

  selectPrediction(pred: any, event?: MouseEvent): void {
    if (event) {
      this.preventEventBubbling(event);
      this.selectedPrediction = pred;
      this.selectedTooth = null;

      const relatedTooth = this.findRelatedTooth(pred);
      const relatedArea = this.treatmentPlan?.find(area => area.ToothId === Number(relatedTooth?.toothId));

      this.selectedToothInfo = {
        toothId: relatedTooth ? relatedTooth.toothId : 'Not specified',
        toothName: relatedTooth ? relatedTooth.toothName : 'Not specified',
        diagnosis: pred.class,
        confidence: pred.confidence,
        area: this.getPredictionArea(pred),
        position: `X: ${Math.round(pred.scaledX)}, Y: ${Math.round(pred.scaledY)}`,
        treatmentOptions: this.formatTreatmentOptions(relatedArea?.TreatmentOptions || []),
        explanation: relatedArea?.Explanation || 'No explanation available',
        severity: relatedArea?.Severity || 'Not specified',
        followUp: relatedArea?.FollowUp || 'Not specified'
      };

      this.showToothModal = true;
      this.cdr.detectChanges();
    }
  }

  selectTooth(tooth: any, event: MouseEvent): void {
    this.openToothModal(tooth, event);
  }

  deselectPrediction(): void {
    this.selectedPrediction = null;
    this.selectedTooth = null;
    this.showToothModal = false;
    this.selectedToothInfo = null;
    this.cdr.detectChanges();
  }

  deselectTooth(): void {
    this.selectedTooth = null;
    this.showToothModal = false;
    this.selectedToothInfo = null;
    this.cdr.detectChanges();
  }

  isSelected(pred: any): boolean {
    return this.selectedPrediction === pred;
  }

  isToothSelected(tooth: any): boolean {
    return this.selectedTooth === tooth;
  }

  closeToothModal(): void {
    console.log('Closing modal');
    this.showToothModal = false;
    this.selectedToothInfo = null;
    this.selectedPrediction = null;
    this.selectedTooth = null;
    this.cdr.detectChanges();
  }

  private findRelatedTooth(prediction: any): any | null {
    if (!this.scaledToothDetections || this.scaledToothDetections.length === 0) {
      return null;
    }

    let closestTooth = null;
    let minDistance = Infinity;

    const predCenterX = prediction.scaledX + prediction.scaledWidth / 2;
    const predCenterY = prediction.scaledY + prediction.scaledHeight / 2;

    for (const tooth of this.scaledToothDetections) {
      const toothCenterX = tooth.scaledX + tooth.scaledWidth / 2;
      const toothCenterY = tooth.scaledY + tooth.scaledHeight / 2;

      const distance = Math.sqrt(
        Math.pow(predCenterX - toothCenterX, 2) +
        Math.pow(predCenterY - toothCenterY, 2)
      );

      if (distance < minDistance) {
        minDistance = distance;
        closestTooth = tooth;
      }
    }

    return minDistance < 100 ? closestTooth : null;
  }

  private isOverlapping(pred1: any, pred2: any): boolean {
    const rect1 = {
      left: pred1.scaledX,
      right: pred1.scaledX + pred1.scaledWidth,
      top: pred1.scaledY,
      bottom: pred1.scaledY + pred1.scaledHeight
    };

    const rect2 = {
      left: pred2.scaledX,
      right: pred2.scaledX + pred2.scaledWidth,
      top: pred2.scaledY,
      bottom: pred2.scaledY + pred2.scaledHeight
    };

    return !(rect1.right < rect2.left ||
      rect2.right < rect1.left ||
      rect1.bottom < rect2.top ||
      rect2.bottom < rect1.top);
  }

  private classColorMap: Record<string, { box: string; label: string }> = {
    "bone loss": { box: "border-2 border-orange-500 bg-orange-500/10", label: "bg-orange-600" },
    "caries": { box: "border-2 border-red-500 bg-red-500/10", label: "bg-red-600" },
    "crown": { box: "border-2 border-yellow-500 bg-yellow-500/10", label: "bg-yellow-600" },
    "cyst": { box: "border-2 border-cyan-500 bg-cyan-500/10", label: "bg-cyan-600" },
    "filling": { box: "border-2 border-blue-500 bg-blue-500/10", label: "bg-blue-600" },
    "fracture teeth": { box: "border-2 border-pink-500 bg-pink-500/10", label: "bg-pink-600" },
    "implant": { box: "border-2 border-purple-500 bg-purple-500/10", label: "bg-purple-600" },
    "malaligned": { box: "border-2 border-lime-500 bg-lime-500/10", label: "bg-lime-600" },
    "mandibular canal": { box: "border-2 border-teal-500 bg-teal-500/10", label: "bg-teal-600" },
    "missing teeth": { box: "border-2 border-gray-500 bg-gray-500/10", label: "bg-gray-600" },
    "periapical lesion": { box: "border-2 border-rose-500 bg-rose-500/10", label: "bg-rose-600" },
    "permanent teeth": { box: "border-2 border-indigo-500 bg-indigo-500/10", label: "bg-indigo-600" },
    "primary teeth": { box: "border-2 border-emerald-500 bg-emerald-500/10", label: "bg-emerald-600" },
    "retained root": { box: "border-2 border-fuchsia-500 bg-fuchsia-500/10", label: "bg-fuchsia-600" },
    "root canal treatment": { box: "border-2 border-violet-500 bg-violet-500/10", label: "bg-violet-600" },
    "root piece": { box: "border-2 border-sky-500 bg-sky-500/10", label: "bg-sky-600" },
    "root resorption": { box: "border-2 border-amber-500 bg-amber-500/10", label: "bg-amber-600" },
    "supra eruption": { box: "border-2 border-green-500 bg-green-500/10", label: "bg-green-600" },
    "tad": { box: "border-2 border-stone-500 bg-stone-500/10", label: "bg-stone-600" },
    "abutment": { box: "border-2 border-red-400 bg-red-400/10", label: "bg-red-500" },
    "attrition": { box: "border-2 border-orange-400 bg-orange-400/10", label: "bg-orange-500" },
    "bone defect": { box: "border-2 border-yellow-400 bg-yellow-400/10", label: "bg-yellow-500" },
    "gingival former": { box: "border-2 border-cyan-400 bg-cyan-400/10", label: "bg-cyan-500" },
    "impacted tooth": { box: "border-2 border-blue-400 bg-blue-400/10", label: "bg-blue-500" },
    "maxillary sinus": { box: "border-2 border-pink-400 bg-pink-400/10", label: "bg-pink-500" },
    "metal band": { box: "border-2 border-purple-400 bg-purple-400/10", label: "bg-purple-500" },
    "orthodontic brackets": { box: "border-2 border-lime-400 bg-lime-400/10", label: "bg-lime-500" },
    "permanent retainer": { box: "border-2 border-emerald-400 bg-emerald-400/10", label: "bg-emerald-500" },
    "plating": { box: "border-2 border-amber-400 bg-amber-400/10", label: "bg-amber-500" },
    "post - core": { box: "border-2 border-rose-400 bg-rose-400/10", label: "bg-rose-500" },
    "wire": { box: "border-2 border-indigo-400 bg-indigo-400/10", label: "bg-indigo-500" }
  };

  getBoxClass(className: string, selected: boolean = false): string {
    const key = className.toLowerCase();
    let baseClass = this.classColorMap[key]?.box || "border-2 border-green-500 bg-green-500/10";

    if (selected) {
      baseClass += " selected ring-4 ring-offset-2 ring-blue-500 border-4";
    }

    return baseClass;
  }

  getLabelClass(className: string): string {
    const key = className.toLowerCase();
    return this.classColorMap[key]?.label || "bg-green-600";
  }

  isRelatedToTooth(pred: any, toothId: string): boolean {
    const relatedTooth = this.toothDetections.find(tooth => tooth.toothId === toothId);
    if (!relatedTooth) return false;

    if (!this.imageRef?.nativeElement || !this.originalImageInfo) {
      return false;
    }

    const displayedImage = this.imageRef.nativeElement;
    const originalWidth = this.originalImageInfo.width || 1;
    const originalHeight = this.originalImageInfo.height || 1;

    const scaleX = displayedImage.clientWidth / originalWidth;
    const scaleY = displayedImage.clientHeight / originalHeight;

    const toothCenterX = (relatedTooth.x + relatedTooth.width / 2) * scaleX;
    const toothCenterY = (relatedTooth.y + relatedTooth.height / 2) * scaleY;
    const predCenterX = pred.scaledX + pred.scaledWidth / 2;
    const predCenterY = pred.scaledY + pred.scaledHeight / 2;

    const distance = Math.sqrt(
      Math.pow(predCenterX - toothCenterX, 2) + Math.pow(predCenterY - toothCenterY, 2)
    );

    return distance < 80;
  }
}