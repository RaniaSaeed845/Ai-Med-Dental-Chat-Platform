import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Signup } from './Components/signup/signup';
import { Login } from './Components/login/login';
import { ChatPage } from './Components/chat-page/chat-page';
import { WelcomePage } from './Components/welcome-page/welcome-page';
import { SignupDoctor } from './Components/signup-doctor/signup-doctor';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,WelcomePage,Signup,ChatPage,Login,SignupDoctor],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected title = 'AiMed';
}
