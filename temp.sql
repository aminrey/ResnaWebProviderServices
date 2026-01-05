CREATE TABLE [Roles] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    [DisplayName] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsSystemRole] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(50) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [FirstName] nvarchar(50) NULL,
    [LastName] nvarchar(50) NULL,
    [PhoneNumber] nvarchar(20) NULL,
    [ProfileImage] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [LastLoginDate] datetime2 NULL,
    [CustomerType] tinyint NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [WebDiscountScopeTypes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [Key] nvarchar(50) NOT NULL,
    [Description] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebDiscountScopeTypes] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [WebDiscountTypes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [Key] nvarchar(50) NOT NULL,
    [Description] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebDiscountTypes] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [WebOrderStatuses] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [DisplayName] nvarchar(100) NOT NULL,
    [Key] nvarchar(50) NOT NULL,
    [Description] nvarchar(max) NULL,
    [ColorClass] nvarchar(50) NULL,
    [IconClass] nvarchar(50) NULL,
    [DisplayOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebOrderStatuses] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [WebPaymentGateways] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [DisplayName] nvarchar(100) NOT NULL,
    [Key] nvarchar(50) NOT NULL,
    [MerchantId] nvarchar(200) NULL,
    [ApiUrl] nvarchar(500) NULL,
    [CallbackUrl] nvarchar(500) NULL,
    [Settings] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [LogoPath] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    [IsDefault] bit NOT NULL,
    [IsTestMode] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [MinAmount] decimal(18,2) NULL,
    [MaxAmount] decimal(18,2) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebPaymentGateways] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [WebPaymentStatuses] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [DisplayName] nvarchar(100) NOT NULL,
    [Key] nvarchar(50) NOT NULL,
    [Description] nvarchar(max) NULL,
    [ColorClass] nvarchar(50) NULL,
    [IconClass] nvarchar(50) NULL,
    [DisplayOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebPaymentStatuses] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [WebPricingTierTypes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [Key] nvarchar(50) NOT NULL,
    [Description] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebPricingTierTypes] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [WebProductAttributes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [AttributeType] tinyint NOT NULL,
    [IsRequired] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebProductAttributes] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [WebProductCategories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(200) NOT NULL,
    [NameEn] nvarchar(200) NOT NULL,
    [Slug] nvarchar(200) NOT NULL,
    [ParentId] int NULL,
    [Description] nvarchar(max) NULL,
    [DescriptionEn] nvarchar(max) NULL,
    [ImagePath] nvarchar(500) NULL,
    [DisplayOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebProductCategories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebProductCategories_WebProductCategories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [WebProductCategories] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [AuditLogs] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NULL,
    [Username] nvarchar(50) NULL,
    [LogType] int NOT NULL,
    [LogLevel] int NOT NULL,
    [EntityName] nvarchar(100) NULL,
    [EntityId] int NULL,
    [OldValues] nvarchar(max) NULL,
    [NewValues] nvarchar(max) NULL,
    [IpAddress] nvarchar(50) NULL,
    [UserAgent] nvarchar(500) NULL,
    [RequestUrl] nvarchar(500) NULL,
    [HttpMethod] nvarchar(10) NULL,
    [Description] nvarchar(max) NULL,
    [ErrorDetails] nvarchar(max) NULL,
    [Duration] bigint NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AuditLogs_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL
);
GO


CREATE TABLE [UserCustomerProfiles] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [NationalCode] nvarchar(10) NULL,
    [Address] nvarchar(max) NULL,
    [City] nvarchar(100) NULL,
    [Province] nvarchar(100) NULL,
    [PostalCode] nvarchar(10) NULL,
    [BirthDate] datetime2 NULL,
    [CompanyName] nvarchar(200) NULL,
    [CompanyRegistrationNumber] nvarchar(50) NULL,
    [EconomicCode] nvarchar(50) NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_UserCustomerProfiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserCustomerProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [UserRoles] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [RoleId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [WebDiscounts] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(200) NOT NULL,
    [NameEn] nvarchar(200) NOT NULL,
    [Code] nvarchar(50) NULL,
    [DiscountTypeId] int NOT NULL,
    [DiscountValue] decimal(18,2) NOT NULL,
    [MinPurchaseAmount] decimal(18,2) NULL,
    [MaxDiscountAmount] decimal(18,2) NULL,
    [StartDate] datetime2 NULL,
    [EndDate] datetime2 NULL,
    [MaxUsageCount] int NULL,
    [UsageCount] int NOT NULL,
    [MaxUsagePerUser] int NULL,
    [IsFirstPurchaseOnly] bit NOT NULL,
    [Priority] int NOT NULL,
    [Description] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebDiscounts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebDiscounts_WebDiscountTypes_DiscountTypeId] FOREIGN KEY ([DiscountTypeId]) REFERENCES [WebDiscountTypes] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [WebProductAttributeOptions] (
    [Id] int NOT NULL IDENTITY,
    [AttributeId] int NOT NULL,
    [Value] nvarchar(200) NOT NULL,
    [ValueEn] nvarchar(200) NOT NULL,
    [DisplayOrder] int NOT NULL,
    [NumericValue] int NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebProductAttributeOptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebProductAttributeOptions_WebProductAttributes_AttributeId] FOREIGN KEY ([AttributeId]) REFERENCES [WebProductAttributes] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [WebProducts] (
    [Id] int NOT NULL IDENTITY,
    [CategoryId] int NULL,
    [Title] nvarchar(200) NOT NULL,
    [TitleEn] nvarchar(200) NOT NULL,
    [Slug] nvarchar(200) NOT NULL,
    [Description] nvarchar(max) NULL,
    [DescriptionEn] nvarchar(max) NULL,
    [ImagePath] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebProducts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebProducts_WebProductCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [WebProductCategories] ([Id]) ON DELETE SET NULL
);
GO


CREATE TABLE [WebCarts] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [DiscountId] int NULL,
    [DiscountCode] nvarchar(50) NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [SubTotal] decimal(18,2) NOT NULL,
    [TierDiscountTotal] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [IsActive] bit NOT NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebCarts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebCarts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_WebCarts_WebDiscounts_DiscountId] FOREIGN KEY ([DiscountId]) REFERENCES [WebDiscounts] ([Id]) ON DELETE SET NULL
);
GO


