-- =============================================================
-- DGOL AI - Schema iniziale
-- =============================================================

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE Users (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Username    NVARCHAR(100) NOT NULL UNIQUE,
        Email       NVARCHAR(255) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(512) NOT NULL,
        Role        NVARCHAR(50)  NOT NULL DEFAULT 'User',
        IsActive    BIT           NOT NULL DEFAULT 1,
        CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt   DATETIME2     NULL
    );
END

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Conversations' AND xtype='U')
BEGIN
    CREATE TABLE Conversations (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        UserId      INT           NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
        Title       NVARCHAR(500) NOT NULL,
        CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt   DATETIME2     NULL
    );

    CREATE INDEX IX_Conversations_UserId ON Conversations(UserId);
END

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Messages' AND xtype='U')
BEGIN
    CREATE TABLE Messages (
        Id             INT IDENTITY(1,1) PRIMARY KEY,
        ConversationId INT           NOT NULL REFERENCES Conversations(Id) ON DELETE CASCADE,
        Role           NVARCHAR(20)  NOT NULL CHECK (Role IN ('user','assistant','system')),
        Content        NVARCHAR(MAX) NOT NULL,
        TokensUsed     INT           NULL,
        CreatedAt      DATETIME2     NOT NULL DEFAULT GETUTCDATE()
    );

    CREATE INDEX IX_Messages_ConversationId ON Messages(ConversationId);
END
