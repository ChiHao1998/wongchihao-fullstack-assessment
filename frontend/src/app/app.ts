import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Router, RouterOutlet, RouterLink } from '@angular/router';
import { filter, map } from 'rxjs/operators';

@Component({
    selector: 'app-root',
    standalone: true,
    imports: [
        RouterOutlet,
        RouterLink,
        CommonModule
    ],
    templateUrl: './app.html',
    styleUrl: './app.scss'
})
export class App implements OnInit {
    role: string = '';

    constructor(
        private router: Router,
    ) {
        this.role = localStorage.getItem('auth_role') || '';
    }

    ngOnInit(): void {
        this.router.events.pipe(
            filter(event => event.constructor.name === 'NavigationEnd'),
            map(() => {
                return localStorage.getItem('auth_role') || '';
            })
        ).subscribe({
            next: (role) => {
                this.role = role;
            }
        });
    }
}