CREATE TABLE [WebDiscountScopes] (
    [Id] int NOT NULL IDENTITY,
    [DiscountId] int NOT NULL,
    [ScopeTypeId] int NOT NULL,
    [EntityId] int NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebDiscountScopes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebDiscountScopes_WebDiscountScopeTypes_ScopeTypeId] FOREIGN KEY ([ScopeTypeId]) REFERENCES [WebDiscountScopeTypes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WebDiscountScopes_WebDiscounts_DiscountId] FOREIGN KEY ([DiscountId]) REFERENCES [WebDiscounts] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [WebOrders] (
    [Id] int NOT NULL IDENTITY,
    [OrderNumber] nvarchar(50) NOT NULL,
    [UserId] int NOT NULL,
    [StatusId] int NOT NULL,
    [DiscountId] int NULL,
    [DiscountCode] nvarchar(50) NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [SubTotal] decimal(18,2) NOT NULL,
    [TierDiscountTotal] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [PaidAmount] decimal(18,2) NOT NULL,
    [Currency] nvarchar(20) NOT NULL,
    [PaidDate] datetime2 NULL,
    [ConfirmedDate] datetime2 NULL,
    [ConfirmedByUserId] int NULL,
    [ActivatedDate] datetime2 NULL,
    [ExpiryDate] datetime2 NULL,
    [CancelledDate] datetime2 NULL,
    [CancellationReason] nvarchar(max) NULL,
    [CustomerIp] nvarchar(50) NULL,
    [CustomerNotes] nvarchar(max) NULL,
    [AdminNotes] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebOrders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebOrders_Users_ConfirmedByUserId] FOREIGN KEY ([ConfirmedByUserId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_WebOrders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WebOrders_WebDiscounts_DiscountId] FOREIGN KEY ([DiscountId]) REFERENCES [WebDiscounts] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_WebOrders_WebOrderStatuses_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [WebOrderStatuses] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [WebPricingTiers] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(200) NOT NULL,
    [NameEn] nvarchar(200) NOT NULL,
    [WebProductId] int NULL,
    [CategoryId] int NULL,
    [TierTypeId] int NOT NULL,
    [DiscountTypeId] int NOT NULL,
    [MinValue] int NOT NULL,
    [MaxValue] int NULL,
    [DiscountValue] decimal(18,2) NOT NULL,
    [Priority] int NOT NULL,
    [Description] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebPricingTiers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebPricingTiers_WebDiscountTypes_DiscountTypeId] FOREIGN KEY ([DiscountTypeId]) REFERENCES [WebDiscountTypes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WebPricingTiers_WebPricingTierTypes_TierTypeId] FOREIGN KEY ([TierTypeId]) REFERENCES [WebPricingTierTypes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WebPricingTiers_WebProductCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [WebProductCategories] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_WebPricingTiers_WebProducts_WebProductId] FOREIGN KEY ([WebProductId]) REFERENCES [WebProducts] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [WebProductAttributeMaps] (
    [Id] int NOT NULL IDENTITY,
    [WebProductId] int NOT NULL,
    [AttributeId] int NOT NULL,
    [IsRequired] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebProductAttributeMaps] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebProductAttributeMaps_WebProductAttributes_AttributeId] FOREIGN KEY ([AttributeId]) REFERENCES [WebProductAttributes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WebProductAttributeMaps_WebProducts_WebProductId] FOREIGN KEY ([WebProductId]) REFERENCES [WebProducts] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [WebProductItems] (
    [Id] int NOT NULL IDENTITY,
    [WebProductId] int NOT NULL,
    [Title] nvarchar(300) NOT NULL,
    [TitleEn] nvarchar(300) NOT NULL,
    [Slug] nvarchar(300) NOT NULL,
    [Description] nvarchar(max) NULL,
    [DescriptionEn] nvarchar(max) NULL,
    [SKU] nvarchar(50) NULL,
    [Stock] int NOT NULL,
    [BasePrice] decimal(18,2) NULL,
    [TierDiscountPercent] decimal(5,2) NULL,
    [TierDiscountAmount] decimal(18,2) NULL,
    [DurationMonths] int NOT NULL,
    [Price] decimal(18,2) NULL,
    [Currency] nvarchar(10) NULL,
    [ImagePath] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    [IsFeatured] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebProductItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebProductItems_WebProducts_WebProductId] FOREIGN KEY ([WebProductId]) REFERENCES [WebProducts] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [WebPayments] (
    [Id] int NOT NULL IDENTITY,
    [TrackingCode] nvarchar(50) NOT NULL,
    [OrderId] int NOT NULL,
    [GatewayId] int NOT NULL,
    [StatusId] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Currency] nvarchar(20) NOT NULL,
    [GatewayTransactionId] nvarchar(100) NULL,
    [ReferenceId] nvarchar(100) NULL,
    [CardNumber] nvarchar(20) NULL,
    [GatewayResponseCode] nvarchar(50) NULL,
    [GatewayResponseMessage] nvarchar(500) NULL,
    [RequestDate] datetime2 NOT NULL,
    [ResponseDate] datetime2 NULL,
    [VerifiedDate] datetime2 NULL,
    [IpAddress] nvarchar(50) NULL,
    [UserAgent] nvarchar(500) NULL,
    [ExtraData] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebPayments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebPayments_WebOrders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [WebOrders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_WebPayments_WebPaymentGateways_GatewayId] FOREIGN KEY ([GatewayId]) REFERENCES [WebPaymentGateways] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WebPayments_WebPaymentStatuses_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [WebPaymentStatuses] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [WebCartItems] (
    [Id] int NOT NULL IDENTITY,
    [CartId] int NOT NULL,
    [ProductItemId] int NOT NULL,
    [Quantity] int NOT NULL,
    [DurationMonths] int NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [SubTotal] decimal(18,2) NOT NULL,
    [TierDiscountPercent] decimal(18,2) NOT NULL,
    [TierDiscountAmount] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebCartItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebCartItems_WebCarts_CartId] FOREIGN KEY ([CartId]) REFERENCES [WebCarts] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_WebCartItems_WebProductItems_ProductItemId] FOREIGN KEY ([ProductItemId]) REFERENCES [WebProductItems] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [WebOrderItems] (
    [Id] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [ProductItemId] int NOT NULL,
    [ProductTitle] nvarchar(300) NOT NULL,
    [ProductTitleEn] nvarchar(300) NULL,
    [ProductSKU] nvarchar(50) NULL,
    [Quantity] int NOT NULL,
    [DurationMonths] int NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [SubTotal] decimal(18,2) NOT NULL,
    [TierDiscountPercent] decimal(18,2) NOT NULL,
    [TierDiscountAmount] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [ServiceStartDate] datetime2 NULL,
    [ServiceEndDate] datetime2 NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebOrderItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebOrderItems_WebOrders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [WebOrders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_WebOrderItems_WebProductItems_ProductItemId] FOREIGN KEY ([ProductItemId]) REFERENCES [WebProductItems] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [WebProductImages] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NULL,
    [ProductItemId] int NULL,
    [ImagePath] nvarchar(500) NOT NULL,
    [ImageTitle] nvarchar(200) NULL,
    [IsPrimary] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebProductImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebProductImages_WebProductItems_ProductItemId] FOREIGN KEY ([ProductItemId]) REFERENCES [WebProductItems] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_WebProductImages_WebProducts_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [WebProducts] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [WebProductItemAttributeValues] (
    [Id] int NOT NULL IDENTITY,
    [ProductItemId] int NOT NULL,
    [AttributeId] int NOT NULL,
    [OptionId] int NULL,
    [CustomValue] nvarchar(500) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_WebProductItemAttributeValues] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WebProductItemAttributeValues_WebProductAttributeOptions_OptionId] FOREIGN KEY ([OptionId]) REFERENCES [WebProductAttributeOptions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WebProductItemAttributeValues_WebProductAttributes_AttributeId] FOREIGN KEY ([AttributeId]) REFERENCES [WebProductAttributes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WebProductItemAttributeValues_WebProductItems_ProductItemId] FOREIGN KEY ([ProductItemId]) REFERENCES [WebProductItems] ([Id]) ON DELETE CASCADE
);
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedDate', N'DeletedDate', N'Description', N'DisplayName', N'IsDeleted', N'IsSystemRole', N'ModifiedDate', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] ON;
INSERT INTO [Roles] ([Id], [CreatedDate], [DeletedDate], [Description], [DisplayName], [IsDeleted], [IsSystemRole], [ModifiedDate], [Name])
VALUES (1, '2025-01-01T00:00:00.0000000', NULL, N'دسترسی کامل به سیستم', N'مدیر ارشد', CAST(0 AS bit), CAST(1 AS bit), NULL, N'SuperAdmin'),
(2, '2025-01-01T00:00:00.0000000', NULL, N'مدیریت سیستم', N'مدیر', CAST(0 AS bit), CAST(1 AS bit), NULL, N'Admin'),
(3, '2025-01-01T00:00:00.0000000', NULL, N'مدیریت محتوا', N'مدیر محتوا', CAST(0 AS bit), CAST(1 AS bit), NULL, N'Manager'),
(4, '2025-01-01T00:00:00.0000000', NULL, N'کاربر عادی', N'کاربر', CAST(0 AS bit), CAST(1 AS bit), NULL, N'User');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedDate', N'DeletedDate', N'Description', N'DisplayName', N'IsDeleted', N'IsSystemRole', N'ModifiedDate', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedDate', N'DeletedDate', N'Description', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name', N'NameEn') AND [object_id] = OBJECT_ID(N'[WebDiscountScopeTypes]'))
    SET IDENTITY_INSERT [WebDiscountScopeTypes] ON;
