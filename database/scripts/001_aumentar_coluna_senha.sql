/*
  001 - Aumenta TB_LOGIN_USER.LOGIN_USER_PASSWORD de varchar(40) para varchar(200).

  Necessário para gravar os hashes PBKDF2 (~85 caracteres) gerados pela API quando
  Seguranca:MigrarSenhasLegadas = true. Idempotente: pode ser executado mais de uma vez.
  Sem perda de dados (só aumenta o tamanho).

  Execute ANTES de publicar a versão da API com a migração de senhas habilitada.
*/
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.TB_LOGIN_USER', 'LOGIN_USER_PASSWORD') < 200
BEGIN
    ALTER TABLE dbo.TB_LOGIN_USER ALTER COLUMN LOGIN_USER_PASSWORD varchar(200) NOT NULL;
    PRINT 'LOGIN_USER_PASSWORD alterada para varchar(200).';
END
ELSE
    PRINT 'LOGIN_USER_PASSWORD já possui 200 caracteres ou mais. Nada a fazer.';

COMMIT TRANSACTION;

-- Acompanhamento da migração: usuários que ainda estão com a senha no formato legado.
SELECT COUNT(*) AS UsuariosComSenhaLegada
FROM dbo.TB_LOGIN_USER
WHERE LOGIN_USER_PASSWORD NOT LIKE 'PBKDF2$%';
