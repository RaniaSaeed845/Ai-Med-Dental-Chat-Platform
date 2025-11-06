import { Component, OnDestroy, OnInit } from '@angular/core';
import { catchError, debounceTime, distinctUntilChanged, of, Subject, takeUntil } from 'rxjs';
import { DoctorProfile } from '../../models/doctor-profile';
import { ToastData } from '../../models/toast-data';
import { HttpClient } from '@angular/common/http';
import { UpdateDoctorStatusRequest } from '../../models/update-doctor-status-request';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-doctor-management-component',
  imports: [CommonModule, FormsModule],
  templateUrl: './doctor-management-component.html',
  styleUrl: './doctor-management-component.css'
})
export class DoctorManagementComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<string>();
  private baseUrl = 'https://edubot.runasp.net'; // Update this with your API base URL

  // Data properties
  doctors: DoctorProfile[] = [];
  filteredDoctors: DoctorProfile[] = [];
  searchQuery = '';
  
  // UI state
  isLoading = false;
  showDeleteModal = false;
  selectedDoctorId: number | null = null;
  
  // Toast notification
  toast: ToastData = {
    message: '',
    type: 'info',
    show: false
  };

  // Statistics
  get totalDoctors(): number {
    return this.doctors.length;
  }

  get activeDoctors(): number {
    return this.doctors.filter(d => d.isActive).length;
  }

  get inactiveDoctors(): number {
    return this.totalDoctors - this.activeDoctors;
  }

  get showEmptyState(): boolean {
    return !this.isLoading && this.filteredDoctors.length === 0;
  }

  constructor(private http: HttpClient) {
    // Setup search debouncing
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      takeUntil(this.destroy$)
    ).subscribe(query => {
      this.performSearch(query);
    });
  }

  ngOnInit(): void {
    this.loadDoctors();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // API Methods
  private getAllDoctors() {
    return this.http.get<DoctorProfile[]>(`${this.baseUrl}/api/doctor`);
  }

  private getDoctorById(id: number) {
    return this.http.get<DoctorProfile>(`${this.baseUrl}/api/doctor/${id}`);
  }

  private searchDoctorsByName(name: string) {
    return this.http.get<DoctorProfile[]>(`${this.baseUrl}/api/doctor/search?name=${encodeURIComponent(name)}`);
  }

  private updateDoctorStatus(id: number, isActive: boolean) {
    const request: UpdateDoctorStatusRequest = { isActive };
    return this.http.put(`${this.baseUrl}/api/doctor/${id}/status`, request);
  }

  private deleteDoctor(id: number) {
    return this.http.delete(`${this.baseUrl}/api/doctor/${id}`);
  }

  // Component Methods
  loadDoctors(): void {
    this.isLoading = true;
    
    this.getAllDoctors().pipe(
      catchError(error => {
        console.error('Error loading doctors:', error);
        this.showToast('Failed to load doctors', 'error');
        return of([]);
      }),
      takeUntil(this.destroy$)
    ).subscribe(doctors => {
      this.doctors = doctors;
      this.filteredDoctors = [...doctors];
      this.isLoading = false;
    });
  }

  onSearchChange(query: string): void {
    this.searchQuery = query;
    this.searchSubject.next(query);
  }

  private async performSearch(query: string): Promise<void> {
    if (!query.trim()) {
      this.filteredDoctors = [...this.doctors];
      return;
    }

    try {
      // Try API search first
      this.searchDoctorsByName(query).pipe(
        catchError(() => {
          // Fallback to client-side search
          const filtered = this.doctors.filter(doctor =>
            doctor.fullName?.toLowerCase().includes(query.toLowerCase()) ||
            doctor.email?.toLowerCase().includes(query.toLowerCase()) ||
            doctor.facultyName?.toLowerCase().includes(query.toLowerCase())
          );
          return of(filtered);
        }),
        takeUntil(this.destroy$)
      ).subscribe(results => {
        this.filteredDoctors = results;
      });
    } catch (error) {
      console.error('Search error:', error);
    }
  }

  toggleDoctorStatus(doctor: DoctorProfile): void {
    if (this.isLoading) {
      return; // Prevent multiple simultaneous requests
    }

    const newStatus = !doctor.isActive;
    const originalStatus = doctor.isActive;
    
    // Optimistically update UI
    doctor.isActive = newStatus;
    
    this.updateDoctorStatus(doctor.id, newStatus).pipe(
      catchError(error => {
        console.error('Error updating status:', error);
        // Revert optimistic update on error
        doctor.isActive = originalStatus;
        this.showToast('Failed to update doctor status. Please try again.', 'error');
        return of(null);
      }),
      takeUntil(this.destroy$)
    ).subscribe(response => {
      if (response !== null) {
        // Update local data arrays to ensure consistency
        const doctorIndex = this.doctors.findIndex(d => d.id === doctor.id);
        if (doctorIndex !== -1) {
          this.doctors[doctorIndex].isActive = newStatus;
        }
        
        const filteredIndex = this.filteredDoctors.findIndex(d => d.id === doctor.id);
        if (filteredIndex !== -1) {
          this.filteredDoctors[filteredIndex].isActive = newStatus;
        }
        
        this.showToast(`Doctor ${newStatus ? 'activated' : 'deactivated'} successfully`, 'success');
      }
    });
  }

  openDeleteModal(doctorId: number): void {
    this.selectedDoctorId = doctorId;
    this.showDeleteModal = true;
  }

  closeDeleteModal(): void {
    this.selectedDoctorId = null;
    this.showDeleteModal = false;
  }

  confirmDelete(): void {
    if (!this.selectedDoctorId) return;

    this.deleteDoctor(this.selectedDoctorId).pipe(
      catchError(error => {
        console.error('Error deleting doctor:', error);
        this.showToast('Failed to delete doctor', 'error');
        return of(null);
      }),
      takeUntil(this.destroy$)
    ).subscribe(response => {
      if (response !== null) {
        // Remove from local data
        this.doctors = this.doctors.filter(d => d.id !== this.selectedDoctorId);
        this.filteredDoctors = this.filteredDoctors.filter(d => d.id !== this.selectedDoctorId);
        
        this.showToast('Doctor deleted successfully', 'success');
      }
      this.closeDeleteModal();
    });
  }

  private showToast(message: string, type: 'success' | 'error' | 'info' = 'info'): void {
    this.toast = { message, type, show: true };
    
    setTimeout(() => {
      this.toast.show = false;
    }, 3000);
  }

  formatDate(dateString?: string): string {
    if (!dateString) return 'No date';
    return new Date(dateString).toLocaleDateString();
  }

  trackByDoctorId(index: number, doctor: DoctorProfile): number {
    return doctor.id;
  }
}

