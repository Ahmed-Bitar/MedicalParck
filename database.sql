IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [IsDeleted] bit NOT NULL,
        [Gender] nvarchar(max) NOT NULL,
        [UserType] nvarchar(max) NOT NULL,
        [PhoneNumber] nvarchar(max) NOT NULL,
        [Discriminator] nvarchar(21) NOT NULL,
        [Type] int NULL,
        [Department] int NULL,
        [Specialty] int NULL,
        [Salery] int NULL,
        [PatientID] int NULL,
        [ConditionJoind] nvarchar(max) NULL,
        [JoindedTime] datetimeoffset NULL,
        [Salary] int NULL,
        [HistoryOfIllness] nvarchar(max) NULL,
        [Age] int NULL,
        [Adres] nvarchar(max) NULL,
        [BloodType] int NULL,
        [MedicalCondition] nvarchar(max) NULL,
        [DiseaseName] nvarchar(max) NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [Reports] (
        [Id] int NOT NULL IDENTITY,
        [Description] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UserName] nvarchar(max) NOT NULL,
        [ReportTypes] int NOT NULL,
        [PatientReport] int NOT NULL,
        [StaffReport] int NOT NULL,
        [ManagementReport] int NOT NULL,
        [EmergencyReport] int NOT NULL,
        [VisitorReport] int NOT NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_Reports] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [Rooms] (
        [Id] int NOT NULL IDENTITY,
        [RoomName] nvarchar(max) NOT NULL,
        [RoomType] int NOT NULL,
        [PatientRoomSection] int NOT NULL,
        [OperatingRoomSection] int NOT NULL,
        [EmergencyRoomSection] int NOT NULL,
        [IntensiveCareUnitSection] int NOT NULL,
        [ExaminationRoomSection] int NOT NULL,
        [DeliveryRoomSection] int NOT NULL,
        [SterilizationRoomSection] int NOT NULL,
        [WaitingRoomSection] int NOT NULL,
        [ConsultationRoomSection] int NOT NULL,
        [RecoveryRoomSection] int NOT NULL,
        [IsAvailable] bit NOT NULL,
        [IsSterile] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Rooms] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [Appointments] (
        [Id] int NOT NULL IDENTITY,
        [DoctorName] nvarchar(max) NOT NULL,
        [PatientName] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ClosedDate] datetime2 NULL,
        [Rendezvous] datetime2 NOT NULL,
        [Sickness] nvarchar(max) NOT NULL,
        [DoctorId] int NOT NULL,
        [PatientId] int NOT NULL,
        CONSTRAINT [PK_Appointments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Appointments_AspNetUsers_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Appointments_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [DoctorPatient] (
        [DoctorsId] int NOT NULL,
        [PatientsId] int NOT NULL,
        CONSTRAINT [PK_DoctorPatient] PRIMARY KEY ([DoctorsId], [PatientsId]),
        CONSTRAINT [FK_DoctorPatient_AspNetUsers_DoctorsId] FOREIGN KEY ([DoctorsId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_DoctorPatient_AspNetUsers_PatientsId] FOREIGN KEY ([PatientsId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [Invoices] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [DoctorId] int NOT NULL,
        [Date] datetime2 NOT NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [Notes] nvarchar(max) NULL,
        CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Invoices_AspNetUsers_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_Invoices_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [MedicalRecords] (
        [Id] int NOT NULL IDENTITY,
        [DoctorName] nvarchar(max) NOT NULL,
        [PationName] nvarchar(max) NOT NULL,
        [Medicals] nvarchar(max) NOT NULL,
        [PatientId] int NOT NULL,
        [DoctorId] int NOT NULL,
        CONSTRAINT [PK_MedicalRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MedicalRecords_AspNetUsers_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_MedicalRecords_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [SurgicalOperation] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [OperationStartTime] datetime2 NOT NULL,
        [DurationInMinutes] int NOT NULL,
        [CreatedByAdminName] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [CostOfOperation] int NOT NULL,
        [PatientId] int NOT NULL,
        [DoctorId] int NOT NULL,
        [NurseId] int NOT NULL,
        [RoomId] int NOT NULL,
        [PatientName] nvarchar(max) NOT NULL,
        [DoctorName] nvarchar(max) NOT NULL,
        [NurseName] nvarchar(max) NOT NULL,
        [RoomName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [IsPatientDischarged] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        [Discriminator] nvarchar(21) NOT NULL,
        [PatientId1] int NULL,
        [BirthWeight] int NULL,
        [BirthLength] int NULL,
        [NewbornCondition] int NULL,
        [FatherName] nvarchar(max) NULL,
        CONSTRAINT [PK_SurgicalOperation] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SurgicalOperation_AspNetUsers_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_SurgicalOperation_AspNetUsers_NurseId] FOREIGN KEY ([NurseId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_SurgicalOperation_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_SurgicalOperation_AspNetUsers_PatientId1] FOREIGN KEY ([PatientId1]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_SurgicalOperation_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [Prescriptions] (
        [Id] int NOT NULL IDENTITY,
        [PatientName] nvarchar(max) NOT NULL,
        [DoctorName] nvarchar(max) NOT NULL,
        [Sickness] nvarchar(max) NOT NULL,
        [MedicalsName] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [AppointmentId] int NOT NULL,
        [DoctorID] int NOT NULL,
        [PatientID] int NOT NULL,
        CONSTRAINT [PK_Prescriptions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Prescriptions_Appointments_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Appointments] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Prescriptions_AspNetUsers_DoctorID] FOREIGN KEY ([DoctorID]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prescriptions_AspNetUsers_PatientID] FOREIGN KEY ([PatientID]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE TABLE [PatientConditionAfterSurgerys] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [SurgicalOperationId] int NOT NULL,
        [Date] datetime2 NOT NULL,
        [Status] int NOT NULL,
        [Notes] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_PatientConditionAfterSurgerys] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PatientConditionAfterSurgerys_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PatientConditionAfterSurgerys_SurgicalOperation_SurgicalOperationId] FOREIGN KEY ([SurgicalOperationId]) REFERENCES [SurgicalOperation] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_Appointments_DoctorId] ON [Appointments] ([DoctorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_Appointments_PatientId] ON [Appointments] ([PatientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_DoctorPatient_PatientsId] ON [DoctorPatient] ([PatientsId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_Invoices_DoctorId] ON [Invoices] ([DoctorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_Invoices_PatientId] ON [Invoices] ([PatientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_MedicalRecords_DoctorId] ON [MedicalRecords] ([DoctorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_MedicalRecords_PatientId] ON [MedicalRecords] ([PatientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_PatientConditionAfterSurgerys_PatientId] ON [PatientConditionAfterSurgerys] ([PatientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_PatientConditionAfterSurgerys_SurgicalOperationId] ON [PatientConditionAfterSurgerys] ([SurgicalOperationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Prescriptions_AppointmentId] ON [Prescriptions] ([AppointmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_Prescriptions_DoctorID] ON [Prescriptions] ([DoctorID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_Prescriptions_PatientID] ON [Prescriptions] ([PatientID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_SurgicalOperation_DoctorId] ON [SurgicalOperation] ([DoctorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_SurgicalOperation_NurseId] ON [SurgicalOperation] ([NurseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_SurgicalOperation_PatientId] ON [SurgicalOperation] ([PatientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_SurgicalOperation_PatientId1] ON [SurgicalOperation] ([PatientId1]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    CREATE INDEX [IX_SurgicalOperation_RoomId] ON [SurgicalOperation] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260612222912_InitialBaseline'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260612222912_InitialBaseline', N'9.0.4');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231125207_aa'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231125207_aa', N'9.0.4');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    DECLARE @var sysname;
    SELECT @var = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SurgicalOperation]') AND [c].[name] = N'RoomName');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [SurgicalOperation] DROP CONSTRAINT [' + @var + '];');
    ALTER TABLE [SurgicalOperation] ALTER COLUMN [RoomName] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SurgicalOperation]') AND [c].[name] = N'PatientName');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [SurgicalOperation] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [SurgicalOperation] ALTER COLUMN [PatientName] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SurgicalOperation]') AND [c].[name] = N'NurseName');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [SurgicalOperation] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [SurgicalOperation] ALTER COLUMN [NurseName] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SurgicalOperation]') AND [c].[name] = N'DoctorName');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [SurgicalOperation] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [SurgicalOperation] ALTER COLUMN [DoctorName] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SurgicalOperation]') AND [c].[name] = N'Description');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [SurgicalOperation] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [SurgicalOperation] ALTER COLUMN [Description] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SurgicalOperation]') AND [c].[name] = N'CreatedByAdminName');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [SurgicalOperation] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [SurgicalOperation] ALTER COLUMN [CreatedByAdminName] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PatientConditionAfterSurgerys]') AND [c].[name] = N'Notes');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [PatientConditionAfterSurgerys] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [PatientConditionAfterSurgerys] ALTER COLUMN [Notes] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'PhoneNumber');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [AspNetUsers] ALTER COLUMN [PhoneNumber] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101153107_SyncPendingChanges'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20270101153107_SyncPendingChanges', N'9.0.4');
END;

COMMIT;
GO

