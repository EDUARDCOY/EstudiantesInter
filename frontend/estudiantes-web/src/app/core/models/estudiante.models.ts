export interface EstudianteListado {
  id: number;
  documento: string;
  nombreCompleto: string;
  email: string;
  programaCredito: string;
}

export interface EstudianteMateria {
  materiaId: number;
  materiaNombre: string;
  materiaCodigo: string;
  creditos: number;
  profesorId: number;
  profesorNombre: string;
}

export interface EstudianteDetalle {
  id: number;
  documento: string;
  nombres: string;
  apellidos: string;
  email: string;
  fechaNacimiento?: string;
  programaCreditoId: number;
  programaCredito: string;
  fechaRegistro: string;
  materias: EstudianteMateria[];
  usuarioSistemaCreado?: boolean;
  usuarioAcceso?: string;
  passwordTemporal?: string;
}

export interface EstudianteRequest {
  documento: string;
  nombres: string;
  apellidos: string;
  email: string;
  fechaNacimiento?: string;
  programaCreditoId: number;
  materiaIds: number[];
}

export interface CompanerosPorMateria {
  materiaId: number;
  materiaNombre: string;
  companeros: string[];
}
