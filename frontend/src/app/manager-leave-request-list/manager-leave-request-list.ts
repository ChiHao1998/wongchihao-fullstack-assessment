import { Component, OnInit, OnChanges, SimpleChanges, ChangeDetectorRef } from '@angular/core';
import { LeaveRequest, LeaveRequestResponse } from '../services/leave-request';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
    imports: [DatePipe, CommonModule, FormsModule],
    selector: 'app-manager-leave-request-list',
    styleUrl: './manager-leave-request-list.scss',
    templateUrl: './manager-leave-request-list.html',
})

export class ManagerLeaveRequestList implements OnInit, OnChanges {
    leaveRequests: LeaveRequestResponse[] = [];
    role: string = '';
    successMessage: string = '';
    errorMessage: string = '';

    showRejectModal: boolean = false;

    rejectComment: string = '';

    selectedLeave: any = null;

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
        this.leaveRequestService.getManagerLeaveRequest().subscribe({
            next: (response) => {
                this.leaveRequests = response.ResponseData;
                this.cdref.detectChanges();
            },
            error: (error) => {
                console.error(error);
            }
        });
    }

    // Approve Leave
    approveLeave(leave: LeaveRequestResponse) {
        this.successMessage = '';
        this.errorMessage = '';

        this.leaveRequestService.approveLeaveRequest(leave.Id).subscribe({

            next: (response) => {


                if (response.StatusData?.StatusCode === 200) {
                    this.successMessage = response.StatusData.Message ?? 'Leave request approved successfully!';
                    this.cdref.detectChanges();
                    this.loadLeaveRequests();
                }

            },

            error: (error) => {

                this.errorMessage = 'Failed to approve leave request. Please try again.';

            }

        });
    }


    // Open Reject Modal
    rejectLeave(leave: LeaveRequestResponse) {

        this.selectedLeave = leave.Id;

        this.rejectComment = '';

        this.showRejectModal = true;

    }


    // Confirm Reject
    confirmReject() {

        if (!this.rejectComment.trim()) {
            return;
        }

        const rejectData = {
            Comment: this.rejectComment
        };

        // Call your reject API here
        this.leaveRequestService.rejectLeaveRequest(this.selectedLeave, rejectData).subscribe({

            next: (response) => {

                if (response.StatusData?.StatusCode === 200) {
                    this.successMessage = response.StatusData.Message ?? 'Leave request rejected  successfully!';
                    this.cdref.detectChanges();
                    this.loadLeaveRequests();
                }

            },

            error: (error) => {

                this.errorMessage = 'Failed to reject leave request. Please try again.';

            }

        });

        this.showRejectModal = false;

        this.rejectComment = '';

        this.selectedLeave = null;

    }


    // Close Modal
    closeRejectModal() {

        this.showRejectModal = false;

        this.rejectComment = '';

        this.selectedLeave = null;

    }

    navigateToLeaveRequest() {
        this.router.navigate(['/new-leave-request']);
    }
}
