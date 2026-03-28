USE [hospital]
GO

DECLARE	@return_value int

EXEC	@return_value = [dbo].[Actualizar_cita]
		@cod_cita = N'001',
		@fecha = '2026-01-01',
		@hora = '10:00:00',
		@idpaciente = N'A001',
		@idmedico = N'M001',
		@valor = '50000',
		@diagnostico = N'Z100',
		@nomacompanante = N'CAMILO',
		@activo = 1

SELECT	'Return Value' = @return_value

GO

select * from dbocitas
