import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface LoginRequest {
    email: string;
    password: string;
}

export interface ApiResponse {
    Status: boolean;
    ResponseData: {
        Token: string;
        Role: string;
    }
    StatusData?: {
        StatusCode?: number;
        Message?: string;
    };
}

@Injectable({
    providedIn: 'root'
})

export class Authentication {
    private http = inject(HttpClient);

    private apiUrl = 'http://localhost:5073/api/authentication';

    login(request: LoginRequest): Observable<ApiResponse> {
        return this.http.post<ApiResponse>(
            `${this.apiUrl}/login`,
            request
        );
    }
}
