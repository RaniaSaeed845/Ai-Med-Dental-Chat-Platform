import { Course } from "./course";

export interface StudentCoursesResponse {
    courses: Course[];
    totalCount: number;
    studentName: string;
    currentSemester: string;
    currentAcademicYear: string;
    currentFaculty: string;
}
