export interface Student {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  facultyName: string;
  academicYearName: string;
  semesterName: string;
  selectedCourseId: number | null;
  selectedCourseName: string | null;
  isActive: boolean;
}

export interface Subject {
  id: string;
  name: string;
  icon: string;
  description: string;
  availableForYear: string;
  availableForTerm: string;
} 

export interface UpdateStudentStatusRequest {
  isActive: boolean;
}