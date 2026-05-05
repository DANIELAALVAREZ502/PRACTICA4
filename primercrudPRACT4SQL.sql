CREATE DATABASE BDPRACT4_6439050
GO

USE BDPRACT4_6439050
GO

CREATE TABLE Participantes(
Codigo varchar(25) primary key,
Nombres varchar(25),
Apellidos varchar(25),
Edad int
)
GO

INSERT INTO Participantes VALUES(1,'Alba','Castro',26)
INSERT INTO Participantes VALUES(2,'Mario','Abarca',25)
INSERT INTO Participantes VALUES(3,'Alberto','Granados',30)
INSERT INTO Participantes VALUES(4,'Itzel','Martinez',28)
GO
