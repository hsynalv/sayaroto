-- Mail Ayarları Tablosu
-- Bu script'i SQL Server Management Studio'da çalıştırarak MailSettings tablosunu oluşturun

USE [SayarOto]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MailSettings]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MailSettings](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [SmtpHost] [nvarchar](255) NULL,
        [SmtpPort] [nvarchar](10) NULL,
        [SmtpEnableSsl] [bit] NOT NULL DEFAULT(1),
        [SmtpUser] [nvarchar](255) NULL,
        [SmtpPassword] [nvarchar](255) NULL,
        [SmtpFrom] [nvarchar](255) NULL,
        [SmtpTo] [nvarchar](255) NULL,
        [addDateTime] [datetime] NOT NULL DEFAULT(GETDATE()),
        [updateDateTime] [datetime] NULL,
        CONSTRAINT [PK_MailSettings] PRIMARY KEY CLUSTERED ([ID] ASC)
    ) ON [PRIMARY]
    
    PRINT 'MailSettings tablosu başarıyla oluşturuldu.'
END
ELSE
BEGIN
    PRINT 'MailSettings tablosu zaten mevcut.'
END
GO

