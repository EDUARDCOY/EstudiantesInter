import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  CompanerosPorMateria,
  EstudianteDetalle,
  EstudianteListado,
  EstudianteRequest,
} from '../models/estudiante.models';

@Injectable({ providedIn: 'root' })
export class EstudiantesService {
  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<EstudianteListado[]> {
    return this.http.get<EstudianteListado[]>('/estudiantes');
  }

  getById(id: number): Observable<EstudianteDetalle> {
    return this.http.get<EstudianteDetalle>(`/estudiantes/${id}`);
  }

  create(payload: EstudianteRequest): Observable<EstudianteDetalle> {
    return this.http.post<EstudianteDetalle>('/estudiantes', payload);
  }

  update(
    id: number,
    payload: EstudianteRequest,
  ): Observable<EstudianteDetalle> {
    return this.http.put<EstudianteDetalle>(`/estudiantes/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`/estudiantes/${id}`);
  }

  getCompaneros(id: number): Observable<CompanerosPorMateria[]> {
    return this.http.get<CompanerosPorMateria[]>(
      `/estudiantes/${id}/companeros`,
    );
  }
}
