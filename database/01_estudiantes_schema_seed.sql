-- =====================================================
-- Proyecto: Estudiantes
-- Motor: MySQL 8+
-- Base de datos: estudiantes
-- =====================================================

CREATE DATABASE IF NOT EXISTS estudiantes
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE estudiantes;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS usuarios_sistema;
DROP TABLE IF EXISTS estudiante_materias;
DROP TABLE IF EXISTS estudiantes;
DROP TABLE IF EXISTS materias;
DROP TABLE IF EXISTS profesores;
DROP TABLE IF EXISTS programas_credito;

SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE programas_credito (
  id INT NOT NULL AUTO_INCREMENT,
  nombre VARCHAR(120) NOT NULL,
  descripcion VARCHAR(500) NULL,
  creditos_requeridos INT NOT NULL,
  activo TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (id),
  UNIQUE KEY uq_programas_credito_nombre (nombre),
  CONSTRAINT chk_programas_credito_creditos CHECK (creditos_requeridos > 0)
) ENGINE=InnoDB;

CREATE TABLE profesores (
  id INT NOT NULL AUTO_INCREMENT,
  nombre_completo VARCHAR(150) NOT NULL,
  email VARCHAR(150) NOT NULL,
  activo TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (id),
  UNIQUE KEY uq_profesores_email (email)
) ENGINE=InnoDB;

CREATE TABLE materias (
  id INT NOT NULL AUTO_INCREMENT,
  codigo VARCHAR(20) NOT NULL,
  nombre VARCHAR(150) NOT NULL,
  creditos INT NOT NULL DEFAULT 3,
  profesor_id INT NOT NULL,
  activo TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (id),
  UNIQUE KEY uq_materias_codigo (codigo),
  UNIQUE KEY uq_materias_nombre (nombre),
  KEY ix_materias_profesor_id (profesor_id),
  CONSTRAINT fk_materias_profesores
    FOREIGN KEY (profesor_id)
    REFERENCES profesores(id)
    ON UPDATE RESTRICT
    ON DELETE RESTRICT,
  CONSTRAINT chk_materias_creditos CHECK (creditos = 3)
) ENGINE=InnoDB;