INSERT INTO [WebDiscountScopeTypes] ([Id], [CreatedDate], [DeletedDate], [Description], [IsActive], [IsDeleted], [Key], [ModifiedDate], [Name], [NameEn])
VALUES (1, '2025-01-01T00:00:00.0000000', NULL, N'تخفیف برای تمام محصولات اعمال می‌شود', CAST(1 AS bit), CAST(0 AS bit), N'AllProducts', NULL, N'همه محصولات', N'All Products'),
(2, '2025-01-01T00:00:00.0000000', NULL, N'تخفیف برای محصولات یک دسته‌بندی خاص', CAST(1 AS bit), CAST(0 AS bit), N'Category', NULL, N'دسته‌بندی', N'Category'),
(3, '2025-01-01T00:00:00.0000000', NULL, N'تخفیف برای یک محصول پایه خاص', CAST(1 AS bit), CAST(0 AS bit), N'Product', NULL, N'محصول پایه', N'Product'),
(4, '2025-01-01T00:00:00.0000000', NULL, N'تخفیف برای یک آیتم محصول خاص', CAST(1 AS bit), CAST(0 AS bit), N'ProductItem', NULL, N'آیتم محصول', N'Product Item');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedDate', N'DeletedDate', N'Description', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name', N'NameEn') AND [object_id] = OBJECT_ID(N'[WebDiscountScopeTypes]'))
    SET IDENTITY_INSERT [WebDiscountScopeTypes] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedDate', N'DeletedDate', N'Description', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name', N'NameEn') AND [object_id] = OBJECT_ID(N'[WebDiscountTypes]'))
    SET IDENTITY_INSERT [WebDiscountTypes] ON;
