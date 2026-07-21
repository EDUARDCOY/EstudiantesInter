import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Materia, Profesor, ProgramaCredito } from '../models/catalogo.models';

@Injectable({ providedIn: 'root' })
export class CatalogoService {
  constructor(private readonly http: HttpClient) {}

  getProgramas(): Observable<ProgramaCredito[]> {
    return this.http.get<ProgramaCredito[]>('/catalogo/programas');
  }

  getProfesores(): Observable<Profesor[]> {
    return this.http.get<Profesor[]>('/catalogo/profesores');
  }

  getMaterias(): Observable<Materia[]> {
    return this.http.get<Materia[]>('/catalogo/materias');
  }
}
