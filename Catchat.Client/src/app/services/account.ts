import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  
  private apiUrl = 'http://localhost:5189/api';

  constructor(private http: HttpClient) { }

  sendHttpPostFromFormData(endpoint: string, formData: any): Observable<any> {
    // Now it dynamically builds the URL! e.g., http://localhost:5189/api/Profile/Login
    return this.http.post<any>(`${this.apiUrl}/${endpoint}`, formData, { withCredentials: true });
  }

  getUsersCatAlias(): string | null { 
    const jwttoken : string | null = localStorage.getItem('catchat_jwt_token');
 
    if (jwttoken === null) { 
      console.error('jwttoken is NULL!')
      return null;
    }

    try { 
      const decodedToken : any = jwtDecode(jwttoken);
      console.log(`decodedToken.unique_name`,decodedToken.unique_name);

      return decodedToken.unique_name;
    } catch (error) { 
      console.error('Error in running jwtDecode()!');

      return null;
    }
  }

  getUsersProfilePicId(): string | null { 
    const jwttoken : string | null = localStorage.getItem('catchat_jwt_token');
 
    if (jwttoken === null) { 
      console.error('jwttoken is NULL!')
      return null;
    }

    try { 
      const decodedToken : any = jwtDecode(jwttoken);
      console.log('DECODED TOKEN HERE',decodedToken.profile_pic_id);

      // will be a number so convert to string:
      const profile_pic_id_str = decodedToken.profile_pic_id.toString();
      return profile_pic_id_str;
      // console.log(`decodedToken.unique_name`,decodedToken.unique_name);

      return null; // FOR NOW NOT FINISHED WIP
    } catch (error) { 
      console.error('Error in running jwtDecode()!');

      return null;
    }
  }


}
