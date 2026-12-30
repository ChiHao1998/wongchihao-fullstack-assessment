import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { Authentication } from '../services/authentication';

@Component({
    imports: [FormsModule],
    selector: 'app-login',
    styleUrl: './login.scss',
    templateUrl: './login.html',
})
export class Login {
    private authService = inject(Authentication);
    private router = inject(Router);

    loginRequest = {
        email: '',
        password: ''
    };

    isLoading = false;
    errorMessage = '';

    ngOnInit(): void {
        localStorage.removeItem('auth_token');
        localStorage.removeItem('auth_role');
    }

    onLogin() {

        this.isLoading = true;
        this.errorMessage = '';

        this.authService.login(this.loginRequest).subscribe({

            next: (response) => {

                if (response.StatusData?.StatusCode === 200) {

                    const token: string = response.ResponseData?.Token;
                    localStorage.setItem("auth_token", token);

                    const role: string = response.ResponseData?.Role;
                    localStorage.setItem("auth_role", role);

                    this.router.navigate(['/leave-request-list']);

                } else {

                    this.errorMessage =
                        response.StatusData?.Message ?? 'Login failed.';

                }

                this.isLoading = false;
            },

            error: (error) => {

                this.errorMessage =
                    error.error?.StatusData?.Message ??
                    error.error?.message ??
                    'Unable to connect to the server.';

                this.isLoading = false;
            }

        });

    }
}
