import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { CatalogoService } from '../../core/services/catalogo.service';
import { Materia } from '../../core/models/catalogo.models';

@Component({
  selector: 'app-subjects-page',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule],
  templateUrl: './subjects-page.component.html',
  styleUrl: './subjects-page.component.scss',
})
export class SubjectsPageComponent implements OnInit {
  readonly displayedColumns = ['codigo', 'nombre', 'creditos', 'profesor'];
  materias: Materia[] = [];

  constructor(private readonly catalogoService: CatalogoService) {}

  ngOnInit(): void {
    this.catalogoService.getMaterias().subscribe((response) => {
      this.materias = response;
    });
  }
}
