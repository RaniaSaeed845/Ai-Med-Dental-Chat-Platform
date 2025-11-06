// import { Component, Input, Output, EventEmitter } from '@angular/core';
// import { Subject } from '../../models/student.interface';

// @Component({
//   selector: 'app-subject-card',
//   standalone: true,
//   template: `
//     <div 
//       class="subject-card cursor-pointer transition-all duration-300 ease-in-out transform hover:scale-105 relative overflow-hidden"
//       [class.selected]="isSelected"
//       (click)="onSelect()"
//     >
//       <!-- Background and Border for selected state -->
//       <div 
//         *ngIf="isSelected"
//         class="absolute inset-0 rounded-lg border-4 border-blue-500 transition-all duration-300 ease-in-out animate-pulse-border"
//       ></div>
//       <div 
//         *ngIf="isSelected"
//         class="absolute inset-0 rounded-lg bg-blue-50 bg-opacity-50 transition-all duration-300 ease-in-out"
//       ></div>

//       <div class="flex flex-col items-center justify-center p-6 h-full relative z-10">
//         <!-- Selection Indicator -->
//         <div 
//           *ngIf="isSelected"
//           class="absolute -top-2 -right-2 w-8 h-8 bg-gradient-to-r from-blue-500 to-blue-600 rounded-full flex items-center justify-center shadow-lg animate-pulse"
//         >
//           <svg class="w-5 h-5 text-white" fill="currentColor" viewBox="0 0 20 20">
//             <path fill-rule="evenodd" d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z" clip-rule="evenodd"></path>
//           </svg>
//         </div>

//         <!-- Subject Icon -->
//         <div class="text-5xl mb-4 transition-transform duration-300" [class.scale-110]="isSelected">
//           {{ subject.icon }}
//         </div>

//         <!-- Subject Name -->
//         <h3 class="text-xl font-bold text-center mb-3 transition-colors duration-300" 
//             [class.text-blue-700]="isSelected">
//           {{ subject.name }}
//         </h3>

//         <!-- Subject Description -->
//         <p class="text-sm text-center leading-relaxed">
//           {{ subject.description }}
//         </p>
//       </div>
//     </div>
//   `,
//   styles: [`
//     .subject-card {
//       @apply relative bg-white rounded-lg border-2 border-gray-200 hover:border-blue-300 hover:shadow-lg;
//       min-height: 200px;
//     }
    
//     .subject-card.selected {
//       @apply shadow-xl;
//       border-color: #3b82f6;
//       border-width: 4px;
//     }

//     .subject-card:hover {
//       @apply shadow-lg;
//     }

//     .subject-card.selected:hover {
//       @apply shadow-2xl;
//       border-color: #2563eb;
//     }

//     /* Custom animation for border pulse */
//     @keyframes pulseBorder {
//       0%, 100% {
//         opacity: 1;
//         transform: scale(1);
//       }
//       50% {
//         opacity: 0.7;
//         transform: scale(1.02);
//       }
//     }

//     .animate-pulse-border {
//       animation: pulseBorder 2s ease-in-out infinite;
//     }

//     /* Enhanced glow effect */
//     @keyframes glowEffect {
//       0%, 100% {
//         box-shadow: 0 0 0 0 rgba(59, 130, 246, 0.4);
//       }
//       50% {
//         box-shadow: 0 0 0 8px rgba(59, 130, 246, 0.2);
//       }
//     }

//     .subject-card.selected {
//       animation: glowEffect 2s ease-in-out infinite;
//     }
//   `]
// })
// export class SubjectCardComponent {
//   @Input() subject!: Subject;
//   @Input() isSelected: boolean = false;
//   @Output() select = new EventEmitter<Subject>();

//   onSelect(): void {
//     this.select.emit(this.subject);
//   }
// } 