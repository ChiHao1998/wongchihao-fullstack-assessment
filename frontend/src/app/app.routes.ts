import { Routes } from '@angular/router';

import { Login } from './login/login';
import { LeaveRequestList } from './leave-request-list/leave-request-list';
import { LeaveRequestForm } from './leave-request-form/leave-request-form';
import { ManagerLeaveRequestList } from './manager-leave-request-list/manager-leave-request-list';

export const routes: Routes = [

    {
        path: '',
        redirectTo: 'login',
        pathMatch: 'full'
    },

    {
        path: 'login',
        component: Login
    },

    {
        path: 'leave-request-list',
        component: LeaveRequestList
    },

    {
        path: 'manager-leave-request-list',
        component: ManagerLeaveRequestList
    },

    {
        path: 'new-leave-request',
        component: LeaveRequestForm
    },

    {
        path: '**',
        redirectTo: 'login'
    }

];
