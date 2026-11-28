CREATE PROCEDURE [dbo].[EditarVehiculo]
	@Id AS UNIQUEIDENTIFIER
	,@IdModelo AS UNIQUEIDENTIFIER
	,@Placa AS VARCHAR(MAX)
	,@Color AS VARCHAR(MAX)
	,@Anio AS INT
	,@Precio AS DECIMAL(18,0)
	,@CorreoPropietario AS VARCHAR(MAX)
	,@TelefonoPropietario AS VARCHAR(MAX)
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRANSACTION
		UPDATE [dbo].[Vehiculo]
		SET [IdModelo] = @IdModelo
			,[Placa] = @Placa
			,[Color] = @Color
			,[Anio] = @Anio
			,[Precio] = @Precio
			,[CorreoPropietario] = @CorreoPropietario
			,[TelefonoPropietario] = @TelefonoPropietario
		WHERE Id = @Id
		SELECT @Id
	COMMIT TRANSACTION
END
