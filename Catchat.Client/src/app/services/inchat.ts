import { Injectable } from '@angular/core'
import { HttpClient } from '@angular/common/http'
import { Observable } from 'rxjs'
import { API_CONFIG } from '../config/api.config';

@Injectable({
    providedIn: 'root'
})
export class InChatService { 

    private apiUrl = `${API_CONFIG.baseUrl}/api/Messages/room`;

    constructor(private httpClient: HttpClient) { }

    getAllMessages(roomId: string): Observable<any[]> { 
        const fullUrl = `${this.apiUrl}/${roomId}`;
        console.log(`fullUrl: ${fullUrl}`);
        return this.httpClient.get<any[]>(fullUrl);
    }


}
