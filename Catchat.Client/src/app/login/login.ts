

// Imports. 
import { Component } from '@angular/core';
// FormsModule..... I don't remember why we need FormsModule and NgForm seperately. 
  // of of the top of my head without seeing it I can't remember also the template 
  // code works that we need...I remember it being something like 
  // (OnClick)="ngForm" or somethin glike that....
import { FormsModule, NgForm } from '@angular/forms';
// The AccountService we created...
import { AccountService } from '../services/account';
// We're probably importing Router so that we can user the .navigate() method to navigate
  // after login to the lobby.
import { Router } from '@angular/router'
  // The SignalRService we created...
import { SignalRService } from '../services/signalrservice'
// I  understrnad we would import the Router object from @angular/router...but I don't understand
  // why or remember why we would want the RouterModule...BUT, isnce it's within the @Component
  // imports: -> here....My thought is that we are going to use the RouterModule with the template...
import { RouterModule } from '@angular/router';

// Our ProfileLoginDTO, should be an interface so we can instantiate it with the new keyword below probably 
  // when we want to send out the http request to login?
export interface ProfileLoginDTO { 
  LoginAlias: string,
  LoginPasswordStr: string
}

// Our decorator for the 'Login' class, this is standard Angular boilerplate.
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {

  // constructor has our Dependency Injection of the services and the 
    // 'Router'. I notice that we don't see 'RouterModule' here....
      // My thought with RouterModule being within the 'imports'
      // within the Angular @Component decorator of the Login class...
        // ...my thought is that RouterModule is probably used/inserted
        // within the 'Create Account' link. I then wouldn't understand
        // why in Angular we couldn't just do <a href="route">...at least 
        // not yet.
  constructor(
    private accountService: AccountService, 
    private router: Router,
    private signalRService: SignalRService
  ) {}

  // onAccountLogin(form: NgForm), here I can see that importing 
  // NgForm allows us to use the NgForm object type.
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