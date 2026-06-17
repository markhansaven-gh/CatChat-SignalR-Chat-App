import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms'; // 1. Import FormsModule here
import { AccountService } from '../services/account';
import { Router } from '@angular/router'
import { SignalRService } from '../services/signalrservice'
import { RouterModule } from '@angular/router';

  export interface ProfileLoginDTO { 
    LoginAlias: string,
    LoginPasswordStr: string
  }

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  
  constructor(
    private accountService: AccountService, 
    private router: Router,
    private signalRService: SignalRService
  ) {}

  // 3. Methods go INSIDE the class, without the 'function' keyword
  onAccountLogin(form: NgForm): void { 
    const formValues = form.value;
    
    const profileLoginDTO: ProfileLoginDTO = { 
      LoginAlias: formValues.loginalias || '',
      LoginPasswordStr: formValues.password || ''
    };

    this.accountService.sendHttpPostFromFormData('Auth/Login', profileLoginDTO).subscribe({
      next: async (response: any) => {
        localStorage.setItem('catchat_jwt_token', response.token);
        try { 
          await this.signalRService.initConnection(response.token);
        } catch (err) { 
          console.error(err);
        }
        this.router.navigate(['/lobby']);
      },
      error: (err: any) => {
        console.error('Account creation error:', err);
      }
    });

  }

}