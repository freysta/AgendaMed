CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
CREATE TABLE `Medicos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nome` varchar(100) NOT NULL,
    `Crm` longtext NOT NULL,
    `Especialidade` varchar(50) NOT NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Pacientes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nome` varchar(100) NOT NULL,
    `Cpf` longtext NOT NULL,
    `Email` varchar(100) NOT NULL,
    `Telefone` longtext NOT NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Consultas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `DataHora` datetime(6) NOT NULL,
    `Observacoes` varchar(500) NULL,
    `PacienteId` int NOT NULL,
    `MedicoId` int NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Consultas_Medicos_MedicoId` FOREIGN KEY (`MedicoId`) REFERENCES `Medicos` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Consultas_Pacientes_PacienteId` FOREIGN KEY (`PacienteId`) REFERENCES `Pacientes` (`Id`) ON DELETE RESTRICT
);

CREATE INDEX `IX_Consultas_MedicoId` ON `Consultas` (`MedicoId`);

CREATE INDEX `IX_Consultas_PacienteId` ON `Consultas` (`PacienteId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261201024440_CriacaoInicial', '10.0.12');

COMMIT;

