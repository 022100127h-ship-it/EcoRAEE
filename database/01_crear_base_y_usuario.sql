-- =====================================================================
--  EcoRAEE UAC - Script de creación de base de datos y usuario
--  Ejecutar UNA vez conectado como root (p. ej. desde MySQL Workbench).
--  Universidad Andina del Cusco - Ing. de Sistemas
-- =====================================================================

-- 1) Base de datos
CREATE DATABASE IF NOT EXISTS ecoraee_uac
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

-- 2) Usuario de la aplicación
CREATE USER IF NOT EXISTS 'ecoraee'@'localhost' IDENTIFIED BY 'EcoRAEE2026';

-- 3) Permisos sobre la base
GRANT ALL PRIVILEGES ON ecoraee_uac.* TO 'ecoraee'@'localhost';
FLUSH PRIVILEGES;

-- Las TABLAS las crea automáticamente la aplicación (EF Core) al iniciar,
-- aplicando la migración 'InitialCreate'. No es necesario crearlas a mano.
