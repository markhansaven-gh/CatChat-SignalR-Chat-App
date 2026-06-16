
// Import angular core, needed in every Component?
import { Component } from '@angular/core';
// FormsModule and NgForm to be used within account-create.html?
import { FormsModule, NgForm } from '@angular/forms';
// Angular router, the constructor seems to use dependency injection and we 
  // inject the router, but I don't see us actually using the router in this script, don't
  // know why we import it?
import { Router } from '@angular/router';
// AccountService has the createNewAccount method that we use to send the 
  // httppost request to the backend: return this.http.post<any>(this.apiUrl, formData, { withCredentials: true });
  // it takes formData as an argument.
import { AccountService } from '../services/account';
import { favoriteFoods, CatFood } from '../data/data';



export interface ProfileCreateDTO {
  Email: string;
  LoginAlias: string;
  LoginPasswordStr: string;
  Gender: number;
  ProfilePicId: number;
  FavoriteFoodId: number;
  Saying: string;
}

export interface AccountCreatePayload {
  profileCreateDTO: ProfileCreateDTO;
}

@Component({
  selector: 'app-account-create',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './account-create.html',
  styleUrl: './account-create.css',
})
export class AccountCreate {

// 1. Point your class property directly at the imported database file
  favoriteFoods: CatFood[] = favoriteFoods;

  selectedProfilePicId: number = 0; 
  // 2. This works perfectly now because 'this.favoriteFoods' is populated!
  selectedFood: CatFood = this.favoriteFoods[2]; 

  constructor(
    private accountService: AccountService,
    private router: Router
  ) {
    console.log('Hello world from account-create!');
  }

  // onFoodChange is probably used with account-create.html? So we basically in Angular create event
    // functions and then use these event functions within our input html elements?
  onFoodChange(event: Event): void {
    const selectElement = event.target as HTMLSelectElement;
    const foodId = parseInt(selectElement.value, 10);
    const match = this.favoriteFoods.find(f => f.id === foodId);
    if (match) {
      this.selectedFood = match;
    }
  }

  // another event, probably we could find this used in our html again?
  onSelectProfilePic(): void {
    console.log('Profile picture selection modal toggled.');
  }

  // On account create probably used within our html....
    // So I'm supposing how Angular works is that we create these event
    // methods and then place them like (onAccountCreate) or something 
    // similar within our associated html file for our components?
  onAccountCreate(form: NgForm): void {
    const formValues = form.value;

    // Flattened layout matches your [FromBody] ProfileDTO expectations exactly
    const profileDto: ProfileCreateDTO = {
      Email: formValues.Email || '',
      LoginAlias: formValues.LoginAlias || '',
      LoginPasswordStr: formValues.LoginPasswordStr || '',
      Gender: parseInt(formValues.Gender, 10) || 0, 
      ProfilePicId: this.selectedProfilePicId,
      FavoriteFoodId: this.selectedFood.id,
      Saying: formValues.Saying
    };

    console.log('Shipping flat payload directly to API:', profileDto);

    this.accountService.sendHttpPostFromFormData('Profile', profileDto).subscribe({
      next: (response: any) => {
        console.log('Account created smoothly!', response);
        this.router.navigate(['login']);
      },
      error: (err: any) => {
        console.error('Account creation error:', err);
      }
    });
  }

}