INSERT INTO [WebDiscountTypes] ([Id], [CreatedDate], [DeletedDate], [Description], [IsActive], [IsDeleted], [Key], [ModifiedDate], [Name], [NameEn])
VALUES (1, '2025-01-01T00:00:00.0000000', NULL, N'تخفیف به صورت درصد از قیمت', CAST(1 AS bit), CAST(0 AS bit), N'Percentage', NULL, N'درصدی', N'Percentage'),
(2, '2025-01-01T00:00:00.0000000', NULL, N'تخفیف به صورت مبلغ ثابت', CAST(1 AS bit), CAST(0 AS bit), N'FixedAmount', NULL, N'مبلغی', N'Fixed Amount');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedDate', N'DeletedDate', N'Description', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name', N'NameEn') AND [object_id] = OBJECT_ID(N'[WebDiscountTypes]'))
    SET IDENTITY_INSERT [WebDiscountTypes] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ColorClass', N'CreatedDate', N'DeletedDate', N'Description', N'DisplayName', N'DisplayOrder', N'IconClass', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name') AND [object_id] = OBJECT_ID(N'[WebOrderStatuses]'))
    SET IDENTITY_INSERT [WebOrderStatuses] ON;
INSERT INTO [WebOrderStatuses] ([Id], [ColorClass], [CreatedDate], [DeletedDate], [Description], [DisplayName], [DisplayOrder], [IconClass], [IsActive], [IsDeleted], [Key], [ModifiedDate], [Name])
VALUES (1, N'warning', '2025-01-01T00:00:00.0000000', NULL, N'سفارش ایجاد شده و در انتظار پرداخت است', N'در انتظار پرداخت', 1, N'fa-clock', CAST(1 AS bit), CAST(0 AS bit), N'Pending', NULL, N'Pending'),
(2, N'info', '2025-01-01T00:00:00.0000000', NULL, N'پرداخت انجام شده و در انتظار تأیید ادمین است', N'پرداخت شده', 2, N'fa-credit-card', CAST(1 AS bit), CAST(0 AS bit), N'Paid', NULL, N'Paid'),
(3, N'primary', '2025-01-01T00:00:00.0000000', NULL, N'سفارش توسط ادمین تأیید شده است', N'تأیید شده', 3, N'fa-check-circle', CAST(1 AS bit), CAST(0 AS bit), N'Confirmed', NULL, N'Confirmed'),
(4, N'success', '2025-01-01T00:00:00.0000000', NULL, N'سرویس فعال و در حال استفاده است', N'فعال', 4, N'fa-play-circle', CAST(1 AS bit), CAST(0 AS bit), N'Active', NULL, N'Active'),
(5, N'secondary', '2025-01-01T00:00:00.0000000', NULL, N'سرویس منقضی شده است', N'منقضی شده', 5, N'fa-calendar-times', CAST(1 AS bit), CAST(0 AS bit), N'Expired', NULL, N'Expired'),
(6, N'danger', '2025-01-01T00:00:00.0000000', NULL, N'سفارش لغو شده است', N'لغو شده', 6, N'fa-times-circle', CAST(1 AS bit), CAST(0 AS bit), N'Cancelled', NULL, N'Cancelled'),
(7, N'dark', '2025-01-01T00:00:00.0000000', NULL, N'وجه سفارش بازگردانده شده است', N'مرجوع شده', 7, N'fa-undo', CAST(1 AS bit), CAST(0 AS bit), N'Refunded', NULL, N'Refunded');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ColorClass', N'CreatedDate', N'DeletedDate', N'Description', N'DisplayName', N'DisplayOrder', N'IconClass', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name') AND [object_id] = OBJECT_ID(N'[WebOrderStatuses]'))
    SET IDENTITY_INSERT [WebOrderStatuses] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ColorClass', N'CreatedDate', N'DeletedDate', N'Description', N'DisplayName', N'DisplayOrder', N'IconClass', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name') AND [object_id] = OBJECT_ID(N'[WebPaymentStatuses]'))
    SET IDENTITY_INSERT [WebPaymentStatuses] ON;
