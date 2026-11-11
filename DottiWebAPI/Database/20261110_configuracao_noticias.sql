-- Preferências individuais da seção de notícias.
IF OBJECT_ID(N'dbo.ConfiguracaoNoticias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ConfiguracaoNoticias (
        CodUsuario nvarchar(50) NOT NULL PRIMARY KEY,
        Exibir bit NOT NULL,
        Categorias nvarchar(200) NOT NULL
    );
END;
