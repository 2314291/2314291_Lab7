USE [master]
GO
/****** Object:  Database [RestaurantManagement]    Script Date: 03/11/2025 7:25:36 CH ******/
CREATE DATABASE [RestaurantManagement]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'RestaurantManagement', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.NGOCTUAN\MSSQL\DATA\RestaurantManagement.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'RestaurantManagement_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.NGOCTUAN\MSSQL\DATA\RestaurantManagement_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [RestaurantManagement] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [RestaurantManagement].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [RestaurantManagement] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [RestaurantManagement] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [RestaurantManagement] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [RestaurantManagement] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [RestaurantManagement] SET ARITHABORT OFF 
GO
ALTER DATABASE [RestaurantManagement] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [RestaurantManagement] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [RestaurantManagement] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [RestaurantManagement] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [RestaurantManagement] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [RestaurantManagement] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [RestaurantManagement] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [RestaurantManagement] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [RestaurantManagement] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [RestaurantManagement] SET  ENABLE_BROKER 
GO
ALTER DATABASE [RestaurantManagement] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [RestaurantManagement] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [RestaurantManagement] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [RestaurantManagement] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [RestaurantManagement] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [RestaurantManagement] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [RestaurantManagement] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [RestaurantManagement] SET RECOVERY FULL 
GO
ALTER DATABASE [RestaurantManagement] SET  MULTI_USER 
GO
ALTER DATABASE [RestaurantManagement] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [RestaurantManagement] SET DB_CHAINING OFF 
GO
ALTER DATABASE [RestaurantManagement] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [RestaurantManagement] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [RestaurantManagement] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [RestaurantManagement] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'RestaurantManagement', N'ON'
GO
ALTER DATABASE [RestaurantManagement] SET QUERY_STORE = ON
GO
ALTER DATABASE [RestaurantManagement] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [RestaurantManagement]
GO
/****** Object:  Table [dbo].[Account]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Account](
	[AccountName] [nvarchar](100) NOT NULL,
	[Password] [nvarchar](200) NULL,
	[FullName] [nvarchar](1000) NULL,
	[Email] [nvarchar](1000) NULL,
	[Phone] [nvarchar](200) NULL,
	[DateCreated] [smalldatetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[AccountName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Category]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Category](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](1000) NULL,
	[Type] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Food]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Food](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](1000) NULL,
	[Unit] [nvarchar](100) NULL,
	[FoodCategoryID] [int] NOT NULL,
	[Price] [float] NULL,
	[Notes] [nvarchar](3000) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Hall]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Hall](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](1000) NULL,
	[RestaurantID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Invoice]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Invoice](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](1000) NULL,
	[TableID] [int] NOT NULL,
	[Total] [int] NULL,
	[Discount] [float] NULL,
	[Tax] [float] NULL,
	[Status] [int] NULL,
	[AccountID] [nvarchar](100) NOT NULL,
	[CheckoutDate] [smalldatetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InvoiceDetails]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InvoiceDetails](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[InvoiceID] [int] NOT NULL,
	[FoodID] [int] NOT NULL,
	[Quantity] [int] NULL,
	[Price] [float] NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Restaurant]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Restaurant](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](1000) NOT NULL,
	[Address] [nvarchar](3000) NULL,
	[Phone] [nvarchar](100) NULL,
	[Website] [nvarchar](1000) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Role]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Role](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[RoleName] [nvarchar](1000) NOT NULL,
	[Path] [nvarchar](3000) NULL,
	[Notes] [nvarchar](3000) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RoleAccount]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RoleAccount](
	[AccountName] [nvarchar](100) NOT NULL,
	[RoleID] [int] NOT NULL,
	[Actived] [bit] NULL,
	[Notes] [nvarchar](3000) NULL,
PRIMARY KEY CLUSTERED 
(
	[AccountName] ASC,
	[RoleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Table]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Table](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[TableCode] [nvarchar](200) NOT NULL,
	[Name] [nvarchar](1000) NULL,
	[Status] [int] NULL,
	[Seats] [int] NULL,
	[HallID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Account] ADD  DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[Category] ADD  DEFAULT (N'Chưa đặt tên') FOR [Name]
GO
ALTER TABLE [dbo].[Food] ADD  DEFAULT (N'Chưa đặt tên') FOR [Name]
GO
ALTER TABLE [dbo].[Food] ADD  DEFAULT ((0)) FOR [Price]
GO
ALTER TABLE [dbo].[Hall] ADD  DEFAULT (N'Chưa đặt tên') FOR [Name]
GO
ALTER TABLE [dbo].[Invoice] ADD  DEFAULT (N'Hóa đơn chưa thanh toán') FOR [Name]
GO
ALTER TABLE [dbo].[Invoice] ADD  DEFAULT ((0)) FOR [Total]
GO
ALTER TABLE [dbo].[Invoice] ADD  DEFAULT ((0)) FOR [Discount]
GO
ALTER TABLE [dbo].[Invoice] ADD  DEFAULT ((0)) FOR [Tax]
GO
ALTER TABLE [dbo].[Invoice] ADD  DEFAULT ((0)) FOR [Status]
GO
ALTER TABLE [dbo].[Invoice] ADD  DEFAULT (getdate()) FOR [CheckoutDate]
GO
ALTER TABLE [dbo].[InvoiceDetails] ADD  DEFAULT ((1)) FOR [Quantity]
GO
ALTER TABLE [dbo].[InvoiceDetails] ADD  DEFAULT ((0)) FOR [Price]
GO
ALTER TABLE [dbo].[Restaurant] ADD  DEFAULT (N'Chưa đặt tên') FOR [Name]
GO
ALTER TABLE [dbo].[Restaurant] ADD  DEFAULT (N'Chưa có địa chỉ') FOR [Address]
GO
ALTER TABLE [dbo].[Restaurant] ADD  DEFAULT (N'02633…') FOR [Phone]
GO
ALTER TABLE [dbo].[RoleAccount] ADD  DEFAULT ((1)) FOR [Actived]
GO
ALTER TABLE [dbo].[Table] ADD  DEFAULT (N'Không đặt tên') FOR [Name]
GO
ALTER TABLE [dbo].[Table] ADD  DEFAULT ((0)) FOR [Status]
GO
ALTER TABLE [dbo].[Food]  WITH CHECK ADD FOREIGN KEY([FoodCategoryID])
REFERENCES [dbo].[Category] ([ID])
GO
ALTER TABLE [dbo].[Hall]  WITH CHECK ADD FOREIGN KEY([RestaurantID])
REFERENCES [dbo].[Restaurant] ([ID])
GO
ALTER TABLE [dbo].[Invoice]  WITH CHECK ADD FOREIGN KEY([TableID])
REFERENCES [dbo].[Table] ([ID])
GO
ALTER TABLE [dbo].[InvoiceDetails]  WITH CHECK ADD FOREIGN KEY([FoodID])
REFERENCES [dbo].[Food] ([ID])
GO
ALTER TABLE [dbo].[InvoiceDetails]  WITH CHECK ADD FOREIGN KEY([InvoiceID])
REFERENCES [dbo].[Invoice] ([ID])
GO
ALTER TABLE [dbo].[RoleAccount]  WITH CHECK ADD FOREIGN KEY([AccountName])
REFERENCES [dbo].[Account] ([AccountName])
GO
ALTER TABLE [dbo].[RoleAccount]  WITH CHECK ADD FOREIGN KEY([RoleID])
REFERENCES [dbo].[Role] ([ID])
GO
ALTER TABLE [dbo].[Table]  WITH CHECK ADD FOREIGN KEY([HallID])
REFERENCES [dbo].[Hall] ([ID])
GO
/****** Object:  StoredProcedure [dbo].[Account_GetAll]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Account_GetAll]
AS
BEGIN
    SELECT * FROM Account;
END;
GO
/****** Object:  StoredProcedure [dbo].[Account_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Account_InsertUpdateDelete]
    @AccountName NVARCHAR(100),
    @Password NVARCHAR(200),
    @FullName NVARCHAR(1000),
    @Email NVARCHAR(1000),
    @Phone NVARCHAR(200),
    @Action INT
AS
BEGIN
    IF (@Action = 0) -- INSERT
    BEGIN
        INSERT INTO Account (AccountName, Password, FullName, Email, Phone)
        VALUES (@AccountName, @Password, @FullName, @Email, @Phone);
    END
    ELSE IF (@Action = 1) -- UPDATE
    BEGIN
        UPDATE Account
        SET Password = @Password,
            FullName = @FullName,
            Email = @Email,
            Phone = @Phone
        WHERE AccountName = @AccountName;
    END
    ELSE IF (@Action = 2) -- DELETE
    BEGIN
        DELETE FROM Account WHERE AccountName = @AccountName;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[Bill_GetAll]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[Bill_GetAll]
AS
BEGIN
	SELECT * FROM Invoice
END
GO
/****** Object:  StoredProcedure [dbo].[Bill_Insert_Update_Delete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Bill_Insert_Update_Delete]
    @Action NVARCHAR(10),
    @ID INT = NULL,
    @TableID INT = NULL,
    @CheckInDate DATETIME = NULL,
    @CheckOutDate DATETIME = NULL,
    @Status INT = NULL,
    @Discount FLOAT = NULL,
    @TotalAmount FLOAT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Action = 'INSERT'
    BEGIN
        INSERT INTO Bills (TableID, CheckInDate, CheckOutDate, Status, Discount, TotalAmount)
        VALUES (@TableID, @CheckInDate, @CheckOutDate, @Status, @Discount, @TotalAmount)
    END

    ELSE IF @Action = 'UPDATE'
    BEGIN
        UPDATE Bills
        SET TableID = @TableID,
            CheckInDate = @CheckInDate,
            CheckOutDate = @CheckOutDate,
            Status = @Status,
            Discount = @Discount,
            TotalAmount = @TotalAmount
        WHERE ID = @ID
    END

    ELSE IF @Action = 'DELETE'
    BEGIN
        DELETE FROM Bills WHERE ID = @ID
    END
END

GO
/****** Object:  StoredProcedure [dbo].[Bill_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[Bill_InsertUpdateDelete]
	@ID INT OUTPUT,
	@Name NVARCHAR(1000),
	@TableID INT,
	@Total INT,
	@Discount FLOAT,
	@Tax FLOAT,
	@Status INT,
	@AccountID NVARCHAR(100),
	@CheckoutDate SMALLDATETIME,
	@Action INT
AS
BEGIN
	IF @Action = 0
	BEGIN
		INSERT INTO Invoice([Name], TableID, Total, Discount, Tax, Status, AccountID, CheckoutDate)
		VALUES (@Name, @TableID, @Total, @Discount, @Tax, @Status, @AccountID, @CheckoutDate)
		SET @ID = @@IDENTITY
	END
	ELSE IF @Action = 1
	BEGIN
		UPDATE Invoice
		SET [Name] = @Name, TableID = @TableID, Total = @Total, Discount = @Discount,
			Tax = @Tax, Status = @Status, AccountID = @AccountID, CheckoutDate = @CheckoutDate
		WHERE ID = @ID
	END
	ELSE IF @Action = 2
	BEGIN
		DELETE FROM Invoice WHERE ID = @ID
	END
END
GO
/****** Object:  StoredProcedure [dbo].[BillDetail_GetBillByID]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[BillDetail_GetBillByID]
    @BillID INT
AS
BEGIN
    SELECT 
        BD.ID,
        BD.InvoiceID AS BillID,
        BD.FoodID,
        F.Name AS FoodName,
        BD.Quantity,
        BD.Price
    FROM InvoiceDetails BD
    INNER JOIN Food F ON BD.FoodID = F.ID
    WHERE BD.InvoiceID = @BillID
END
GO
/****** Object:  StoredProcedure [dbo].[BillDetail_GetByBillID]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[BillDetail_GetByBillID]
	@InvoiceID INT
AS
BEGIN
	SELECT bd.ID, bd.FoodID, f.Name AS FoodName, bd.Quantity, bd.Price
	FROM InvoiceDetails bd
	JOIN Food f ON bd.FoodID = f.ID
	WHERE bd.InvoiceID = @InvoiceID
END
GO
/****** Object:  StoredProcedure [dbo].[Category_GetAll]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create proc [dbo].[Category_GetAll]
AS
Select * From Category
GO
/****** Object:  StoredProcedure [dbo].[Category_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[Category_InsertUpdateDelete]
	@ID int output,
	@Name nvarchar(200),
	@Type int,
	@Action int
As 
	IF @Action = 0
		Begin
			Insert Into [Category] ([Name],[Type])
			Values(@Name,@Type)
			Set @ID=@@IDENTITY
		End
	Else if @Action=1
		Begin
			Update [Category] Set [Name] = @Name, [Type]=@Type
			Where [ID]=@ID
		End
	Else if @Action = 2
		Begin
			Delete from Category
			Where ID =@ID
		End
GO
/****** Object:  StoredProcedure [dbo].[Food_GetAll]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create proc [dbo].[Food_GetAll]
As
Select * from Food
GO
/****** Object:  StoredProcedure [dbo].[Food_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Thủ tục thêm, xóa, sửa bảng Food
Create PROCEDURE [dbo].[Food_InsertUpdateDelete]
	@ID int output, -- Biến ID tự tăng, khi thêm xong phải lấy ra
	@Name nvarchar(1000),
	@Unit nvarchar(100),
	@FoodCategoryID int,
	@Price int,
	@Notes nvarchar(3000),
	@Action int -- Bien cho biết thêm, xoa, hay sửa

	As
	IF @Action = 0 -- Nếu Action = 0, thêm dữ liệu
		BEGIN
			INSERT INTO [Food]
			([Name], [Unit], [FoodCategoryID], [Price], [Notes])
			VALUES (@Name, @Unit,@FoodCategoryID,@Price,@Notes)
			SET @ID = @@identity -- Thiết lập ID tự tăng
		End
	ELSE IF @Action = 1 -- Neu Action = 1, cập nhật dữ liệu
		BEGIN
			UPDATE [Food]
			SET [Name] = @Name, [Unit]=@Unit, [FoodCategoryID]=@FoodCategoryID,
			[Price]=@Price, [Notes]=@Notes
			WHERE [ID] = @ID
		End
	ELSE IF @Action = 2 -- Nếu Action = 2, xoa dữ liệu
		BEGIN
			DELETE FROM [Food] WHERE [ID] = @ID
		END
GO
/****** Object:  StoredProcedure [dbo].[Hall_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[Hall_InsertUpdateDelete]
    @ID INT OUTPUT,
    @Name NVARCHAR(1000),
    @RestaurantID INT,
    @Action INT
AS
BEGIN
    IF @Action = 0
    BEGIN
        INSERT INTO Hall ([Name], [RestaurantID])
        VALUES (@Name, @RestaurantID)
        SET @ID = SCOPE_IDENTITY()
    END
    ELSE IF @Action = 1
    BEGIN
        UPDATE Hall
        SET [Name] = @Name,
            [RestaurantID] = @RestaurantID
        WHERE [ID] = @ID
    END
    ELSE IF @Action = 2
    BEGIN
        DELETE FROM Hall
        WHERE [ID] = @ID
    END
END
GO
/****** Object:  StoredProcedure [dbo].[Invoice_CreateForTable]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Invoice_CreateForTable]
    @TableID INT,
    @AccountID NVARCHAR(100),
    @NewInvoiceID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRAN
    BEGIN TRY
        INSERT INTO Invoice(Name, TableID, Total, Discount, Tax, Status, AccountID, CheckoutDate)
        VALUES(CONCAT(N'HĐ_', @TableID,'_',REPLACE(CONVERT(VARCHAR(23), GETDATE(), 121),':','-')), @TableID, 0, 0, 0, 0, @AccountID, GETDATE());
        SET @NewInvoiceID = SCOPE_IDENTITY();

        UPDATE TableFood SET Status = N'Có khách' WHERE ID = @TableID;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[Invoice_Checkout]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Invoice_Checkout]
    @InvoiceID INT,
    @Discount FLOAT,
    @Tax FLOAT,
    @PaidAmount FLOAT,
    @AccountID NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRAN
    BEGIN TRY
        DECLARE @Total FLOAT;
        SELECT @Total = SUM(Quantity * Price) FROM InvoiceDetail WHERE InvoiceID = @InvoiceID;

        IF @Total IS NULL SET @Total = 0;

        SET @Total = @Total - ISNULL(@Discount,0) + ISNULL(@Tax,0);

        UPDATE Invoice
        SET Total = @Total, Discount = ISNULL(@Discount,0), Tax = ISNULL(@Tax,0), Status = 1, AccountID = @AccountID, CheckoutDate = GETDATE()
        WHERE ID = @InvoiceID;

        -- set table status empty (assume one invoice per table active)
        DECLARE @TableID INT;
        SELECT @TableID = TableID FROM Invoice WHERE ID = @InvoiceID;
        IF @TableID IS NOT NULL
            UPDATE TableFood SET Status = N'Trống' WHERE ID = @TableID;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[Invoice_GetAll]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Invoice_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.*, t.Name AS TableName, a.FullName AS AccountName
    FROM Invoice i
    LEFT JOIN [Table] t ON i.TableID = t.ID
    LEFT JOIN Account a ON i.AccountID = a.AccountName;
END;
GO
/****** Object:  StoredProcedure [dbo].[Invoice_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Invoice_InsertUpdateDelete]
    @ID INT,
    @Name NVARCHAR(500),
    @TableID INT,
    @Total FLOAT,
    @Discount FLOAT,
    @Tax FLOAT,
    @Status INT,
    @AccountID NVARCHAR(100),
    @CheckoutDate SMALLDATETIME,
    @Action INT  -- 0: Insert, 1: Update, 2: Delete
AS
BEGIN
    SET NOCOUNT ON;
    IF @Action = 0
    BEGIN
        INSERT INTO Invoice (Name, TableID, Total, Discount, Tax, Status, AccountID, CheckoutDate)
        VALUES (@Name, @TableID, @Total, @Discount, @Tax, @Status, @AccountID, @CheckoutDate);

        SELECT SCOPE_IDENTITY() AS NewID;
    END
    ELSE IF @Action = 1
    BEGIN
        UPDATE Invoice
        SET Name=@Name, TableID=@TableID, Total=@Total, Discount=@Discount, Tax=@Tax,
            Status=@Status, AccountID=@AccountID, CheckoutDate=@CheckoutDate
        WHERE ID=@ID;
    END
    ELSE IF @Action = 2
    BEGIN
        DELETE FROM Invoice WHERE ID=@ID;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[InvoiceDetail_DeleteByInvoiceID]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[InvoiceDetail_DeleteByInvoiceID]
    @InvoiceID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM InvoiceDetail WHERE InvoiceID = @InvoiceID;
END;
GO
/****** Object:  StoredProcedure [dbo].[InvoiceDetail_GetByInvoiceID]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[InvoiceDetail_GetByInvoiceID]
    @InvoiceID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.*, f.Name AS FoodName, f.Price AS FoodPrice
    FROM InvoiceDetails d
    LEFT JOIN Food f ON d.FoodID = f.ID
    WHERE d.InvoiceID = @InvoiceID;
END;
GO
/****** Object:  StoredProcedure [dbo].[InvoiceDetail_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[InvoiceDetail_InsertUpdateDelete]
    @ID INT,
    @InvoiceID INT,
    @FoodID INT,
    @Quantity INT,
    @Price FLOAT,
    @Action INT -- 0: Insert, 1: Update, 2: Delete
AS
BEGIN
    SET NOCOUNT ON;
    IF @Action = 0
    BEGIN
        INSERT INTO InvoiceDetails(InvoiceID, FoodID, Quantity, Price)
        VALUES(@InvoiceID, @FoodID, @Quantity, @Price);
    END
    ELSE IF @Action = 1
    BEGIN
        UPDATE InvoiceDetails
        SET FoodID=@FoodID, Quantity=@Quantity, Price=@Price
        WHERE ID=@ID;
    END
    ELSE IF @Action = 2
    BEGIN
        DELETE FROM InvoiceDetails WHERE ID=@ID;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[Restaurant_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[Restaurant_InsertUpdateDelete]
    @ID INT OUTPUT,
    @Name NVARCHAR(1000) = NULL,
    @Address NVARCHAR(3000) = NULL,
    @Phone NVARCHAR(100) = NULL,
    @Website NVARCHAR(1000) = NULL,
    @Action INT
AS
BEGIN
    IF @Action = 0
    BEGIN
        INSERT INTO Restaurant ([Name],[Address],[Phone],[Website])
        VALUES (@Name,@Address,@Phone,@Website)
        SET @ID = @@IDENTITY
    END
    ELSE IF @Action = 1
    BEGIN
        UPDATE Restaurant
        SET [Name] = @Name, [Address] = @Address, [Phone] = @Phone, [Website] = @Website
        WHERE [ID] = @ID
    END
    ELSE IF @Action = 2
    BEGIN
        DELETE FROM Restaurant WHERE [ID] = @ID
    END
END
GO
/****** Object:  StoredProcedure [dbo].[Role_GetAll]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Role_GetAll]
AS
BEGIN
    SELECT * FROM Role;
END;
GO
/****** Object:  StoredProcedure [dbo].[Role_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Role_InsertUpdateDelete]
    @ID INT,
    @RoleName NVARCHAR(1000),
    @Path NVARCHAR(3000),
    @Notes NVARCHAR(3000),
    @Action INT
AS
BEGIN
    IF (@Action = 0) -- INSERT
    BEGIN
        INSERT INTO Role (RoleName, Path, Notes)
        VALUES (@RoleName, @Path, @Notes);
    END
    ELSE IF (@Action = 1) -- UPDATE
    BEGIN
        UPDATE Role
        SET RoleName = @RoleName,
            Path = @Path,
            Notes = @Notes
        WHERE ID = @ID;
    END
    ELSE IF (@Action = 2) -- DELETE
    BEGIN
        DELETE FROM Role WHERE ID = @ID;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[RoleAccount_GetAll]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[RoleAccount_GetAll]
AS
BEGIN
    SELECT 
        ra.AccountName,
        ra.RoleID,
        a.FullName,
        r.RoleName,
        ra.Actived,
        ra.Notes
    FROM RoleAccount ra
    INNER JOIN Account a ON ra.AccountName = a.AccountName
    INNER JOIN Role r ON ra.RoleID = r.ID;
END;
GO
/****** Object:  StoredProcedure [dbo].[RoleAccount_GetByAccountName]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[RoleAccount_GetByAccountName]
    @AccountName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ra.AccountName,
        ra.RoleID,
        r.RoleName,
        ra.Actived,
        ra.Notes
    FROM RoleAccount ra
    INNER JOIN Role r ON ra.RoleID = r.ID
    WHERE ra.AccountName = @AccountName;
END;
GO
/****** Object:  StoredProcedure [dbo].[RoleAccount_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[RoleAccount_InsertUpdateDelete]
    @AccountName NVARCHAR(100),
    @RoleID INT,
    @Actived BIT,
    @Notes NVARCHAR(3000),
    @Action INT
AS
BEGIN
    IF (@Action = 0) -- INSERT
    BEGIN
        INSERT INTO RoleAccount (AccountName, RoleID, Actived, Notes)
        VALUES (@AccountName, @RoleID, @Actived, @Notes);
    END
    ELSE IF (@Action = 1) -- UPDATE
    BEGIN
        UPDATE RoleAccount
        SET Actived = @Actived,
            Notes = @Notes
        WHERE AccountName = @AccountName AND RoleID = @RoleID;
    END
    ELSE IF (@Action = 2) -- DELETE
    BEGIN
        DELETE FROM RoleAccount WHERE AccountName = @AccountName AND RoleID = @RoleID;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[Table_GetAll]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create proc [dbo].[Table_GetAll]
As
Select * from [Table]
GO
/****** Object:  StoredProcedure [dbo].[Table_InsertUpdateDelete]    Script Date: 03/11/2025 7:25:36 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[Table_InsertUpdateDelete]
    @ID INT OUTPUT,
    @TableCode NVARCHAR(200),
    @Name NVARCHAR(1000),
    @Status INT,
    @Seats INT,
    @HallID INT,
    @Action INT
AS
BEGIN
    IF @Action = 0
    BEGIN
        INSERT INTO [Table] (TableCode, Name, Status, Seats, HallID)
        VALUES (@TableCode, @Name, @Status, @Seats, @HallID)
        SET @ID = @@IDENTITY
    END
    ELSE IF @Action = 1
    BEGIN
        UPDATE [Table]
        SET TableCode = @TableCode,
            Name = @Name,
            Status = @Status,
            Seats = @Seats,
            HallID = @HallID
        WHERE ID = @ID
    END
    ELSE IF @Action = 2
    BEGIN
        DELETE FROM [Table] WHERE ID = @ID
    END
END
GO
USE [master]
GO
ALTER DATABASE [RestaurantManagement] SET  READ_WRITE 
GO
