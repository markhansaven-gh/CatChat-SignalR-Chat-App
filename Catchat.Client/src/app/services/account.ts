import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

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

}
