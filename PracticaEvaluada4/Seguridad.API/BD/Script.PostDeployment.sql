IF NOT EXISTS (SELECT 1 FROM [dbo].[Perfiles] WHERE [Id] = 1)
BEGIN
	INSERT INTO [dbo].[Perfiles] ([Id], [Nombre], [FechaCreacion]) VALUES (1, 'Administrador', GETDATE());
END
