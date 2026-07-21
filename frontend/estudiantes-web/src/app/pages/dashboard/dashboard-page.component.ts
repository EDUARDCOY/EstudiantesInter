import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { forkJoin } from 'rxjs';
import { CatalogoService } from '../../core/services/catalogo.service';
import { EstudiantesService } from '../../core/services/estudiantes.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule],
  templateUrl: './dashboard-page.component.html',
  styleUrl: './dashboard-page.component.scss',
})
export class DashboardPageComponent implements OnInit {
  totalEstudiantes = 0;
  totalMaterias = 0;
  totalProfesores = 0;

  constructor(
    private readonly estudiantesService: EstudiantesService,
    private readonly catalogoService: CatalogoService,
  ) {}

  ngOnInit(): void {
    forkJoin({
      estudiantes: this.estudiantesService.getAll(),
      materias: this.catalogoService.getMaterias(),
      profesores: this.catalogoService.getProfesores(),
    }).subscribe(({ estudiantes, materias, profesores }) => {
      this.totalEstudiantes = estudiantes.length;
      this.totalMaterias = materias.length;
      this.totalProfesores = profesores.length;
    });
  }
}
