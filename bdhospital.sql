create database hospital
---se pone en uso la base de dato
use hospital
---vamos a crear la tabla citas
create table dbocitas(
cod_c(10)primary key,
fecha date,
hora time(7),
idpaciente nvarchar(10),
idmedico nvarchar(10),
valor int,
diagnostico nvarchar(max),
nomacompanante nvarchar(50),
activo bit)
--vamos a crear la tabla medico
create table dbomedico(
Id_medico nvarchar(10) primary key,
nommedico nvarchar(50),
especialidad nvarchar(30),
tel_medico nvarchar(10),
activo bit)

--- vamos a crear el procedimiento para almacenar y actualizar el estado de una cita

create proc Actualizar_cita

@cod_cita nvarchar(10),
@fecha date,
@hora time(7),
@idpaciente nvarchar(10),
@idmedico nvarchar(10),
@valor int,
@diagnostico nvarchar(MAX),
@nomacompanante nvarchar(50),
@activo bit
AS

insert into dbocitas(cod_cita,fecha,hora,idpaciente,idmedico,valor,diagnostico,nomacompanante,activo)

values(@cod_cita,@fecha,@hora,@idpaciente,@idmedico,@valor,@diagnostico,@nomacompanante,@activo)


-- vamos a crear el procedimiento para almacenar y actualizar el estado de una medicos

create proc Actualizar_medico

@Id_medico nvarchar(10),
@nommedico nvarchar(50),
@especialidad nvarchar(30),
@tel_medico nvarchar(10),
@activo bit
AS

insert into dbomedico(Id_medico,nommedico,especialidad,tel_medico,activo)
values(@Id_medico,@nommedico,@especialidad,@tel_medico,@activo)

--- ---------------------------------------------------------------------------------

create procedure anular_cita

@pdcod_cita nvarchar(10)
as

update dbocitas set activo=0 where cod_cita=@pdcod_cita



DROP PROCEDURE anular_cita;
GO

CREATE PROCEDURE anular_cita
@pdcod_cita NVARCHAR(10)
AS
BEGIN
    UPDATE dbocitas 
    SET activo = 0 
    WHERE cod_cita = @pdcod_cita
END

------------------------------------------------

CREATE PROC dbo.Consultar_cita
    @cod_cita NVARCHAR(10)
AS
BEGIN
    SELECT
        cod_cita,
        fecha,
        hora,
        idpaciente,
        idmedico,
        valor,
        diagnostico,
        nomacompanante,
        activo,
    FROM dbocitas
    WHERE cod_cita = @cod_cita;
END


select * from dbocitas