CREATE TABLE estudiantes (
  id INT NOT NULL AUTO_INCREMENT,
  documento VARCHAR(20) NOT NULL,
  nombres VARCHAR(120) NOT NULL,
  apellidos VARCHAR(120) NOT NULL,
  email VARCHAR(150) NOT NULL,
  fecha_nacimiento DATE NULL,
  programa_credito_id INT NOT NULL,
  fecha_registro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  activo TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (id),
  UNIQUE KEY uq_estudiantes_documento (documento),
  UNIQUE KEY uq_estudiantes_email (email),
  KEY ix_estudiantes_programa_credito_id (programa_credito_id),
  CONSTRAINT fk_estudiantes_programas_credito
    FOREIGN KEY (programa_credito_id)
    REFERENCES programas_credito(id)
    ON UPDATE RESTRICT
    ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE estudiante_materias (
  estudiante_id INT NOT NULL,
  materia_id INT NOT NULL,
  fecha_inscripcion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (estudiante_id, materia_id),
  KEY ix_estudiante_materias_materia_id (materia_id),
  CONSTRAINT fk_estudiante_materias_estudiantes
    FOREIGN KEY (estudiante_id)
    REFERENCES estudiantes(id)
    ON UPDATE RESTRICT
    ON DELETE CASCADE,
  CONSTRAINT fk_estudiante_materias_materias
    FOREIGN KEY (materia_id)
    REFERENCES materias(id)
    ON UPDATE RESTRICT
    ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE usuarios_sistema (
  id INT NOT NULL AUTO_INCREMENT,
  estudiante_id INT NULL,
  username VARCHAR(60) NOT NULL,
  nombre_completo VARCHAR(150) NOT NULL,
  email VARCHAR(150) NOT NULL,
  password_hash VARCHAR(500) NOT NULL,
  rol VARCHAR(50) NOT NULL DEFAULT 'Admin',
  activo TINYINT(1) NOT NULL DEFAULT 1,
  fecha_creacion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY uq_usuarios_sistema_estudiante_id (estudiante_id),
  UNIQUE KEY uq_usuarios_sistema_username (username),
  UNIQUE KEY uq_usuarios_sistema_email (email),
  CONSTRAINT fk_usuarios_sistema_estudiantes
    FOREIGN KEY (estudiante_id)
    REFERENCES estudiantes(id)
    ON UPDATE RESTRICT
    ON DELETE SET NULL
) ENGINE=InnoDB;

-- Regla de negocio: máximo 3 materias por estudiante.
DELIMITER $$

DROP TRIGGER IF EXISTS tr_estudiante_materias_before_insert_max3$$
CREATE TRIGGER tr_estudiante_materias_before_insert_max3
BEFORE INSERT ON estudiante_materias
FOR EACH ROW
BEGIN
  DECLARE v_count INT;

  SELECT COUNT(*)
    INTO v_count
  FROM estudiante_materias em
  WHERE em.estudiante_id = NEW.estudiante_id;

  IF v_count >= 3 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'No se permiten mas de 3 materias por estudiante.';
  END IF;
END$$

-- Regla de negocio: un estudiante no puede inscribir dos materias del mismo profesor.
DROP TRIGGER IF EXISTS tr_estudiante_materias_before_insert_profesor_unico$$
CREATE TRIGGER tr_estudiante_materias_before_insert_profesor_unico
BEFORE INSERT ON estudiante_materias
FOR EACH ROW
BEGIN
  DECLARE v_profesor_id INT;
  DECLARE v_conflict_count INT;

  SELECT m.profesor_id
    INTO v_profesor_id
  FROM materias m
  WHERE m.id = NEW.materia_id;

  SELECT COUNT(*)
    INTO v_conflict_count
  FROM estudiante_materias em
  INNER JOIN materias m ON m.id = em.materia_id
  WHERE em.estudiante_id = NEW.estudiante_id
    AND m.profesor_id = v_profesor_id;

  IF v_conflict_count > 0 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'No se permite inscribir dos materias con el mismo profesor.';
  END IF;
END$$

DELIMITER ;

-- Seeds
INSERT INTO programas_credito (nombre, descripcion, creditos_requeridos)
VALUES
  ('Ingenieria de Software', 'Programa orientado a desarrollo de soluciones empresariales.', 120),
  ('Analitica de Datos', 'Programa orientado a modelado y ciencia de datos.', 120),
  ('Ciberseguridad', 'Programa orientado a proteccion de infraestructura y aplicaciones.', 120);

INSERT INTO profesores (nombre_completo, email)
VALUES
  ('Laura Torres', 'laura.torres@instituto.edu.co'),
  ('Andres Rojas', 'andres.rojas@instituto.edu.co'),
  ('Camila Pineda', 'camila.pineda@instituto.edu.co'),
  ('Carlos Mendoza', 'carlos.mendoza@instituto.edu.co'),
  ('Diana Prieto', 'diana.prieto@instituto.edu.co');

-- 10 materias, 3 creditos cada una, 5 profesores x 2 materias
INSERT INTO materias (codigo, nombre, creditos, profesor_id)
VALUES
  ('MAT-001', 'Arquitectura de Software', 3, 1),
  ('MAT-002', 'Patrones de Diseno', 3, 1),
  ('MAT-003', 'Bases de Datos Avanzadas', 3, 2),
  ('MAT-004', 'APIs Empresariales', 3, 2),
  ('MAT-005', 'Machine Learning Aplicado', 3, 3),
  ('MAT-006', 'Visualizacion de Datos', 3, 3),
  ('MAT-007', 'Seguridad en Aplicaciones Web', 3, 4),
  ('MAT-008', 'Pentesting Basico', 3, 4),
  ('MAT-009', 'Gestion de Proyectos TI', 3, 5),
  ('MAT-010', 'Metodologias Agiles', 3, 5);

-- Datos iniciales de estudiantes (opcional para pruebas)
INSERT INTO estudiantes (documento, nombres, apellidos, email, fecha_nacimiento, programa_credito_id)
VALUES
  ('1001001001', 'Sofia', 'Lagos', 'sofia.lagos@correo.com', '2002-03-10', 1),
  ('1001001002', 'Mateo', 'Ibarra', 'mateo.ibarra@correo.com', '2001-08-22', 2),
  ('1001001003', 'Valeria', 'Nino', 'valeria.nino@correo.com', '2003-01-14', 3);

INSERT INTO estudiante_materias (estudiante_id, materia_id)
VALUES
  (1, 1), (1, 3), (1, 5),
  (2, 2), (2, 4), (2, 9),
  (3, 6), (3, 8), (3, 10);
