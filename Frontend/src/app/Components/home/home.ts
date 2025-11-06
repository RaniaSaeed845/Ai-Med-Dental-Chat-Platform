import { Component, ElementRef, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { XrayResult } from '../xray-result/xray-result';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, FormsModule, XrayResult],
  templateUrl: './home.html',
  styleUrls: ['./home.css']
})
export class Home {
  @ViewChild('fileInput') fileInput!: ElementRef;

  symptoms: string = '';
  medicalHistory: string = '';
  patientAge: number | null = null;
  oralHygieneStatus: string = '';
  lastUploadedFile: File | null = null;

  constructor() { }

  openFilePicker(): void {
    this.fileInput.nativeElement.click();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.lastUploadedFile = input.files[0];
    } else {
      this.lastUploadedFile = null;
    }
    input.value = ''; // إعادة تعيين حقل الإدخال
  }

  startAnalysis(): void {
    if (!this.lastUploadedFile) {
      alert('Please upload an X-ray image.');
      return;
    }
    if (this.patientAge !== null && (this.patientAge <= 0 || this.patientAge > 120)) {
      alert('Please enter a valid age between 1 and 120.');
      return;
    }
    // البيانات تمرر عبر @Input إلى XrayResult
  }
}