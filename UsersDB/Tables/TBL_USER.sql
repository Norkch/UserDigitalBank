CREATE TABLE [dbo].[TBL_USER]
(
	Id_User         UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Usuario_Id DEFAULT NEWID() CONSTRAINT PK_Usuario PRIMARY KEY NONCLUSTERED,
    Nombre          NVARCHAR(100) NOT NULL,
    FechaNacimiento DATE          NOT NULL,
    Sexo            CHAR(1)       NOT NULL CONSTRAINT CK_Usuario_Sexo CHECK (Sexo IN ('M','F'))
);
GO
CREATE CLUSTERED INDEX IX_User_Nombre ON [dbo].[TBL_USER](Nombre);