INSERT INTO [WebPaymentStatuses] ([Id], [ColorClass], [CreatedDate], [DeletedDate], [Description], [DisplayName], [DisplayOrder], [IconClass], [IsActive], [IsDeleted], [Key], [ModifiedDate], [Name])
VALUES (1, N'warning', '2025-01-01T00:00:00.0000000', NULL, N'درخواست پرداخت ایجاد شده است', N'در انتظار پرداخت', 1, N'fa-clock', CAST(1 AS bit), CAST(0 AS bit), N'Pending', NULL, N'Pending'),
(2, N'success', '2025-01-01T00:00:00.0000000', NULL, N'پرداخت با موفقیت انجام شد', N'موفق', 2, N'fa-check-circle', CAST(1 AS bit), CAST(0 AS bit), N'Success', NULL, N'Success'),
(3, N'danger', '2025-01-01T00:00:00.0000000', NULL, N'پرداخت ناموفق بود', N'ناموفق', 3, N'fa-times-circle', CAST(1 AS bit), CAST(0 AS bit), N'Failed', NULL, N'Failed'),
(4, N'secondary', '2025-01-01T00:00:00.0000000', NULL, N'پرداخت توسط کاربر لغو شد', N'لغو شده', 4, N'fa-ban', CAST(1 AS bit), CAST(0 AS bit), N'Cancelled', NULL, N'Cancelled'),
(5, N'info', '2025-01-01T00:00:00.0000000', NULL, N'وجه پرداخت بازگردانده شده است', N'مرجوع شده', 5, N'fa-undo', CAST(1 AS bit), CAST(0 AS bit), N'Refunded', NULL, N'Refunded');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ColorClass', N'CreatedDate', N'DeletedDate', N'Description', N'DisplayName', N'DisplayOrder', N'IconClass', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name') AND [object_id] = OBJECT_ID(N'[WebPaymentStatuses]'))
    SET IDENTITY_INSERT [WebPaymentStatuses] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedDate', N'DeletedDate', N'Description', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name', N'NameEn') AND [object_id] = OBJECT_ID(N'[WebPricingTierTypes]'))
    SET IDENTITY_INSERT [WebPricingTierTypes] ON;
