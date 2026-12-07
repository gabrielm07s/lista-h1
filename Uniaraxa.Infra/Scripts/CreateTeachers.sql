-- Execute no banco Uniaraxa antes de utilizar o repositório.
IF OBJECT_ID(N'dbo.Teachers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Teachers
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Teachers PRIMARY KEY,
        [Name] NVARCHAR(200) NOT NULL,
        Email NVARCHAR(320) NOT NULL,
        UrlLattes NVARCHAR(500) NOT NULL,
        DataAdmissao DATE NOT NULL
    );
END;
