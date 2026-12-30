import { Component, OnInit, OnChanges, SimpleChanges, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LeaveTypeDropDown, LeaveRequest } from '../services/leave-request';
import { Router } from '@angular/router';

@Component({
    imports: [FormsModule],
    selector: 'app-leave-request-form',
    styleUrl: './leave-request-form.scss',
    templateUrl: './leave-request-form.html',
})

export class LeaveRequestForm implements OnInit, OnChanges {
    leaveRequest = {
        StartDate: '',
        EndDate: '',
        Reason: '',
        Type: 0,
    };
    type: LeaveTypeDropDown[] = [];

    successMessage: string = '';
    errorMessage: string = '';

    isLoading = false;

    constructor(
        private leaveRequestService: LeaveRequest,
        private router: Router,
        private cdref: ChangeDetectorRef
    ) { }

    ngOnInit(): void {
        this.getType();
    }

    ngOnChanges(changes: SimpleChanges): void {
    }

    getType(): void {
        this.leaveRequestService.getDropDownLeaveRequest().subscribe({
            next: (response) => {
                this.type = response.ResponseData.LeaveTypeDropDown;
                this.cdref.detectChanges();
            },
            error: (error) => {
                console.error(error);
            }
        });
    }

    onSubmit() {
        this.errorMessage = '';
        this.isLoading = true;

        this.leaveRequest.Type = Number(this.leaveRequest.Type);

        this.leaveRequestService.leaveRequest(this.leaveRequest).subscribe({

            next: (response) => {

                if (response.StatusData?.StatusCode === 200) {

                    this.router.navigate(['/leave-request-list']);

                } else {

                    this.errorMessage =
                        response.StatusData?.Message ?? 'Leave Request failed.';

                }

                this.isLoading = false;
                this.cdref.detectChanges();

            },

            error: (error) => {

                this.errorMessage =
                    error.error?.StatusData?.Message ??
                    error.error?.message ??
                    'Unable to connect to the server.';

                this.isLoading = false;
                this.cdref.detectChanges();

            }

        });
    }

}