INSERT INTO [WebPricingTierTypes] ([Id], [CreatedDate], [DeletedDate], [Description], [IsActive], [IsDeleted], [Key], [ModifiedDate], [Name], [NameEn])
VALUES (1, '2025-01-01T00:00:00.0000000', NULL, N'تخفیف بر اساس مدت زمان خرید (ماهانه)', CAST(1 AS bit), CAST(0 AS bit), N'Duration', NULL, N'مدت زمان', N'Duration'),
(2, '2025-01-01T00:00:00.0000000', NULL, N'تخفیف بر اساس تعداد خرید', CAST(1 AS bit), CAST(0 AS bit), N'Quantity', NULL, N'تعداد', N'Quantity');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedDate', N'DeletedDate', N'Description', N'IsActive', N'IsDeleted', N'Key', N'ModifiedDate', N'Name', N'NameEn') AND [object_id] = OBJECT_ID(N'[WebPricingTierTypes]'))
    SET IDENTITY_INSERT [WebPricingTierTypes] OFF;
GO


CREATE INDEX [IX_AuditLogs_CreatedDate] ON [AuditLogs] ([CreatedDate]);
GO


CREATE INDEX [IX_AuditLogs_LogType] ON [AuditLogs] ([LogType]);
GO


CREATE INDEX [IX_AuditLogs_UserId] ON [AuditLogs] ([UserId]);
GO


CREATE UNIQUE INDEX [IX_Roles_Name] ON [Roles] ([Name]);
GO


CREATE INDEX [IX_UserCustomerProfiles_NationalCode] ON [UserCustomerProfiles] ([NationalCode]);
GO


CREATE UNIQUE INDEX [IX_UserCustomerProfiles_UserId] ON [UserCustomerProfiles] ([UserId]);
GO


CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
GO


CREATE UNIQUE INDEX [IX_UserRoles_UserId_RoleId] ON [UserRoles] ([UserId], [RoleId]);
GO


CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
GO


CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
GO


