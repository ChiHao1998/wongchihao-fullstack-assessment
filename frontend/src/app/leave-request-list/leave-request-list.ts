import { Component, OnInit, OnChanges, SimpleChanges, ChangeDetectorRef } from '@angular/core';
import { LeaveRequest, LeaveRequestResponse } from '../services/leave-request';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
    imports: [DatePipe, CommonModule, FormsModule],
    selector: 'app-leave-request-list',
    styleUrl: './leave-request-list.scss',
    templateUrl: './leave-request-list.html',
})

export class LeaveRequestList implements OnInit, OnChanges {
    leaveRequests: LeaveRequestResponse[] = [];
    successMessage: string = '';
    errorMessage: string = '';

    constructor(
        private leaveRequestService: LeaveRequest,
        private router: Router,
        private cdref: ChangeDetectorRef
    ) { }

    ngOnInit(): void {
        this.loadLeaveRequests();
    }

    ngOnChanges(changes: SimpleChanges): void {
    }

    loadLeaveRequests(): void {
        this.leaveRequestService.getEmployeeLeaveRequest().subscribe({
            next: (response) => {
                this.leaveRequests = response.ResponseData;
                this.cdref.detectChanges();
            },
            error: (error) => {
                console.error(error);
            }
        });
    }

    cancelLeave(leave: LeaveRequestResponse) {
        this.successMessage = '';
        this.errorMessage = '';

        this.leaveRequestService.cancelLeaveRequest(leave.Id).subscribe({

            next: (response) => {

                if (response.StatusData?.StatusCode === 200) {
                    this.successMessage = response.StatusData.Message ?? 'Leave request cancel successfully!';
                    this.loadLeaveRequests();
                }

            },

            error: (error) => {

                this.errorMessage = 'Failed to cancel leave request. Please try again.';

            }

        });

    }

    navigateToLeaveRequest() {
        this.router.navigate(['/new-leave-request']);
    }
}
