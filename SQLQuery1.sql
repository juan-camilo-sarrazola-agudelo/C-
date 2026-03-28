USE [hospital]
GO

DECLARE	@return_value int

EXEC	@return_value = [dbo].[Actualizar_medico]
		@Id_medico = N'A123',
		@nommedico = N'juan',
		@especialidad = N'terapia',
		@tel_medico = N'3105458578',
		@activo = 1

SELECT	'Return Value' = @return_value

GO

select * from dbo.dbomedico 