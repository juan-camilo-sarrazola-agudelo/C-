create database hospital
-- se pone en la base de datos 
use hospital
--- vamos a crear la tabla citas 
	create table citas(
		cod_cita nvarchar(10) primary key,
		fecha date,
		hora time(7),
		idpacinte nvarchar(10),
		idmedico nvarchar(10),
		valor int,
		diagnostico nvarchar (max),
		nomacompanante nvarchar(50),
		activo bit)

		--- vamos a crear la tabla medico

		create table Medico(
			idmedico nvarchar(10) primary key,
			nom_medico nvarchar(50),
			especialidad nvarchar(30),
			tel_medico nvarchar(10),
			activo bit )

		--- vamos a crear la tabla paciente 

		create table paciente(
			idpacinte nvarchar(10) primary key,
			tip_doc nvarchar(20),
			nom_paciente nvarchar(50),
			dir_paciente nvarchar(50),
			tel_paciente nvarchar(10),
			cel_paciente nvarchar(10),
			activo bit)
       
	  