import { Course } from "./course";
import { DoctorProfile } from "./doctor-profile";

export interface DoctorCoursesResponse {
    doctorProfile: DoctorProfile;
  courses: Course[];
}