CREATE INDEX [IX_WebCartItems_CartId] ON [WebCartItems] ([CartId]);
GO


CREATE INDEX [IX_WebCartItems_ProductItemId] ON [WebCartItems] ([ProductItemId]);
GO


CREATE INDEX [IX_WebCarts_DiscountId] ON [WebCarts] ([DiscountId]);
GO


CREATE INDEX [IX_WebCarts_IsActive] ON [WebCarts] ([IsActive]);
GO


CREATE INDEX [IX_WebCarts_UserId] ON [WebCarts] ([UserId]);
GO


CREATE UNIQUE INDEX [IX_WebDiscounts_Code] ON [WebDiscounts] ([Code]) WHERE [Code] IS NOT NULL;
GO


CREATE INDEX [IX_WebDiscounts_DiscountTypeId] ON [WebDiscounts] ([DiscountTypeId]);
GO


CREATE INDEX [IX_WebDiscounts_EndDate] ON [WebDiscounts] ([EndDate]);
GO


CREATE INDEX [IX_WebDiscounts_IsActive] ON [WebDiscounts] ([IsActive]);
GO


CREATE INDEX [IX_WebDiscounts_Priority] ON [WebDiscounts] ([Priority]);
GO


CREATE INDEX [IX_WebDiscounts_StartDate] ON [WebDiscounts] ([StartDate]);
GO


CREATE INDEX [IX_WebDiscountScopes_DiscountId] ON [WebDiscountScopes] ([DiscountId]);
GO


CREATE INDEX [IX_WebDiscountScopes_EntityId] ON [WebDiscountScopes] ([EntityId]);
GO


CREATE INDEX [IX_WebDiscountScopes_ScopeTypeId] ON [WebDiscountScopes] ([ScopeTypeId]);
GO


CREATE UNIQUE INDEX [IX_WebDiscountScopeTypes_Key] ON [WebDiscountScopeTypes] ([Key]);
GO


CREATE UNIQUE INDEX [IX_WebDiscountTypes_Key] ON [WebDiscountTypes] ([Key]);
GO


CREATE INDEX [IX_WebOrderItems_OrderId] ON [WebOrderItems] ([OrderId]);
GO


CREATE INDEX [IX_WebOrderItems_ProductItemId] ON [WebOrderItems] ([ProductItemId]);
GO


CREATE INDEX [IX_WebOrders_ConfirmedByUserId] ON [WebOrders] ([ConfirmedByUserId]);
GO


CREATE INDEX [IX_WebOrders_CreatedDate] ON [WebOrders] ([CreatedDate]);
GO


CREATE INDEX [IX_WebOrders_DiscountId] ON [WebOrders] ([DiscountId]);
GO


CREATE UNIQUE INDEX [IX_WebOrders_OrderNumber] ON [WebOrders] ([OrderNumber]);
GO


CREATE INDEX [IX_WebOrders_StatusId] ON [WebOrders] ([StatusId]);
GO


CREATE INDEX [IX_WebOrders_UserId] ON [WebOrders] ([UserId]);
GO


CREATE UNIQUE INDEX [IX_WebOrderStatuses_Key] ON [WebOrderStatuses] ([Key]);
GO


CREATE UNIQUE INDEX [IX_WebPaymentGateways_Key] ON [WebPaymentGateways] ([Key]);
GO


CREATE INDEX [IX_WebPayments_GatewayId] ON [WebPayments] ([GatewayId]);
GO


CREATE INDEX [IX_WebPayments_OrderId] ON [WebPayments] ([OrderId]);
GO


CREATE INDEX [IX_WebPayments_RequestDate] ON [WebPayments] ([RequestDate]);
GO


CREATE INDEX [IX_WebPayments_StatusId] ON [WebPayments] ([StatusId]);
GO


CREATE UNIQUE INDEX [IX_WebPayments_TrackingCode] ON [WebPayments] ([TrackingCode]);
GO


CREATE UNIQUE INDEX [IX_WebPaymentStatuses_Key] ON [WebPaymentStatuses] ([Key]);
GO


CREATE INDEX [IX_WebPricingTiers_CategoryId] ON [WebPricingTiers] ([CategoryId]);
GO


CREATE INDEX [IX_WebPricingTiers_DiscountTypeId] ON [WebPricingTiers] ([DiscountTypeId]);
GO


