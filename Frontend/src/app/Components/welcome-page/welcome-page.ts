import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common'; 
import { Router } from '@angular/router';

@Component({
  selector: 'app-welcome-page',
  imports: [CommonModule],
  templateUrl: './welcome-page.html',
  styleUrl: './welcome-page.css'
})
export class WelcomePage implements OnInit {
  title = 'Welcome To Ai-Med...';
  subtitle = 'Your Smart Academic Partner in Medical Edu.';

  displayedTitle = '';
  displayedSubtitle = '';
  showSelection = false;
  showButton = false;
  selectedUserType: 'staff' | 'student' | 'doctor' | null = null;

  constructor(private router: Router) {}

  ngOnInit(): void {
    this.displayedTitle = '';
    this.displayedSubtitle = '';
    this.showSelection = false;
    this.showButton = false;
    this.selectedUserType = null;

    const titleSpeed = 40;
    const subtitleSpeed = 30;

    let i = 0;
    const typeTitle = () => {
      if (i < this.title.length) {
        this.displayedTitle += this.title.charAt(i);
        i++;
        setTimeout(typeTitle, titleSpeed);
      } else {
        typeSubtitle();
      }
    };

    let j = 0;
    const typeSubtitle = () => {
      if (j < this.subtitle.length) {
        this.displayedSubtitle += this.subtitle.charAt(j);
        j++;
        setTimeout(typeSubtitle, subtitleSpeed);
      } else {
        setTimeout(() => {
          this.showSelection = true;
        }, 500);
      }
    };

    typeTitle();
  }

  selectUserType(userType: 'staff' | 'student' | 'doctor'): void {
    this.selectedUserType = userType;
  
    setTimeout(() => {
      this.showButton = false;
      setTimeout(() => {
        this.showButton = true;
      }, 50);
    }, 200);
  }

  goToSignup(): void {
    if (this.selectedUserType === 'staff') {
      this.router.navigate(['/SignupDoctor']);
    } else if (this.selectedUserType === 'student') {
      this.router.navigate(['/signup']);
    } else if (this.selectedUserType === 'doctor') {
      // صفحة مؤقتة فاضية للدكتور
      this.router.navigate(['/home']);
    }
  }
}