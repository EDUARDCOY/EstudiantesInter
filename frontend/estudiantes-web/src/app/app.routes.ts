import { Routes } from '@angular/router';
import { adminGuard } from './core/guards/admin.guard';
import { authGuard } from './core/guards/auth.guard';
import { DashboardPageComponent } from './pages/dashboard/dashboard-page.component';
import { LoginPageComponent } from './pages/login/login-page.component';
import { StudentDetailPageComponent } from './pages/student-detail/student-detail-page.component';
import { StudentFormPageComponent } from './pages/student-form/student-form-page.component';
import { StudentsListPageComponent } from './pages/students-list/students-list-page.component';
import { SubjectsPageComponent } from './pages/subjects/subjects-page.component';

export const routes: Routes = [
  { path: 'login', component: LoginPageComponent },
  { path: '', component: DashboardPageComponent, canActivate: [authGuard] },
  {
    path: 'estudiantes',
    component: StudentsListPageComponent,
    canActivate: [adminGuard],
  },
  { path: 'estudiantes/nuevo', component: StudentFormPageComponent },
  {
    path: 'estudiantes/:id',
    component: StudentDetailPageComponent,
    canActivate: [authGuard],
  },
  {
    path: 'estudiantes/:id/editar',
    component: StudentFormPageComponent,
    canActivate: [adminGuard],
  },
  {
    path: 'materias',
    component: SubjectsPageComponent,
    canActivate: [authGuard],
  },
  { path: '**', redirectTo: '' },
];
