import { Injectable } from '@angular/core'
import { HttpClient } from '@angular/common/http'
import { Observable } from 'rxjs'

@Injectable({
    providedIn: 'root'
})
export class InChatService { 

    private apiUrl = 'http://localhost:5189/api/Messages/room';

    constructor(private httpClient: HttpClient) { }

    getAllMessages(roomId: string): Observable<any[]> { 
        const fullUrl = `${this.apiUrl}/${roomId}`;
        console.log(`fullUrl: ${fullUrl}`);
        return this.httpClient.get<any[]>(fullUrl);
    }

    sendNewMessage(roomId: string, catId: string): Observable<any[]> { 
        const fullUrl = `${this.apiUrl}/sendMessage/${roomId}`;
        const backendBody = { 
            "roomId": `${roomId}`,
            "catId": `${catId}`
        }
        console.log(`fullUrl: ${fullUrl}`);
        return this.httpClient.post<any[]>(fullUrl,backendBody);
    }

}
