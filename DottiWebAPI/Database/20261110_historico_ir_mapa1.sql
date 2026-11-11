-- Aplicar no banco principal antes de publicar a API atualizada.
-- Mapas fechados existentes recebem as faixas atuais como aproximação,
-- identificada por IR_FAIXAS_ESTIMADAS = 1. O histórico real não é conhecido.
SET XACT_ABORT ON;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH('dbo.MAPA1', 'IR_FAIXAS') IS NULL
        ALTER TABLE dbo.MAPA1 ADD IR_FAIXAS nvarchar(max) NULL;

    IF COL_LENGTH('dbo.MAPA1', 'IR_FAIXAS_ESTIMADAS') IS NULL
        ALTER TABLE dbo.MAPA1 ADD IR_FAIXAS_ESTIMADAS bit NULL;

    -- Compilação dinâmica permite referenciar colunas criadas neste mesmo lote.
    EXEC sp_executesql N'
        DECLARE @Faixas nvarchar(max) =
            (SELECT CODPROVISAO, VALOR, PERCENTUAL, DATA
             FROM dbo.CPROVISOESVALORES WITH (HOLDLOCK)
             ORDER BY DATA, VALOR, CODPROVISAO
             FOR JSON PATH);

        UPDATE dbo.MAPA1
        SET IR_FAIXAS = COALESCE(@Faixas, N''[]''),
            IR_FAIXAS_ESTIMADAS = 1
        WHERE FECHADO = 1 AND IR_FAIXAS IS NULL;
    ';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
