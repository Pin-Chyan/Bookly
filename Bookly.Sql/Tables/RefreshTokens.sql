CREATE TABLE [RefreshTokens] (
    [pkRefreshTokenId]  BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkUserId]          BIGINT          NOT NULL FOREIGN KEY REFERENCES [Users]([pkUserId]),
    [Token]             VARCHAR(500)    NOT NULL,
    [ExpiresAt]         DATETIME        NOT NULL,
    [CreatedAt]         DATETIME        DEFAULT GETDATE(),
    [IsRevoked]         BIT             NOT NULL DEFAULT 0
);
