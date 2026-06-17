import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { jwtDecode } from 'jwt-decode';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  
  private apiUrl = `${API_CONFIG.baseUrl}/api`;
  
  // Tracks whether the application currently recognizes an authenticated state in memory
  private _isUserAuthenticated = false;

  constructor(private http: HttpClient) { }

  /**
   * Returns the current in-memory authentication status. 
   * Checked dynamically by the Route Guard.
   */
  public isAuthenticated(): boolean {
    return this._isUserAuthenticated;
  }

  /**
   * Sets the authentication flag to true. Call this when a login form 
   * submission successfully returns a valid JWT from the server.
   */
  public setAuthenticated(status: boolean): void {
    this._isUserAuthenticated = status;
  }

  /**
   * Re-evaluates an existing JWT on a hard page refresh to restore 
   * user state flags without forcing a re-login.
   */
  public restoreSessionFromToken(token: string): void {
    try {
      const decoded: any = jwtDecode(token);
      
      // If the token decodes and contains our signature user alias, restore session
      if (decoded && decoded.unique_name) {
        this._isUserAuthenticated = true;
        console.log(`[Account Service] Session successfully restored for alias: ${decoded.unique_name}`);
      }
    } catch (error) {
      console.error('[Account Service] Failed to restore session. Token is invalid or malformed.', error);
      this._isUserAuthenticated = false;
      localStorage.removeItem('catchat_jwt_token'); // Clear the corrupt token
    }
  }

  sendHttpPostFromFormData(endpoint: string, formData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${endpoint}`, formData, { withCredentials: true });
  }

  getUsersCatAlias(): string | null { 
    const jwttoken: string | null = localStorage.getItem('catchat_jwt_token');
 
    if (jwttoken === null) { 
      console.error('jwttoken is NULL!');
      return null;
    }

    try { 
      const decodedToken: any = jwtDecode(jwttoken);
      console.log(`decodedToken.unique_name`, decodedToken.unique_name);
      return decodedToken.unique_name;
    } catch (error) { 
      console.error('Error in running jwtDecode()!');
      return null;
    }
  }

  getUsersProfilePicId(): string | null { 
    const jwttoken: string | null = localStorage.getItem('catchat_jwt_token');
 
    if (jwttoken === null) { 
      console.error('jwttoken is NULL!');
      return null;
    }

    try { 
      const decodedToken: any = jwtDecode(jwttoken);
      console.log('DECODED TOKEN HERE', decodedToken.profile_pic_id);

      const profile_pic_id_str = decodedToken.profile_pic_id.toString();
      return profile_pic_id_str;
    } catch (error) { 
      console.error('Error in running jwtDecode()!');
      return null;
    }
  }

  getCatProfilePicPath(profilePicId: any): string {
    const numericId = Number(profilePicId);
    const baseDir = 'images/catprofilepics';

    if (numericId >= 0 && numericId <= 6) {
      const fileNumber = numericId + 1;
      return `${baseDir}/Male/Img_CatProfPics_Male_${fileNumber}.png`;
    }

    if (numericId >= 7 && numericId <= 13) {
      const fileNumber = (numericId - 7) + 1;
      return `${baseDir}/Female/Img_CatProfPics_Fem_${fileNumber}.png`;
    }

    console.error(`Invalid profilePicId: ${numericId}. Defaulting to Male 1.`);
    return `${baseDir}/Male/Img_CatProfPics_Male_1.png`;
  }
}