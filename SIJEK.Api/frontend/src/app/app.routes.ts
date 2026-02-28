import { Routes } from '@angular/router';
import { HomePage } from './pages/home/home.page';
import { LoginPage } from './pages/login/login.page';
import { ClientsPage } from './pages/clients/clients.page';
import { RegistrationPage } from './pages/registration/registration.page';
import { ChangePasswordPage } from './pages/change-password/change-password.page';

export const routes: Routes = [
  { path: '', component: HomePage, title: 'Akèy' },
  { path: 'login', component: LoginPage, title: 'Konekte' },
  { path: 'change-password', component: ChangePasswordPage, title: 'Chanje modpas' },
  { path: 'clients', component: ClientsPage, title: 'Kliyan' },
  { path: 'client-registration', component: RegistrationPage, title: 'Anrejistreman Kliyan' },
  { path: '**', redirectTo: '' }
];
