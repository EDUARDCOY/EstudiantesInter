import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { EstudianteListado } from '../../core/models/estudiante.models';
import { EstudiantesService } from '../../core/services/estudiantes.service';
import { ConfirmDialogComponent } from '../../shared/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-students-list-page',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatTableModule,
    MatTooltipModule,
  ],
  templateUrl: './students-list-page.component.html',
  styleUrl: './students-list-page.component.scss',
})
export class StudentsListPageComponent implements OnInit {
  readonly displayedColumns = [
    'documento',
    'nombre',
    'email',
    'programa',
    'acciones',
  ];
  estudiantes: EstudianteListado[] = [];

  constructor(
    private readonly estudiantesService: EstudiantesService,
    private readonly dialog: MatDialog,
    private readonly snackBar: MatSnackBar,
    private readonly router: Router,
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.estudiantesService.getAll().subscribe((response) => {
      this.estudiantes = response;
    });
  }

  openDeleteDialog(item: EstudianteListado): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '420px',
      data: {
        title: 'Eliminar estudiante',
        message: `Se eliminará el registro de ${item.nombreCompleto}. Esta acción no se puede deshacer.`,
      },
    });

    dialogRef.afterClosed().subscribe((confirm) => {
      if (!confirm) {
        return;
      }

      this.estudiantesService.delete(item.id).subscribe(() => {
        this.snackBar.open('Estudiante eliminado correctamente.', 'Cerrar', {
          duration: 3000,
          horizontalPosition: 'right',
          verticalPosition: 'top',
        });
        this.loadData();
      });
    });
  }

  goToDetail(id: number): void {
    this.router.navigate(['/estudiantes', id]);
  }
}
