import { Component, OnInit, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs';
import { Router } from '@angular/router';
import { ElementRef } from '@angular/core';
import { HostListener } from '@angular/core';


interface ApiMessage {
  role: 'user' | 'assistant';
  content: string;
  timestamp: string;
}


interface DisplayMessage {
  sender: 'user' | 'ai';
  content: string;
  copied?: boolean;
}

interface StudentProfile {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  facultyName: string;
  academicYearName: string;
  semesterName: string;
  selectedCourseId: number;
  selectedCourseName: string;
}

interface ChatSession {
  id: number;
  title: string;
  createdAt: string;
}

@Component({
  selector: 'app-chat-page',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './chat-page.html',
  styleUrls: ['./chat-page.css']
} )
export class ChatPage implements OnInit, AfterViewInit {
  showSidebar = true;
  questionText: string = '';
  loading: boolean = false;
  sessionId: number | null = null;
  sessions: ChatSession[] = [];
  currentMessages: DisplayMessage[] = [];
  studentProfile: StudentProfile | null = null;
  recognition: any;
  isRecording: boolean = false;
  showScrollButton = false;
   isProfileMenuOpen = false;

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef,private router: Router,private elementRef: ElementRef ) {}

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
   
    if (this.isProfileMenuOpen && !this.elementRef.nativeElement.contains(event.target)) {
      this.isProfileMenuOpen = false;
    }
  }
  ngOnInit() {
    this.fetchChatSessions();
    this.checkScreenSize();
    window.addEventListener('resize', () => this.checkScreenSize());
    this.getStudentProfile();
  }

  ngAfterViewInit() {
    const chatArea = document.querySelector('.scroll-area');
    if (chatArea) {
      chatArea.addEventListener('scroll', () => this.checkScrollButton());
      this.scrollToBottom();
    }
  }

  private getAuthHeaders(): HttpHeaders | null {
    const token = localStorage.getItem('authToken');
    if (!token) {
      console.warn('Auth token not found.');
      return null;
    }
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }



  async sendMessage() {
    if (!this.questionText.trim()) return;

    const userMessageContent = this.questionText;
    let currentSessionId = this.sessionId;

   
    if (!currentSessionId) {
      const newTitle = userMessageContent.split(/\s+/).slice(0, 5).join(' ');
      const newId = await this.createSession(newTitle);
      
      if (newId) {
        currentSessionId = newId;
        this.sessionId = newId;
        this.currentMessages = [];
      }
    }
    
   
    if (!currentSessionId) {
        console.error("FATAL: Could not get a valid Session ID. Message not sent.");
        return;
    }

    const userMessage: DisplayMessage = { sender: 'user', content: userMessageContent };
    this.currentMessages.push(userMessage);
    this.questionText = '';
    this.loading = true;
    this.scrollToBottom();

    const url = `https://edubot.runasp.net/api/Rag/ask?sessionId=${currentSessionId}`;
    const headers = this.getAuthHeaders( );
    if (!headers) {
        this.loading = false;
        return;
    }

    this.http.post<any>(url, JSON.stringify(userMessageContent ), { headers, withCredentials: true })
      .subscribe({
        next: (res) => {
          this.loading = false;
          const formattedAnswer = this.formatAiResponse(res.answer);
          const aiMessage: DisplayMessage = { sender: 'ai', content: '' };
          this.currentMessages.push(aiMessage);
        
          
          let index = 0;
          const interval = setInterval(() => {
            if (index < formattedAnswer.length) {
              aiMessage.content += formattedAnswer[index];
              index++;
              this.cdr.detectChanges(); 
              this.scrollToBottom(); 

            } else {
              clearInterval(interval);
            }
          }, 20); 
        },
        error: () => {
          this.loading = false;
          this.currentMessages.push({ sender: 'ai', content: 'Failed to get response.' });
        }
      });
  }

 
  async createSession(title: string): Promise<number | null> {
    const headers = this.getAuthHeaders();
    if (!headers) {
      console.error("Create session failed: No auth token.");
      return null;
    }
    try {
        const response = await this.http.post<any>('https://edubot.runasp.net/api/Chat/session', JSON.stringify(title ), { headers }).toPromise();
        
        if (response && response.sessionId) {
            console.log(` Session created successfully with ID: ${response.sessionId}`);
            
            const newSession: ChatSession = {
                id: response.sessionId,
                title: response.title,
                createdAt: response.createdAt
            };
            this.sessions.unshift(newSession);
            
            return response.sessionId;
        } else {
            console.error(" Create session failed: Response from server is invalid or does not contain 'sessionId'.", response);
            return null;
        }
    } catch (error) {
        console.error(" Create session failed with an exception:", error);
        return null;
    }
  }

  private formatAiResponse(text: string): string {
    if (!text) return '';
    let formattedText = text;
    formattedText = formattedText.replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>');
    formattedText = formattedText.replace(/^\* (.*$)/gm, '<li>$1</li>');
    formattedText = formattedText.replace(/([.?!])(\s*)/g, '$1\n');
    formattedText = formattedText.replace(/-\s/g, '\n• ');
    formattedText = formattedText.replace(/\n{2,}/g, '\n');
    return formattedText;
  }

  loadSession(id: number) {
    const headers = this.getAuthHeaders();
    if (!headers) return;
    this.http.get<ApiMessage[]>(`https://edubot.runasp.net/api/Chat/session/${id}/messages?limit=20`, { headers } )
      .pipe(catchError(error => {
        if (error.status === 404) return of([]);
        console.error("Failed to load session messages:", error);
        return of(null);
      }))
      .subscribe(messages => {
        if (messages) {
          this.sessionId = id;
          this.currentMessages = messages.map(msg => ({
            content: this.formatAiResponse(msg.content),
            sender: msg.role === 'user' ? 'user' : 'ai'
          }));
          this.cdr.detectChanges();
          this.scrollToBottom();
        }
      });
  }

  fetchChatSessions() {
    const headers = this.getAuthHeaders();
    if (!headers) return;
    this.http.get<ChatSession[]>("https://edubot.runasp.net/api/Chat/sessions", { headers } ).subscribe({
      next: (sessions) => {
        this.sessions = sessions.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());
        if (this.sessions.length > 0) {
          this.loadSession(this.sessions[0].id);
        }
      },
      error: (err) => console.error("Failed to fetch chat sessions:", err)
    });
  }

  startNewChat() {
    this.sessionId = null;
    this.currentMessages = [];
    this.questionText = '';
  }

  deleteSession(sessionId: number, event: MouseEvent) {
    event.stopPropagation();
    const headers = this.getAuthHeaders();
    if (!headers) return;
    this.http.delete(`https://edubot.runasp.net/api/Chat/session/${sessionId}`, { headers, responseType: 'text' } )
      .subscribe({
        next: () => {
          this.sessions = this.sessions.filter(s => s.id !== sessionId);
          if (this.sessionId === sessionId) {
            if (this.sessions.length > 0) {
              this.loadSession(this.sessions[0].id);
            } else {
              this.startNewChat();
            }
          }
        },
        error: (err) => console.error('Failed to delete session:', err)
      });
  }

  getStudentProfile() {
    const headers = this.getAuthHeaders();
    if (!headers) return;
    this.http.get<StudentProfile>('https://edubot.runasp.net/api/Student/profile', { headers } )
      .subscribe({
        next: (profile) => { this.studentProfile = profile; },
        error: (err) => console.error('Failed to fetch student profile:', err)
      });
  }

  toggleSidebar() { this.showSidebar = !this.showSidebar; }
  adjustTextarea(event: Event) {
    const textarea = event.target as HTMLTextAreaElement;
    textarea.style.height = 'auto';
    textarea.style.height = textarea.scrollHeight + 'px';
  }
  scrollToBottom() {
    setTimeout(() => {
        const chatArea = document.querySelector('.scroll-area');
        if (chatArea) chatArea.scrollTo({ top: chatArea.scrollHeight, behavior: 'smooth' });
    }, 50);
  }
  checkScrollButton() {
    const chatArea = document.querySelector('.scroll-area');
    if (!chatArea) return;
    const threshold = 200;
    this.showScrollButton = chatArea.scrollTop + chatArea.clientHeight < chatArea.scrollHeight - threshold;
  }
  copyToClipboard(msg: DisplayMessage) {
    navigator.clipboard.writeText(msg.content).then(() => {
      msg.copied = true;
      setTimeout(() => { msg.copied = false; this.cdr.detectChanges(); }, 2000);
    }).catch(err => console.error('Failed to copy text: ', err));
  }
  isArabic(text: string): boolean { const arabicRegex = /[\u0600-\u06FF]/; return arabicRegex.test(text); }
  checkScreenSize() { this.showSidebar = window.innerWidth >= 768; }
  startOrStopListening() {
    const SpeechRecognition = (window as any).webkitSpeechRecognition || (window as any).SpeechRecognition;
    if (!SpeechRecognition) { alert('Sorry, your browser does not support speech recognition.'); return; }
    if (this.isRecording) { this.recognition.stop(); return; }
    this.recognition = new SpeechRecognition();
    this.recognition.lang = 'ar-EG,en-US';
    this.recognition.interimResults = false;
    this.recognition.onresult = (event: any) => { this.questionText += (this.questionText ? ' ' : '') + event.results[0][0].transcript; };
    this.recognition.onerror = (event: any) => { console.error('Speech recognition error:', event.error); this.isRecording = false; };
    this.recognition.onstart = () => { this.isRecording = true; };
    this.recognition.onend = () => { this.isRecording = false; };
    this.recognition.start();
  }

  toggleProfileMenu(event: MouseEvent) {
    event.stopPropagation(); 
    this.isProfileMenuOpen = !this.isProfileMenuOpen;
  }

  logout() {
    console.log('Logging out...');
    localStorage.removeItem('authToken'); 
    this.isProfileMenuOpen = false;
    this.router.navigate(['/login']); 
  }

  changeCourse() {
    console.log('Redirecting to course selection...');
    this.isProfileMenuOpen = false;
    this.router.navigate(['/CourseSelection']); 
  }
}

