import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { EstudiantesService } from '../../core/services/estudiantes.service';
import {
  CompanerosPorMateria,
  EstudianteDetalle,
} from '../../core/models/estudiante.models';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-student-detail-page',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatChipsModule,
    MatIconModule,
  ],
  templateUrl: './student-detail-page.component.html',
  styleUrl: './student-detail-page.component.scss',
})
export class StudentDetailPageComponent implements OnInit {
  student?: EstudianteDetalle;
  companeros: CompanerosPorMateria[] = [];

  constructor(
    private readonly route: ActivatedRoute,
    private readonly authService: AuthService,
    private readonly estudiantesService: EstudiantesService,
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      return;
    }

    this.estudiantesService.getById(id).subscribe((response) => {
      this.student = response;
    });

    this.estudiantesService.getCompaneros(id).subscribe((response) => {
      this.companeros = response;
    });
  }

  get canEdit(): boolean {
    return this.authService.isAdmin;
  }

  get backLink(): string[] {
    if (this.authService.isAdmin) {
      return ['/estudiantes'];
    }

    return ['/'];
  }

  get backLabel(): string {
    return this.authService.isAdmin ? 'Volver' : 'Dashboard';
  }
}
