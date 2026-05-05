USE ControlAcademicoPRACT4_6439050
GO

INSERT INTO Alumno VALUES 
('1','Juan','Carlos','Perez','Lopez',20,'San Salvador'),
('2','Ana','Maria','Gomez','Ruiz',22,'Santa Ana'),
('3','Luis','Alberto','Martinez','Diaz',19,'La Libertad'),
('4','Sofia','Elena','Hernandez','Torres',21,'San Miguel'),
('5','Diego','Andrés','Flores','Castillo',23,'Usulután');

INSERT INTO Materia VALUES 
('M1','Matemática I',4,'Ninguno'),
('M2','Tecnologia I',5,'Matemática'),
('M3','Informatica',5,'Programación'),
('M4','Lenguaje',4,'Leer y escribir'),
('M5','Ingles',4,'Ninguno');

select * from Materia
select * from Alumno