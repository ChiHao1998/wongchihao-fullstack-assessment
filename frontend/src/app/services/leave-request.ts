import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface PostLeaveRequest {
    StartDate: string;
    EndDate: string;
    Reason: string;
    Type: number;
}

export interface LeaveRejectRequest {
    Comment?: string;
}

export interface LeaveRequestResponse {
    Id: number;
    EmployeeEmail: string;
    Status: string;
    ManagerComment: string;
    CreatedOn: string;
    UpdatedOn: string;
    Type: string;
    StartDate: string;
    EndDate: string;
    Reason: string;
}

export interface LeaveTypeDropDown {
    Name: string;
    Value: number;
}

export interface ApiResponse<T = any> {
    Status: boolean;
    ResponseData: T;
    StatusData?: {
        StatusCode?: number;
        Message?: string;
    };
}

@Injectable({
    providedIn: 'root'
})

export class LeaveRequest {
    private http = inject(HttpClient);
    private apiUrl = 'http://localhost:5073/api/leave-request';

    leaveRequest(request: PostLeaveRequest): (Observable<ApiResponse>) {
        const token = localStorage.getItem('auth_token');

        const headers = new HttpHeaders({
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
        });

        return this.http.post<ApiResponse>(
            `${this.apiUrl}`,
            request,
            { headers }
        );
    }

    getEmployeeLeaveRequest(): (Observable<ApiResponse>) {
        const token = localStorage.getItem('auth_token');

        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        });

        return this.http.get<ApiResponse>(`${this.apiUrl}`, { headers });
    }

    getManagerLeaveRequest(): (Observable<ApiResponse<LeaveRequestResponse[]>>) {
        const token = localStorage.getItem('auth_token');

        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        });

        return this.http.get<ApiResponse<LeaveRequestResponse[]>>(`${this.apiUrl}/manager`, { headers });
    }

    getDropDownLeaveRequest(): (Observable<ApiResponse>) {
        const token = localStorage.getItem('auth_token');

        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        });

        return this.http.get<ApiResponse>(`${this.apiUrl}/drop-down`, { headers });
    }

    cancelLeaveRequest(id: number): Observable<ApiResponse> {
        const token = localStorage.getItem('auth_token');

        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        });

        return this.http.put<any>(
            `${this.apiUrl}/cancel/${id}`,
            {},
            { headers }
        );
    }

    approveLeaveRequest(id: number): Observable<ApiResponse> {
        const token = localStorage.getItem('auth_token');

        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        });

        return this.http.put<any>(
            `${this.apiUrl}/approve/${id}`,
            {},
            { headers }
        );
    }

    rejectLeaveRequest(id: number, putData: LeaveRejectRequest): Observable<ApiResponse> {
        const token = localStorage.getItem('auth_token');

        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        });

        return this.http.put<any>(
            `${this.apiUrl}/reject/${id}`,
            putData,
            { headers }
        );
    }
}
