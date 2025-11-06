import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

// interface AcademicYear {
//   id: number;
//   name: string;
//   status: 'Active' | 'Inactive';
//   startDate: string;
//   endDate: string;
//   createdAt: string;
// }

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.html',
 styleUrl: './dashboard.css'
})
export class DashboardComponent {
  activeTab = 'Academic Years';
  
  tabs = [
    'Academic Years',
    'Semesters', 
    'Courses',
    'Students'
  ];

   sidebarItems = [
    { icon: '🎓', label: 'Academic Years', route: 'academic-years' },
    { icon: '📅', label: 'Semesters', route: 'semesters' },
    { icon: '📚', label: 'Courses', route: 'courses' },
      { icon: '👨‍⚕️', label: 'Doctors', route: 'doctors' },
    { icon: '📝', label: 'Students', route: 'students' }
  ];
  topTabs = [
    { label: 'Academic Years', route: 'academic-years' },
    { label: 'Semesters', route: 'semesters' },
    { label: 'Courses', route: 'courses' },
    { label: 'Doctors', route: 'doctors' },
    { label: 'Students', route: 'students' }
  ];

  // academicYears: AcademicYear[] = [
  //   {
  //     id: 1,
  //     name: 'Academic Year 1',
  //     status: 'Active',
  //     startDate: 'Apr 1, 2021',
  //     endDate: 'Apr 22 2021',
  //     createdAt: 'Jan 1 2022'
  //   },
  //   {
  //     id: 2,
  //     name: 'Academic Year 2',
  //     status: 'Inactive',
  //     startDate: 'Jan 21, 2021',
  //     endDate: 'Feb 25, 2021',
  //     createdAt: 'Feb 7, 2022'
  //   },
  //   {
  //     id: 3,
  //     name: 'Academic Year 3',
  //     status: 'Active',
  //     startDate: 'Jul 21, 2021',
  //     endDate: 'Jul 22, 2021',
  //     createdAt: 'Jul 3, 2022'
  //   },
  //   {
  //     id: 4,
  //     name: 'Academic Year 4',
  //     status: 'Inactive',
  //     startDate: 'Jan 1, 2022',
  //     endDate: 'Oct 24, 2022',
  //     createdAt: 'Apr 3 2022'
  //   },
  //   {
  //     id: 5,
  //     name: 'Academic Year 5',
  //     status: 'Active',
  // //     startDate: 'Jul 21, 2021',
  // //     endDate: 'Oct 13, 2022',
  // //     createdAt: 'Apr 11, 2022'
  // //   }
  // // ];

  // selectedItems: Set<number> = new Set();

  // setActiveTab(tab: string) {
  //   this.activeTab = tab;
  //   // Update sidebar active state
  //   this.sidebarItems.forEach(item => {
  //     item.active = item.label === tab;
  //   });
  // }

  // onSidebarItemClick(item: any) {
  //   this.setActiveTab(item.label);
  // }

  // toggleSelection(id: number) {
  //   if (this.selectedItems.has(id)) {
  //     this.selectedItems.delete(id);
  //   } else {
  //     this.selectedItems.add(id);
  //   }
  // }

  // isSelected(id: number): boolean {
  //   return this.selectedItems.has(id);
  // }

  // getStatusClass(status: string): string {
  //   return status === 'Active' 
  //     ? 'bg-green-100 text-green-800 px-2 py-1 rounded-full text-xs font-medium'
  //     : 'bg-yellow-100 text-yellow-800 px-2 py-1 rounded-full text-xs font-medium';
  // }
}

