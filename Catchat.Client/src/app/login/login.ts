import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms'; // 1. Import FormsModule here
import { AccountService } from '../services/account';
import { Router } from '@angular/router'
import { SignalRService } from '../services/signalrservice'

  export interface ProfileLoginDTO { 
    LoginAlias: string,
    LoginPasswordStr: string
  }

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule], // 2. Add FormsModule to the imports array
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
        console.log('Account logged in smoothly!', response);

        localStorage.setItem('catchat_jwt_token', response.token);

        try { 
          await this.signalRService.initConnection(response.token);
        } catch (err) { 
          console.error(err);
        }


        console.log('Testing getting back the users jwt token decoded:');
        const testReturnStr = this.accountService.getUsersCatAlias();



        this.router.navigate(['/lobby']);
      },
      error: (err: any) => {
        console.error('Account creation error:', err);
      }
    });

  }

}