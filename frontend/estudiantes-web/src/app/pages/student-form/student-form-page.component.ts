import { Component, OnInit } from '@angular/core';
import { CommonModule, formatDate } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { combineLatest } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CatalogoService } from '../../core/services/catalogo.service';
import { AuthService } from '../../core/services/auth.service';
import { EstudiantesService } from '../../core/services/estudiantes.service';
import { Materia, ProgramaCredito } from '../../core/models/catalogo.models';
import { EstudianteRequest } from '../../core/models/estudiante.models';

@Component({
  selector: 'app-student-form-page',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule,
  ],
  templateUrl: './student-form-page.component.html',
  styleUrl: './student-form-page.component.scss',
})
export class StudentFormPageComponent implements OnInit {
  studentId?: number;
  isEditMode = false;
  programas: ProgramaCredito[] = [];
  materias: Materia[] = [];

  readonly form = this.fb.nonNullable.group({
    documento: ['', [Validators.required, Validators.maxLength(20)]],
    nombres: ['', [Validators.required, Validators.maxLength(120)]],
    apellidos: ['', [Validators.required, Validators.maxLength(120)]],
    email: [
      '',
      [Validators.required, Validators.email, Validators.maxLength(150)],
    ],
    fechaNacimiento: this.fb.control<Date | null>(null),
    programaCreditoId: [0, [Validators.required, Validators.min(1)]],
    materiaIds: this.fb.nonNullable.control<number[]>([]),
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly snackBar: MatSnackBar,
    private readonly authService: AuthService,
    private readonly catalogoService: CatalogoService,
    private readonly estudiantesService: EstudiantesService,
  ) {}

  ngOnInit(): void {
    const paramId = Number(this.route.snapshot.paramMap.get('id'));
    this.studentId =
      Number.isFinite(paramId) && paramId > 0 ? paramId : undefined;
    this.isEditMode = !!this.studentId;

    combineLatest([
      this.catalogoService.getProgramas(),
      this.catalogoService.getMaterias(),
    ]).subscribe(([programas, materias]) => {
      this.programas = programas;
      this.materias = materias;
      this.updateMateriaErrors(this.form.controls.materiaIds.value);

      if (this.studentId) {
        this.loadStudent(this.studentId);
      }
    });

    this.form.controls.materiaIds.valueChanges.subscribe((values) => {
      this.updateMateriaErrors(values);
    });
  }

  get subjectRuleError(): string | null {
    if (this.form.controls.materiaIds.hasError('required')) {
      return 'Debe seleccionar al menos una materia.';
    }

    if (this.form.controls.materiaIds.hasError('maxMaterias')) {
      return 'Solo puede seleccionar máximo 3 materias.';
    }

    if (this.form.controls.materiaIds.hasError('sameProfesor')) {
      return 'No puede seleccionar dos materias dictadas por el mismo profesor.';
    }

    return null;
  }

  onMateriaSelectionChange(values: number[]): void {
    this.form.controls.materiaIds.setValue(values);
    this.form.controls.materiaIds.markAsTouched();
    this.updateMateriaErrors(values);
  }

  save(): void {
    this.form.markAllAsTouched();
    this.updateMateriaErrors(this.form.controls.materiaIds.value);

    if (this.subjectRuleError) {
      this.snackBar.open(this.subjectRuleError, 'Cerrar', {
        duration: 4000,
        horizontalPosition: 'right',
        verticalPosition: 'top',
        panelClass: ['snackbar-error'],
      });
      return;
    }

    if (this.form.invalid) {
      this.snackBar.open(
        'Revisa los campos obligatorios del formulario.',
        'Cerrar',
        {
          duration: 3500,
          horizontalPosition: 'right',
          verticalPosition: 'top',
          panelClass: ['snackbar-error'],
        },
      );
      return;
    }

    const payload: EstudianteRequest = {
      ...this.form.getRawValue(),
      fechaNacimiento:
        this.formatDateForApi(this.form.controls.fechaNacimiento.value) ||
        undefined,
    };

    const request$ =
      this.isEditMode && this.studentId
        ? this.estudiantesService.update(this.studentId, payload)
        : this.estudiantesService.create(payload);

    request$.subscribe((response) => {
      if (this.isEditMode) {
        this.snackBar.open('Estudiante actualizado correctamente.', 'Cerrar', {
          duration: 3000,
          horizontalPosition: 'right',
          verticalPosition: 'top',
        });

        this.router.navigate(['/estudiantes', response.id]);
        return;
      }

      if (!this.authService.isAuthenticated) {
        const usuario = response.usuarioAcceso ?? response.documento;
        const password = response.passwordTemporal ?? 'Estudiante123*';

        this.snackBar.open(
          `Registro exitoso. Tu usuario es ${usuario} y tu contraseña inicial es ${password}`,
          'Cerrar',
          {
            duration: 9000,
            horizontalPosition: 'right',
            verticalPosition: 'top',
          },
        );

        this.router.navigate(['/login']);
        return;
      }

      this.snackBar.open('Estudiante creado correctamente.', 'Cerrar', {
        duration: 3000,
        horizontalPosition: 'right',
        verticalPosition: 'top',
      });

      this.router.navigate(['/estudiantes', response.id]);
    });
  }

  private loadStudent(id: number): void {
    this.estudiantesService.getById(id).subscribe((detail) => {
      this.form.patchValue({
        documento: detail.documento,
        nombres: detail.nombres,
        apellidos: detail.apellidos,
        email: detail.email,
        fechaNacimiento: detail.fechaNacimiento
          ? new Date(`${detail.fechaNacimiento}T00:00:00`)
          : null,
        programaCreditoId: detail.programaCreditoId,
        materiaIds: detail.materias.map((m) => m.materiaId),
      });
      this.updateMateriaErrors(this.form.controls.materiaIds.value);
    });
  }

  private updateMateriaErrors(materiaIds: number[]): void {
    const errors: ValidationErrors = {};

    if (!materiaIds.length) {
      errors['required'] = true;
    }

    if (materiaIds.length > 3) {
      errors['maxMaterias'] = true;
    }

    if (this.hasDuplicatedProfessor(materiaIds)) {
      errors['sameProfesor'] = true;
    }

    this.form.controls.materiaIds.setErrors(
      Object.keys(errors).length ? errors : null,
    );
  }

  private hasDuplicatedProfessor(materiaIds: number[]): boolean {
    const selectedMaterias = this.materias.filter((m) =>
      materiaIds.includes(m.id),
    );
    const professorIds = selectedMaterias.map((m) => m.profesorId);
    return new Set(professorIds).size !== professorIds.length;
  }

  private formatDateForApi(value: Date | null): string | null {
    if (!value) {
      return null;
    }

    return formatDate(value, 'yyyy-MM-dd', 'en-US');
  }
}
