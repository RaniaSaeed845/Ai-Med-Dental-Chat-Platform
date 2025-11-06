import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { WelcomePage } from './Components/welcome-page/welcome-page';
import { Signup } from './Components/signup/signup';
import { Login } from './Components/login/login';
import { ChatPage } from './Components/chat-page/chat-page';

import { SignupDoctor } from './Components/signup-doctor/signup-doctor';
import { CourseSelectionComponent } from './Components/course-selection-component/course-selection-component';

import { QuizGenerator } from './Components/quiz-generator/quiz-generator';

import { doctorCourseSelectionPage } from './Components/doctorCourseSelectionPage/doctorCourseSelectionPage';

import { AdminSemesters } from './Components/admin-semesters/admin-semesters';
import { StudentManagementComponent } from './Components/student-management-component/student-management-component';
import { DoctorManagementComponent } from './Components/doctor-management-component/doctor-management-component';

import { DashboardComponent } from './Components/dashboard/dashboard';
import { AdminAcademicYearsComponent } from './Components/admin-academic-years/admin-academic-years';

import { UploadPdfComponent } from './Components/upload-pdf-component/upload-pdf-component';
import { CourseManagementComponent } from './Components/course-management-component/course-management-component';
import { Home } from './Components/home/home';

export const routes: Routes = [
 { path: '', component: WelcomePage },

  { path: 'signup', component: Signup },
  { path: 'SignupDoctor', component: SignupDoctor } ,
  { path: 'login', component: Login },
  { path: 'CourseSelection', component: CourseSelectionComponent},

  { path: 'ChatPage', component: ChatPage },



 { path: 'QuizGenerator', component: QuizGenerator } ,


  {path: 'DoctorCourseSelection', component: doctorCourseSelectionPage},
  {path: 'ChatPage', component: ChatPage},
   {path: 'AdminTerm', component: AdminSemesters},
  {path: 'AdminSemesters', component: DoctorManagementComponent},
  {path: 'upload-pdf', component: UploadPdfComponent},
  { path: 'home', component: Home },
  {path: 'AdminYers', component: AdminAcademicYearsComponent},

{ 
  path: 'dashboard', 
  component: DashboardComponent,
  children: [
    { path: 'academic-years', component: AdminAcademicYearsComponent },
    { path: 'semesters', component: AdminSemesters },
    { path: 'courses', component: CourseManagementComponent },
    { path: 'students', component: StudentManagementComponent },
    { path: 'doctors', component: DoctorManagementComponent },
    { path: '', redirectTo: 'academic-years', pathMatch: 'full' }
  ]
}


];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}

