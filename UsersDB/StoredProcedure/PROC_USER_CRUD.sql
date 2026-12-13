CREATE PROCEDURE [dbo].[PROC_USER_CRUD]
	@Accion          CHAR(1),            -- C, R, U, D
    @Id              UNIQUEIDENTIFIER = NULL,
    @Nombre          NVARCHAR(100) = NULL,
    @FechaNacimiento DATE          = NULL,
    @Sexo            CHAR(1)       = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Accion = 'C'
    BEGIN
        INSERT INTO dbo.TBL_USER(Nombre, FechaNacimiento, Sexo)
        OUTPUT inserted.Id_User
        VALUES (@Nombre, @FechaNacimiento, @Sexo);
    END
    ELSE IF @Accion = 'R'
        SELECT Id_User, Nombre, FechaNacimiento, Sexo
        FROM dbo.TBL_USER
        WHERE @Id IS NULL OR Id_User = @Id
        ORDER BY Nombre;
    ELSE IF @Accion = 'U'
    BEGIN
        UPDATE dbo.TBL_USER
        SET Nombre = @Nombre, FechaNacimiento = @FechaNacimiento, Sexo = @Sexo
        WHERE Id_User = @Id;
        SELECT @@ROWCOUNT;
    END
    ELSE IF @Accion = 'D'
    BEGIN
        DELETE FROM dbo.TBL_USER WHERE Id_User  = @Id;
        SELECT @@ROWCOUNT;
    END
    ELSE
        THROW 50001, 'Accion no valida', 1;
END