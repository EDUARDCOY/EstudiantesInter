export interface ProgramaCredito {
  id: number;
  nombre: string;
  creditosRequeridos: number;
}

export interface Profesor {
  id: number;
  nombreCompleto: string;
  email: string;
}

export interface Materia {
  id: number;
  codigo: string;
  nombre: string;
  creditos: number;
  profesorId: number;
  profesorNombre: string;
}