CREATE INDEX [IX_WebPricingTiers_IsActive] ON [WebPricingTiers] ([IsActive]);
GO


CREATE INDEX [IX_WebPricingTiers_Priority] ON [WebPricingTiers] ([Priority]);
GO


CREATE INDEX [IX_WebPricingTiers_TierTypeId] ON [WebPricingTiers] ([TierTypeId]);
GO


CREATE INDEX [IX_WebPricingTiers_WebProductId] ON [WebPricingTiers] ([WebProductId]);
GO


CREATE UNIQUE INDEX [IX_WebPricingTierTypes_Key] ON [WebPricingTierTypes] ([Key]);
GO


CREATE INDEX [IX_WebProductAttributeMaps_AttributeId] ON [WebProductAttributeMaps] ([AttributeId]);
GO


CREATE INDEX [IX_WebProductAttributeMaps_DisplayOrder] ON [WebProductAttributeMaps] ([DisplayOrder]);
GO


CREATE UNIQUE INDEX [IX_WebProductAttributeMaps_WebProductId_AttributeId] ON [WebProductAttributeMaps] ([WebProductId], [AttributeId]);
GO


CREATE INDEX [IX_WebProductAttributeOptions_AttributeId] ON [WebProductAttributeOptions] ([AttributeId]);
GO


CREATE INDEX [IX_WebProductAttributeOptions_DisplayOrder] ON [WebProductAttributeOptions] ([DisplayOrder]);
GO


CREATE INDEX [IX_WebProductAttributeOptions_IsActive] ON [WebProductAttributeOptions] ([IsActive]);
GO


CREATE INDEX [IX_WebProductAttributes_DisplayOrder] ON [WebProductAttributes] ([DisplayOrder]);
GO


CREATE INDEX [IX_WebProductCategories_DisplayOrder] ON [WebProductCategories] ([DisplayOrder]);
GO


CREATE INDEX [IX_WebProductCategories_IsActive] ON [WebProductCategories] ([IsActive]);
GO


CREATE INDEX [IX_WebProductCategories_ParentId] ON [WebProductCategories] ([ParentId]);
GO


CREATE UNIQUE INDEX [IX_WebProductCategories_Slug] ON [WebProductCategories] ([Slug]);
GO


CREATE INDEX [IX_WebProductImages_DisplayOrder] ON [WebProductImages] ([DisplayOrder]);
GO


CREATE INDEX [IX_WebProductImages_IsPrimary] ON [WebProductImages] ([IsPrimary]);
GO


CREATE INDEX [IX_WebProductImages_ProductId] ON [WebProductImages] ([ProductId]);
GO


CREATE INDEX [IX_WebProductImages_ProductItemId] ON [WebProductImages] ([ProductItemId]);
GO


CREATE INDEX [IX_WebProductItemAttributeValues_AttributeId] ON [WebProductItemAttributeValues] ([AttributeId]);
GO


CREATE INDEX [IX_WebProductItemAttributeValues_OptionId] ON [WebProductItemAttributeValues] ([OptionId]);
GO


CREATE INDEX [IX_WebProductItemAttributeValues_ProductItemId] ON [WebProductItemAttributeValues] ([ProductItemId]);
GO


CREATE INDEX [IX_WebProductItems_DisplayOrder] ON [WebProductItems] ([DisplayOrder]);
GO


CREATE INDEX [IX_WebProductItems_IsActive] ON [WebProductItems] ([IsActive]);
GO


CREATE INDEX [IX_WebProductItems_IsFeatured] ON [WebProductItems] ([IsFeatured]);
GO


CREATE INDEX [IX_WebProductItems_SKU] ON [WebProductItems] ([SKU]);
GO


CREATE UNIQUE INDEX [IX_WebProductItems_Slug] ON [WebProductItems] ([Slug]);
GO


CREATE INDEX [IX_WebProductItems_WebProductId] ON [WebProductItems] ([WebProductId]);
GO


CREATE INDEX [IX_WebProducts_CategoryId] ON [WebProducts] ([CategoryId]);
GO


CREATE INDEX [IX_WebProducts_DisplayOrder] ON [WebProducts] ([DisplayOrder]);
GO


CREATE INDEX [IX_WebProducts_IsActive] ON [WebProducts] ([IsActive]);
GO


CREATE UNIQUE INDEX [IX_WebProducts_Slug] ON [WebProducts] ([Slug]);
GO


