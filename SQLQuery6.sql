USE [master]
GO
/****** Object:  Database [LibraryManagementDB]    Script Date: 2026-12-02 2:42:57 AM ******/
CREATE DATABASE [LibraryManagementDB]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'LibraryManagementDB', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\LibraryManagementDB.mdf' , SIZE = 73728KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'LibraryManagementDB_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\LibraryManagementDB_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [LibraryManagementDB] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [LibraryManagementDB].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [LibraryManagementDB] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET ARITHABORT OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [LibraryManagementDB] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [LibraryManagementDB] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET  ENABLE_BROKER 
GO
ALTER DATABASE [LibraryManagementDB] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [LibraryManagementDB] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET RECOVERY FULL 
GO
ALTER DATABASE [LibraryManagementDB] SET  MULTI_USER 
GO
ALTER DATABASE [LibraryManagementDB] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [LibraryManagementDB] SET DB_CHAINING OFF 
GO
ALTER DATABASE [LibraryManagementDB] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [LibraryManagementDB] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [LibraryManagementDB] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [LibraryManagementDB] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'LibraryManagementDB', N'ON'
GO
ALTER DATABASE [LibraryManagementDB] SET QUERY_STORE = ON
GO
ALTER DATABASE [LibraryManagementDB] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [LibraryManagementDB]
GO
/****** Object:  User [U1]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE USER [U1] FOR LOGIN [U1] WITH DEFAULT_SCHEMA=[dbo]
GO
ALTER ROLE [db_owner] ADD MEMBER [U1]
GO
/****** Object:  Table [dbo].[Authors]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Authors](
	[AuthorId] [int] IDENTITY(1,1) NOT NULL,
	[AuthorName] [nvarchar](200) NOT NULL,
	[Biography] [nvarchar](max) NULL,
	[BirthDate] [date] NULL,
	[DeathDate] [date] NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Authors] PRIMARY KEY CLUSTERED 
(
	[AuthorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BookAuthors]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookAuthors](
	[BookId] [int] NOT NULL,
	[AuthorId] [int] NOT NULL,
	[AuthorOrder] [smallint] NOT NULL,
	[Contribution] [nvarchar](100) NULL,
 CONSTRAINT [PK_BookAuthors] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[AuthorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BookCategories]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookCategories](
	[BookId] [int] NOT NULL,
	[CategoryId] [int] NOT NULL,
 CONSTRAINT [PK_BookCategories] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BookCopies]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookCopies](
	[BookCopyId] [int] IDENTITY(1,1) NOT NULL,
	[BookId] [int] NOT NULL,
	[Barcode] [varchar](50) NOT NULL,
	[LocationId] [int] NULL,
	[AcquisitionDate] [date] NULL,
	[AcquisitionPrice] [decimal](18, 2) NULL,
	[CopyCondition] [varchar](20) NOT NULL,
	[CopyStatus] [varchar](20) NOT NULL,
	[Notes] [nvarchar](500) NULL,
 CONSTRAINT [PK_BookCopies] PRIMARY KEY CLUSTERED 
(
	[BookCopyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Books]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Books](
	[BookId] [int] IDENTITY(1,1) NOT NULL,
	[ISBN] [varchar](20) NULL,
	[Title] [nvarchar](300) NOT NULL,
	[Subtitle] [nvarchar](300) NULL,
	[PublisherId] [int] NULL,
	[LanguageId] [int] NULL,
	[PublicationYear] [smallint] NULL,
	[Edition] [nvarchar](50) NULL,
	[Description] [nvarchar](max) NULL,
	[PageCount] [int] NULL,
	[CoverImagePath] [nvarchar](500) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](0) NOT NULL,
	[UpdatedAt] [datetime2](0) NULL,
 CONSTRAINT [PK_Books] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Categories]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categories](
	[CategoryId] [int] IDENTITY(1,1) NOT NULL,
	[CategoryName] [nvarchar](150) NOT NULL,
	[ParentCategoryId] [int] NULL,
	[Description] [nvarchar](500) NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED 
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EmployeeRole]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EmployeeRole](
	[EmployeeId] [int] NOT NULL,
	[Role] [varchar](20) NOT NULL,
 CONSTRAINT [PK_EmployeeRole] PRIMARY KEY CLUSTERED 
(
	[EmployeeId] ASC,
	[Role] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Employees]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Employees](
	[EmployeeId] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [nvarchar](50) NOT NULL,
	[LastName] [nvarchar](100) NOT NULL,
	[DateOfBirth] [date] NULL,
	[Email] [nvarchar](50) NOT NULL,
	[Phone] [nvarchar](50) NULL,
	[Address] [nvarchar](255) NULL,
	[Password] [nvarchar](255) NULL,
	[IsWorking] [bit] NOT NULL,
 CONSTRAINT [PK_Employees] PRIMARY KEY CLUSTERED 
(
	[EmployeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Languages]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Languages](
	[LanguageId] [int] IDENTITY(1,1) NOT NULL,
	[LanguageCode] [varchar](10) NOT NULL,
	[LanguageName] [nvarchar](100) NOT NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Languages] PRIMARY KEY CLUSTERED 
(
	[LanguageId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LoanItems]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LoanItems](
	[LoanItemId] [int] IDENTITY(1,1) NOT NULL,
	[LoanId] [int] NOT NULL,
	[BookCopyId] [int] NOT NULL,
	[DueAt] [datetime2](0) NOT NULL,
	[ReturnedAt] [datetime2](0) NULL,
	[ItemStatus] [varchar](20) NOT NULL,
	[ReturnCondition] [varchar](20) NULL,
	[Notes] [nvarchar](500) NULL,
 CONSTRAINT [PK_LoanItems] PRIMARY KEY CLUSTERED 
(
	[LoanItemId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Loans]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Loans](
	[LoanId] [int] IDENTITY(1,1) NOT NULL,
	[LoanCode] [varchar](30) NOT NULL,
	[MemberId] [int] NOT NULL,
	[EmployeeId] [int] NULL,
	[BorrowedAt] [datetime2](0) NOT NULL,
	[LoanStatus] [varchar](20) NOT NULL,
	[Notes] [nvarchar](500) NULL,
 CONSTRAINT [PK_Loans] PRIMARY KEY CLUSTERED 
(
	[LoanId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Locations]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Locations](
	[LocationId] [int] IDENTITY(1,1) NOT NULL,
	[LocationCode] [varchar](30) NOT NULL,
	[LocationName] [nvarchar](150) NOT NULL,
	[Floor] [nvarchar](30) NULL,
	[Room] [nvarchar](50) NULL,
	[Shelf] [nvarchar](50) NULL,
	[Description] [nvarchar](300) NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Locations] PRIMARY KEY CLUSTERED 
(
	[LocationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Members]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Members](
	[MemberId] [int] IDENTITY(1,1) NOT NULL,
	[MemberCode] [varchar](30) NOT NULL,
	[MemberTypeId] [int] NOT NULL,
	[FullName] [nvarchar](200) NOT NULL,
	[DateOfBirth] [date] NULL,
	[Gender] [varchar](20) NULL,
	[Email] [varchar](254) NULL,
	[Phone] [varchar](20) NULL,
	[Address] [nvarchar](300) NULL,
	[Organization] [nvarchar](200) NULL,
	[RegisteredAt] [datetime2](0) NOT NULL,
	[ExpiredAt] [date] NULL,
	[MemberStatus] [varchar](20) NOT NULL,
	[Notes] [nvarchar](500) NULL,
 CONSTRAINT [PK_Members] PRIMARY KEY CLUSTERED 
(
	[MemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MemberTypes]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MemberTypes](
	[MemberTypeId] [int] IDENTITY(1,1) NOT NULL,
	[TypeName] [nvarchar](100) NOT NULL,
	[MaxActiveLoans] [int] NOT NULL,
	[LoanPeriodDays] [int] NOT NULL,
	[MaxRenewals] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_MemberTypes] PRIMARY KEY CLUSTERED 
(
	[MemberTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Publishers]    Script Date: 2026-12-02 2:42:58 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Publishers](
	[PublisherId] [int] IDENTITY(1,1) NOT NULL,
	[PublisherName] [nvarchar](200) NOT NULL,
	[Address] [nvarchar](300) NULL,
	[Phone] [varchar](20) NULL,
	[Email] [varchar](254) NULL,
	[Website] [varchar](300) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_Publishers] PRIMARY KEY CLUSTERED 
(
	[PublisherId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Authors] ON 
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (1, N'Nguyễn Nhật Ánh', N'Nhà văn Việt Nam nổi tiếng với nhiều tác phẩm dành cho tuổi trẻ.', CAST(N'1955-05-07' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (2, N'Nam Cao', N'Nhà văn hiện thực tiêu biểu của văn học Việt Nam.', CAST(N'1915-10-29' AS Date), CAST(N'1951-11-30' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (3, N'Nguyễn Du', N'Đại thi hào dân tộc Việt Nam, tác giả Truyện Kiều.', CAST(N'1766-01-03' AS Date), CAST(N'1820-09-16' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (4, N'Tô Hoài', N'Nhà văn Việt Nam với nhiều tác phẩm văn học thiếu nhi và hiện thực.', CAST(N'1920-09-27' AS Date), CAST(N'2014-07-06' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (5, N'Xuân Quỳnh', N'Nữ nhà thơ Việt Nam với nhiều tác phẩm giàu cảm xúc.', CAST(N'1942-10-06' AS Date), CAST(N'1988-08-29' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (6, N'Vũ Trọng Phụng', N'Nhà văn, nhà báo nổi tiếng của văn học Việt Nam.', CAST(N'1912-10-20' AS Date), CAST(N'1939-10-13' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (7, N'Hồ Chí Minh', N'Nhà hoạt động cách mạng và tác giả nhiều tác phẩm văn học, chính luận.', CAST(N'1890-05-19' AS Date), CAST(N'1969-09-02' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (8, N'George Orwell', N'Nhà văn và nhà báo Anh, nổi tiếng với các tác phẩm phản địa đàng.', CAST(N'1903-06-25' AS Date), CAST(N'1950-01-21' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (9, N'J. K. Rowling', N'Tác giả loạt tiểu thuyết Harry Potter.', CAST(N'1965-07-31' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (10, N'George R. R. Martin', N'Nhà văn Mỹ nổi tiếng với A Song of Ice and Fire.', CAST(N'1948-09-20' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (11, N'J. R. R. Tolkien', N'Nhà văn và học giả Anh, tác giả The Lord of the Rings.', CAST(N'1892-01-03' AS Date), CAST(N'1973-09-02' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (12, N'Haruki Murakami', N'Nhà văn Nhật Bản nổi tiếng với phong cách pha trộn hiện thực và siêu thực.', CAST(N'1949-01-12' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (13, N'Yuval Noah Harari', N'Nhà sử học và tác giả các sách phổ biến về lịch sử loài người.', CAST(N'1976-02-24' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (14, N'Robert C. Martin', N'Tác giả và chuyên gia về kỹ nghệ phần mềm.', CAST(N'1952-12-05' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (15, N'Andrew S. Tanenbaum', N'Giáo sư và tác giả nhiều giáo trình khoa học máy tính.', CAST(N'1944-03-16' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (16, N'Brian W. Kernighan', N'Nhà khoa học máy tính và đồng tác giả nhiều sách kinh điển về lập trình.', CAST(N'1942-01-01' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (17, N'Herbert Schildt', N'Tác giả nhiều sách lập trình và công nghệ.', CAST(N'1951-10-26' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (18, N'Stephen Hawking', N'Nhà vật lý lý thuyết và tác giả nhiều sách khoa học phổ thông.', CAST(N'1942-01-08' AS Date), CAST(N'2018-03-14' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (19, N'Carl Sagan', N'Nhà thiên văn học và tác giả khoa học nổi tiếng.', CAST(N'1934-11-09' AS Date), CAST(N'1996-12-20' AS Date), 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (20, N'James Clear', N'Tác giả Atomic Habits và chuyên viết về thói quen, hành vi.', CAST(N'1986-01-22' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (21, N'Thomas H. Cormen', N'Computer scientist and co-author of Introduction to Algorithms.', CAST(N'1956-01-01' AS Date), NULL, 1)
GO
INSERT [dbo].[Authors] ([AuthorId], [AuthorName], [Biography], [BirthDate], [DeathDate], [IsActive]) VALUES (22, N'Abraham Silberschatz', N'Computer scientist and author of database and operating system textbooks.', CAST(N'1952-01-01' AS Date), NULL, 1)
GO
SET IDENTITY_INSERT [dbo].[Authors] OFF
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (1, 1, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (2, 1, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (3, 1, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (4, 4, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (5, 2, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (6, 3, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (7, 6, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (8, 13, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (9, 8, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (10, 8, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (11, 9, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (12, 10, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (13, 11, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (14, 12, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (15, 13, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (16, 14, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (17, 16, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (18, 21, 1, N'Co-author')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (19, 22, 1, N'Co-author')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (20, 15, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (21, 20, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (22, 18, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (23, 19, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (25, 11, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (26, 9, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (27, 9, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (28, 9, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (29, 9, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (30, 9, 1, N'Tác giả')
GO
INSERT [dbo].[BookAuthors] ([BookId], [AuthorId], [AuthorOrder], [Contribution]) VALUES (31, 9, 1, N'Tác giả')
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (1, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (2, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (3, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (5, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (6, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (7, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (9, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (10, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (12, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (14, 1)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (22, 2)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (23, 2)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (16, 3)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (17, 3)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (18, 3)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (19, 3)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (20, 3)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (24, 4)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (21, 5)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (8, 6)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (15, 6)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (4, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (11, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (25, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (26, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (27, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (28, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (29, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (30, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (31, 7)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (1, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (2, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (3, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (5, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (7, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (9, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (10, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (12, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (14, 8)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (6, 9)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (22, 11)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (23, 11)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (22, 12)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (23, 12)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (16, 13)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (17, 13)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (18, 13)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (19, 15)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (20, 15)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (24, 17)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (21, 18)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (8, 21)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (15, 21)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (4, 22)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (11, 22)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (25, 22)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (26, 22)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (27, 22)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (28, 22)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (29, 22)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (30, 22)
GO
INSERT [dbo].[BookCategories] ([BookId], [CategoryId]) VALUES (31, 22)
GO
SET IDENTITY_INSERT [dbo].[BookCopies] ON 
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (1, 1, N'BC-000001', 1, CAST(N'2026-08-20' AS Date), CAST(86000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (2, 1, N'BC-000002', 1, CAST(N'2026-07-20' AS Date), CAST(91000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (3, 1, N'BC-000003', 1, CAST(N'2026-06-19' AS Date), CAST(96000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (4, 2, N'BC-000004', 1, CAST(N'2026-08-03' AS Date), CAST(88000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (5, 2, N'BC-000005', 1, CAST(N'2026-07-03' AS Date), CAST(93000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (6, 2, N'BC-000006', 1, CAST(N'2026-06-02' AS Date), CAST(98000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (7, 3, N'BC-000007', 1, CAST(N'2026-07-17' AS Date), CAST(89000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (8, 3, N'BC-000008', 1, CAST(N'2026-06-16' AS Date), CAST(94000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (9, 3, N'BC-000009', 1, CAST(N'2026-05-16' AS Date), CAST(99000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (10, 4, N'BC-000010', 1, CAST(N'2026-06-30' AS Date), CAST(91000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (11, 4, N'BC-000011', 1, CAST(N'2026-05-30' AS Date), CAST(96000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (12, 4, N'BC-000012', 1, CAST(N'2026-04-29' AS Date), CAST(101000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (13, 5, N'BC-000013', 1, CAST(N'2026-06-13' AS Date), CAST(92000.00 AS Decimal(18, 2)), N'Good', N'OnLoan', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (14, 5, N'BC-000014', 1, CAST(N'2026-05-13' AS Date), CAST(97000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (15, 5, N'BC-000015', 1, CAST(N'2026-04-12' AS Date), CAST(102000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (16, 6, N'BC-000016', 1, CAST(N'2026-05-27' AS Date), CAST(93000.00 AS Decimal(18, 2)), N'Good', N'OnLoan', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (17, 6, N'BC-000017', 1, CAST(N'2026-04-26' AS Date), CAST(98000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (18, 6, N'BC-000018', 1, CAST(N'2026-03-26' AS Date), CAST(103000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (19, 7, N'BC-000019', 1, CAST(N'2026-05-10' AS Date), CAST(95000.00 AS Decimal(18, 2)), N'Good', N'OnLoan', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (20, 7, N'BC-000020', 1, CAST(N'2026-04-09' AS Date), CAST(100000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (21, 7, N'BC-000021', 1, CAST(N'2026-03-09' AS Date), CAST(105000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (22, 8, N'BC-000022', 1, CAST(N'2026-04-23' AS Date), CAST(96000.00 AS Decimal(18, 2)), N'Good', N'OnLoan', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (23, 8, N'BC-000023', 1, CAST(N'2026-03-23' AS Date), CAST(101000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (24, 8, N'BC-000024', 1, CAST(N'2026-02-20' AS Date), CAST(106000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (25, 9, N'BC-000025', 1, CAST(N'2026-04-06' AS Date), CAST(97000.00 AS Decimal(18, 2)), N'Good', N'OnLoan', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (26, 9, N'BC-000026', 1, CAST(N'2026-03-06' AS Date), CAST(102000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (27, 9, N'BC-000027', 1, CAST(N'2026-02-03' AS Date), CAST(107000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (28, 10, N'BC-000028', 1, CAST(N'2026-03-20' AS Date), CAST(99000.00 AS Decimal(18, 2)), N'Good', N'OnLoan', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (29, 10, N'BC-000029', 1, CAST(N'2026-02-17' AS Date), CAST(104000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (30, 10, N'BC-000030', 1, CAST(N'2026-01-17' AS Date), CAST(109000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (31, 11, N'BC-000031', 1, CAST(N'2026-03-03' AS Date), CAST(100000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (32, 11, N'BC-000032', 1, CAST(N'2026-01-31' AS Date), CAST(105000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (33, 11, N'BC-000033', 1, CAST(N'2025-12-31' AS Date), CAST(110000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (34, 12, N'BC-000034', 1, CAST(N'2026-02-14' AS Date), CAST(102000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (35, 12, N'BC-000035', 1, CAST(N'2026-01-14' AS Date), CAST(107000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (36, 12, N'BC-000036', 1, CAST(N'2025-12-14' AS Date), CAST(112000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (37, 13, N'BC-000037', 1, CAST(N'2026-01-28' AS Date), CAST(103000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (38, 13, N'BC-000038', 1, CAST(N'2025-12-28' AS Date), CAST(108000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (39, 13, N'BC-000039', 1, CAST(N'2025-11-27' AS Date), CAST(113000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (40, 14, N'BC-000040', 1, CAST(N'2026-01-11' AS Date), CAST(104000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (41, 14, N'BC-000041', 1, CAST(N'2025-12-11' AS Date), CAST(109000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (42, 14, N'BC-000042', 1, CAST(N'2025-11-10' AS Date), CAST(114000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (43, 15, N'BC-000043', 1, CAST(N'2025-12-25' AS Date), CAST(106000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (44, 15, N'BC-000044', 1, CAST(N'2025-11-24' AS Date), CAST(111000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (45, 15, N'BC-000045', 1, CAST(N'2025-10-24' AS Date), CAST(116000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (46, 16, N'BC-000046', 1, CAST(N'2025-12-08' AS Date), CAST(107000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (47, 16, N'BC-000047', 1, CAST(N'2025-11-07' AS Date), CAST(112000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (48, 16, N'BC-000048', 1, CAST(N'2025-10-07' AS Date), CAST(117000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (49, 17, N'BC-000049', 1, CAST(N'2025-11-21' AS Date), CAST(108000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (50, 17, N'BC-000050', 1, CAST(N'2025-10-21' AS Date), CAST(113000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (51, 17, N'BC-000051', 1, CAST(N'2025-09-20' AS Date), CAST(118000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (52, 18, N'BC-000052', 1, CAST(N'2025-11-04' AS Date), CAST(110000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (53, 18, N'BC-000053', 1, CAST(N'2025-10-04' AS Date), CAST(115000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (54, 18, N'BC-000054', 1, CAST(N'2025-09-03' AS Date), CAST(120000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (55, 19, N'BC-000055', 1, CAST(N'2025-10-18' AS Date), CAST(111000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (56, 19, N'BC-000056', 1, CAST(N'2025-09-17' AS Date), CAST(116000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (57, 19, N'BC-000057', 1, CAST(N'2025-08-17' AS Date), CAST(121000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (58, 20, N'BC-000058', 1, CAST(N'2025-10-01' AS Date), CAST(113000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (59, 20, N'BC-000059', 1, CAST(N'2025-08-31' AS Date), CAST(118000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (60, 20, N'BC-000060', 1, CAST(N'2025-07-31' AS Date), CAST(123000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (61, 21, N'BC-000061', 1, CAST(N'2025-09-14' AS Date), CAST(114000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (62, 21, N'BC-000062', 1, CAST(N'2025-08-14' AS Date), CAST(119000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (63, 21, N'BC-000063', 1, CAST(N'2025-07-14' AS Date), CAST(124000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (64, 22, N'BC-000064', 1, CAST(N'2025-08-28' AS Date), CAST(115000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (65, 22, N'BC-000065', 1, CAST(N'2025-07-28' AS Date), CAST(120000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (66, 22, N'BC-000066', 1, CAST(N'2025-06-27' AS Date), CAST(125000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (67, 23, N'BC-000067', 1, CAST(N'2025-08-11' AS Date), CAST(117000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (68, 23, N'BC-000068', 1, CAST(N'2025-07-11' AS Date), CAST(122000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (69, 23, N'BC-000069', 1, CAST(N'2025-06-10' AS Date), CAST(127000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (70, 24, N'BC-000070', 1, CAST(N'2025-07-25' AS Date), CAST(118000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (71, 24, N'BC-000071', 1, CAST(N'2025-06-24' AS Date), CAST(123000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (72, 24, N'BC-000072', 1, CAST(N'2025-05-24' AS Date), CAST(128000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (73, 25, N'BC-000073', 1, CAST(N'2025-07-08' AS Date), CAST(119000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (74, 25, N'BC-000074', 1, CAST(N'2025-06-07' AS Date), CAST(124000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (75, 25, N'BC-000075', 1, CAST(N'2025-05-07' AS Date), CAST(129000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (76, 26, N'BC-000076', 1, CAST(N'2025-06-21' AS Date), CAST(121000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (77, 26, N'BC-000077', 1, CAST(N'2025-05-21' AS Date), CAST(126000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (78, 26, N'BC-000078', 1, CAST(N'2025-04-20' AS Date), CAST(131000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (79, 27, N'BC-000079', 1, CAST(N'2025-06-04' AS Date), CAST(122000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (80, 27, N'BC-000080', 1, CAST(N'2025-05-04' AS Date), CAST(127000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (81, 27, N'BC-000081', 1, CAST(N'2025-04-03' AS Date), CAST(132000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (82, 28, N'BC-000082', 1, CAST(N'2025-05-18' AS Date), CAST(124000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (83, 28, N'BC-000083', 1, CAST(N'2025-04-17' AS Date), CAST(129000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (84, 28, N'BC-000084', 1, CAST(N'2025-03-17' AS Date), CAST(134000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (85, 29, N'BC-000085', 1, CAST(N'2025-05-01' AS Date), CAST(125000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (86, 29, N'BC-000086', 1, CAST(N'2025-03-31' AS Date), CAST(130000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (87, 29, N'BC-000087', 1, CAST(N'2025-02-28' AS Date), CAST(135000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (88, 30, N'BC-000088', 1, CAST(N'2025-04-14' AS Date), CAST(126000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (89, 30, N'BC-000089', 1, CAST(N'2025-03-14' AS Date), CAST(131000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (90, 30, N'BC-000090', 1, CAST(N'2025-02-11' AS Date), CAST(136000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (91, 31, N'BC-000091', 1, CAST(N'2025-03-28' AS Date), CAST(128000.00 AS Decimal(18, 2)), N'Good', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (92, 31, N'BC-000092', 1, CAST(N'2025-02-25' AS Date), CAST(133000.00 AS Decimal(18, 2)), N'New', N'Available', NULL)
GO
INSERT [dbo].[BookCopies] ([BookCopyId], [BookId], [Barcode], [LocationId], [AcquisitionDate], [AcquisitionPrice], [CopyCondition], [CopyStatus], [Notes]) VALUES (93, 31, N'BC-000093', 1, CAST(N'2025-01-25' AS Date), CAST(138000.00 AS Decimal(18, 2)), N'Fair', N'Available', N'Bản dự phòng')
GO
SET IDENTITY_INSERT [dbo].[BookCopies] OFF
GO
SET IDENTITY_INSERT [dbo].[Books] ON 
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'9786041123456', N'Tôi thấy hoa vàng trên cỏ xanh', NULL, 1, 1, 2010, N'Tái bản', N'Tác phẩm văn học nổi tiếng dành cho tuổi trẻ.', 378, N'/covers/hoa-vang-tren-co-xanh.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'9786042123457', N'Mắt biếc', NULL, 1, 1, 1990, N'Tái bản', N'Câu chuyện tình yêu tuổi học trò.', 320, N'/covers/mat-biec.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, N'9786043123458', N'Cho tôi xin một vé đi tuổi thơ', NULL, 1, 1, 2008, N'Tái bản', N'Những ký ức trong trẻo về tuổi thơ.', 260, N'/covers/ve-di-tuoi-tho.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (4, N'9786044123459', N'Dế Mèn phiêu lưu ký', NULL, 2, 1, 1941, N'Tái bản', N'Tác phẩm thiếu nhi kinh điển của văn học Việt Nam.', 180, N'/covers/de-men.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (5, N'9786045123460', N'Chí Phèo', NULL, 4, 1, 1941, N'Tái bản', N'Tác phẩm tiêu biểu của Nam Cao.', 150, N'/covers/chi-pheo.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (6, N'9786046123461', N'Truyện Kiều', NULL, 4, 1, 1820, N'Tái bản', N'Tác phẩm kinh điển của Nguyễn Du.', 220, N'/covers/truyen-kieu.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (7, N'9786047123462', N'Số đỏ', NULL, 4, 1, 1936, N'Tái bản', N'Tiểu thuyết trào phúng nổi tiếng.', 300, N'/covers/so-do.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (8, N'9786048123463', N'Sapiens', N'Lược sử loài người', 1, 1, 2011, N'Tái bản', N'Khảo cứu lịch sử và tiến trình phát triển của loài người.', 520, N'/covers/sapiens.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (9, N'9780141185064', N'1984', NULL, 6, 2, 1949, N'New Edition', N'Dystopian novel by George Orwell.', 328, N'/covers/1984.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (10, N'9780141036144', N'Animal Farm', NULL, 6, 2, 1945, N'New Edition', N'A political satire and allegorical novella.', 112, N'/covers/animal-farm.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (11, N'9780747532743', N'Harry Potter and the Philosopher''s Stone', NULL, 6, 2, 1997, N'Paperback', N'The first novel in the Harry Potter series.', 352, N'/covers/harry-potter-1.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (12, N'9780553103540', N'A Game of Thrones', NULL, 6, 2, 1996, N'Paperback', N'The first novel in A Song of Ice and Fire.', 694, N'/covers/game-of-thrones.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (13, N'9780261102385', N'The Lord of the Rings', NULL, 7, 2, 1954, N'50th Anniversary', N'Classic high fantasy novel.', 1178, N'/covers/lord-of-the-rings.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (14, N'9780307476463', N'Kafka on the Shore', NULL, 7, 2, 2002, N'Paperback', N'Novel by Haruki Murakami.', 505, N'/covers/kafka-on-the-shore.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (15, N'9780062316097', N'Sapiens', N'A Brief History of Humankind', 7, 2, 2015, N'Illustrated', N'A broad history of humankind.', 464, N'/covers/sapiens-en.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (16, N'9780132350884', N'Clean Code', N'A Handbook of Agile Software Craftsmanship', 6, 2, 2008, N'1st Edition', N'Practical guide to writing clean software.', 464, N'/covers/clean-code.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (17, N'9780131103627', N'The C Programming Language', NULL, 6, 2, 1988, N'2nd Edition', N'Classic introduction to C programming.', 272, N'/covers/c-programming.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (18, N'9780262033848', N'Introduction to Algorithms', NULL, 10, 2, 2009, N'3rd Edition', N'Comprehensive algorithms textbook.', 1312, N'/covers/algorithms.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (19, N'9780131101630', N'Operating System Concepts', NULL, 8, 2, 2018, N'10th Edition', N'Introduction to operating systems.', 1040, N'/covers/os-concepts.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (20, N'9781107180439', N'Computer Networks', NULL, 9, 2, 2010, N'5th Edition', N'Computer networking fundamentals.', 960, N'/covers/computer-networks.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (21, N'9781455586691', N'Atomic Habits', N'An Easy & Proven Way to Build Good Habits & Break Bad Ones', 6, 2, 2018, N'1st Edition', N'A practical guide to habit formation.', 320, N'/covers/atomic-habits.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (22, N'9780553380163', N'A Brief History of Time', NULL, 6, 2, 1988, N'Revised Edition', N'Popular science book about cosmology.', 256, N'/covers/brief-history-time.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (23, N'9780345376596', N'Cosmos', NULL, 6, 2, 1980, N'Illustrated', N'Popular science and astronomy.', 365, N'/covers/cosmos.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (24, N'9780525563450', N'The Psychology of Money', NULL, 6, 2, 2020, N'1st Edition', N'Lessons about wealth, greed and happiness.', 256, N'/covers/psychology-money.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (25, N'9780261103303', N'The Hobbit', NULL, 7, 2, 1937, N'Illustrated', N'Fantasy adventure novel.', 310, N'/covers/the-hobbit.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (26, N'9780439554930', N'Harry Potter and the Chamber of Secrets', NULL, 6, 2, 1998, N'Paperback', N'The second Harry Potter novel.', 341, N'/covers/harry-potter-2.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (27, N'9780439655484', N'Harry Potter and the Prisoner of Azkaban', NULL, 6, 2, 1999, N'Paperback', N'The third Harry Potter novel.', 435, N'/covers/harry-potter-3.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (28, N'9780590353427', N'Harry Potter and the Goblet of Fire', NULL, 6, 2, 2000, N'Paperback', N'The fourth Harry Potter novel.', 734, N'/covers/harry-potter-4.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (29, N'9780439139595', N'Harry Potter and the Order of the Phoenix', NULL, 6, 2, 2003, N'Paperback', N'The fifth Harry Potter novel.', 870, N'/covers/harry-potter-5.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (30, N'9780439784542', N'Harry Potter and the Half-Blood Prince', NULL, 6, 2, 2005, N'Paperback', N'The sixth Harry Potter novel.', 652, N'/covers/harry-potter-6.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Books] ([BookId], [ISBN], [Title], [Subtitle], [PublisherId], [LanguageId], [PublicationYear], [Edition], [Description], [PageCount], [CoverImagePath], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (31, N'9780545010221', N'Harry Potter and the Deathly Hallows', NULL, 6, 2, 2007, N'Paperback', N'The seventh Harry Potter novel.', 759, N'/covers/harry-potter-7.jpg', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2), NULL)
GO
SET IDENTITY_INSERT [dbo].[Books] OFF
GO
SET IDENTITY_INSERT [dbo].[Categories] ON 
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (1, N'Văn học', NULL, N'Tác phẩm văn học trong nước và quốc tế.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (2, N'Khoa học', NULL, N'Sách khoa học tự nhiên và khoa học ứng dụng.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (3, N'Công nghệ thông tin', NULL, N'Lập trình, phần mềm, hệ điều hành và máy tính.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (4, N'Kinh tế', NULL, N'Kinh tế, quản trị và kinh doanh.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (5, N'Phát triển bản thân', NULL, N'Sách về kỹ năng, thói quen và phát triển cá nhân.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (6, N'Lịch sử', NULL, N'Lịch sử Việt Nam và thế giới.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (7, N'Thiếu nhi', NULL, N'Sách dành cho trẻ em và thanh thiếu niên.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (8, N'Tiểu thuyết', 1, N'Tiểu thuyết trong nước và quốc tế.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (9, N'Thơ', 1, N'Tác phẩm thơ.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (10, N'Truyện ngắn', 1, N'Truyện ngắn.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (11, N'Vật lý', 2, N'Vật lý và vật lý thiên văn.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (12, N'Thiên văn học', 2, N'Khám phá vũ trụ và thiên văn học.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (13, N'Lập trình', 3, N'Các ngôn ngữ và kỹ thuật lập trình.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (14, N'Cơ sở dữ liệu', 3, N'Cơ sở dữ liệu và hệ quản trị cơ sở dữ liệu.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (15, N'Mạng máy tính', 3, N'Mạng máy tính và hệ điều hành mạng.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (16, N'Quản trị', 4, N'Quản trị doanh nghiệp và tổ chức.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (17, N'Kinh doanh', 4, N'Kinh doanh và khởi nghiệp.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (18, N'Thói quen', 5, N'Hình thành và thay đổi thói quen.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (19, N'Kỹ năng', 5, N'Kỹ năng cá nhân và nghề nghiệp.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (20, N'Lịch sử Việt Nam', 6, N'Lịch sử Việt Nam.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (21, N'Lịch sử thế giới', 6, N'Lịch sử thế giới.', 1)
GO
INSERT [dbo].[Categories] ([CategoryId], [CategoryName], [ParentCategoryId], [Description], [IsActive]) VALUES (22, N'Truyện thiếu nhi', 7, N'Truyện dành cho thiếu nhi.', 1)
GO
SET IDENTITY_INSERT [dbo].[Categories] OFF
GO
INSERT [dbo].[EmployeeRole] ([EmployeeId], [Role]) VALUES (1, N'Employee')
GO
INSERT [dbo].[EmployeeRole] ([EmployeeId], [Role]) VALUES (2, N'Employee')
GO
INSERT [dbo].[EmployeeRole] ([EmployeeId], [Role]) VALUES (3, N'Employee')
GO
INSERT [dbo].[EmployeeRole] ([EmployeeId], [Role]) VALUES (4, N'Employee')
GO
INSERT [dbo].[EmployeeRole] ([EmployeeId], [Role]) VALUES (5, N'Employee')
GO
INSERT [dbo].[EmployeeRole] ([EmployeeId], [Role]) VALUES (6, N'Admin')
GO
INSERT [dbo].[EmployeeRole] ([EmployeeId], [Role]) VALUES (6, N'Employee')
GO
INSERT [dbo].[EmployeeRole] ([EmployeeId], [Role]) VALUES (7, N'Admin')
GO
SET IDENTITY_INSERT [dbo].[Employees] ON 
GO
INSERT [dbo].[Employees] ([EmployeeId], [FirstName], [LastName], [DateOfBirth], [Email], [Phone], [Address], [Password], [IsWorking]) VALUES (1, N'An', N'Nguyễn', CAST(N'1990-02-15' AS Date), N'an.nguyen@library.local', N'0901000001', N'Quận 1, TP. Hồ Chí Minh', N'AQAAAAIAAYagAAAAEBynWLJU007oShRVWsdTdRM5CsM8w49Ka5kOrC155MELofAuW+f5dhkkUbmd/NIrOA==', 1)
GO
INSERT [dbo].[Employees] ([EmployeeId], [FirstName], [LastName], [DateOfBirth], [Email], [Phone], [Address], [Password], [IsWorking]) VALUES (2, N'Bình', N'Trần', CAST(N'1992-07-21' AS Date), N'binh.tran@library.local', N'0901000002', N'Quận 3, TP. Hồ Chí Minh', N'AQAAAAIAAYagAAAAEP/z+MvkyYUQ4FOGXZ4mZPGwKwQx9LCLQtwGHC/4aw8BbOmfd+MBejOOlj90f8JoEA==', 1)
GO
INSERT [dbo].[Employees] ([EmployeeId], [FirstName], [LastName], [DateOfBirth], [Email], [Phone], [Address], [Password], [IsWorking]) VALUES (3, N'Chi', N'Lê', CAST(N'1988-11-10' AS Date), N'chi.le@library.local', N'0901000003', N'Quận Thanh Xuân, Hà Nội', N'AQAAAAIAAYagAAAAEPoAFlC8HL4sB9TZRTOVHoHbEXH5j2scBu7fmYYviJKEBLomFt10PVYRaIPHTn4h5w==', 1)
GO
INSERT [dbo].[Employees] ([EmployeeId], [FirstName], [LastName], [DateOfBirth], [Email], [Phone], [Address], [Password], [IsWorking]) VALUES (4, N'Dũng', N'Phạm', CAST(N'1995-04-08' AS Date), N'dung.pham@library.local', N'0901000004', N'Quận Cầu Giấy, Hà Nội', N'AQAAAAIAAYagAAAAEAcEemtJWiibx88ASYTZYhVdDtVItb+4/BxnlRXIdpBd15gVrJ2VZFLqqMFRKeQ5zA==', 1)
GO
INSERT [dbo].[Employees] ([EmployeeId], [FirstName], [LastName], [DateOfBirth], [Email], [Phone], [Address], [Password], [IsWorking]) VALUES (5, N'Hà', N'Võ', CAST(N'1993-09-30' AS Date), N'ha.vo@library.local', N'0901000005', N'Đà Nẵng', N'AQAAAAIAAYagAAAAEKAzj0RNCK+OFAE4vYsPWtDdL7TzqP55VDJbLAGHXDDmh5Ugiyz+/Fg1YbHjEDSTmA==', 1)
GO
INSERT [dbo].[Employees] ([EmployeeId], [FirstName], [LastName], [DateOfBirth], [Email], [Phone], [Address], [Password], [IsWorking]) VALUES (6, N'Khoa', N'Đặng', CAST(N'1987-01-18' AS Date), N'khoa.dang@library.local', N'0901000006', N'Hải Phòng', N'AQAAAAIAAYagAAAAELBmQuxR+3SM+e7074N6qNRwBoiZrDUwLqicwszwgvNzB/+p4ImfP/lsokjuR7wmKg==', 1)
GO
INSERT [dbo].[Employees] ([EmployeeId], [FirstName], [LastName], [DateOfBirth], [Email], [Phone], [Address], [Password], [IsWorking]) VALUES (7, N'Nam', N'Phước', CAST(N'2002-05-14' AS Date), N'Nam@gmail.com', N'0901000009', NULL, N'AQAAAAIAAYagAAAAECsxx1OPUS0xxlFe0yOyKLC/boInucwebukD9nSkVTqS4fRf4W3cojDpKXGogN/C7w==', 1)
GO
SET IDENTITY_INSERT [dbo].[Employees] OFF
GO
SET IDENTITY_INSERT [dbo].[Languages] ON 
GO
INSERT [dbo].[Languages] ([LanguageId], [LanguageCode], [LanguageName], [IsActive]) VALUES (1, N'vi', N'Tiếng Việt', 1)
GO
INSERT [dbo].[Languages] ([LanguageId], [LanguageCode], [LanguageName], [IsActive]) VALUES (2, N'en', N'Tiếng Anh', 1)
GO
INSERT [dbo].[Languages] ([LanguageId], [LanguageCode], [LanguageName], [IsActive]) VALUES (3, N'ja', N'Tiếng Nhật', 1)
GO
INSERT [dbo].[Languages] ([LanguageId], [LanguageCode], [LanguageName], [IsActive]) VALUES (4, N'fr', N'Tiếng Pháp', 1)
GO
INSERT [dbo].[Languages] ([LanguageId], [LanguageCode], [LanguageName], [IsActive]) VALUES (5, N'de', N'Tiếng Đức', 1)
GO
INSERT [dbo].[Languages] ([LanguageId], [LanguageCode], [LanguageName], [IsActive]) VALUES (6, N'zh', N'Tiếng Trung', 1)
GO
INSERT [dbo].[Languages] ([LanguageId], [LanguageCode], [LanguageName], [IsActive]) VALUES (7, N'ko', N'Tiếng Hàn', 1)
GO
SET IDENTITY_INSERT [dbo].[Languages] OFF
GO
SET IDENTITY_INSERT [dbo].[LoanItems] ON 
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (1, 1, 1, CAST(N'2026-09-18T13:34:40.0000000' AS DateTime2), CAST(N'2026-09-15T13:34:40.0000000' AS DateTime2), N'Returned', N'Good', N'Trả đúng hạn')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (2, 2, 4, CAST(N'2026-09-23T13:34:40.0000000' AS DateTime2), CAST(N'2026-09-27T13:34:40.0000000' AS DateTime2), N'Returned', N'Fair', N'Trả trễ hạn')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (3, 3, 7, CAST(N'2026-09-21T13:34:40.0000000' AS DateTime2), CAST(N'2026-09-20T13:34:40.0000000' AS DateTime2), N'Returned', N'Good', NULL)
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (4, 4, 10, CAST(N'2026-10-03T13:34:40.0000000' AS DateTime2), CAST(N'2026-10-02T13:34:40.0000000' AS DateTime2), N'Returned', N'New', NULL)
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (5, 5, 13, CAST(N'2026-10-17T13:34:40.0000000' AS DateTime2), NULL, N'Borrowed', NULL, N'Đang mượn')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (6, 6, 16, CAST(N'2026-10-22T13:34:40.0000000' AS DateTime2), NULL, N'Borrowed', NULL, N'Đang mượn')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (7, 7, 19, CAST(N'2026-10-18T13:34:40.0000000' AS DateTime2), NULL, N'Borrowed', NULL, N'Đang mượn')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (8, 8, 22, CAST(N'2026-10-20T13:34:40.0000000' AS DateTime2), NULL, N'Borrowed', NULL, N'Đang mượn')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (9, 9, 25, CAST(N'2026-10-16T13:34:40.0000000' AS DateTime2), NULL, N'Borrowed', NULL, N'Đang mượn')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (10, 10, 28, CAST(N'2026-10-18T13:34:40.0000000' AS DateTime2), NULL, N'Borrowed', NULL, N'Đang mượn')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (11, 11, 31, CAST(N'2026-09-22T13:34:40.0000000' AS DateTime2), CAST(N'2026-09-17T13:34:40.0000000' AS DateTime2), N'Returned', N'Good', N'Thành viên VIP')
GO
INSERT [dbo].[LoanItems] ([LoanItemId], [LoanId], [BookCopyId], [DueAt], [ReturnedAt], [ItemStatus], [ReturnCondition], [Notes]) VALUES (12, 12, 34, CAST(N'2026-10-02T13:34:40.0000000' AS DateTime2), CAST(N'2026-09-29T13:34:40.0000000' AS DateTime2), N'Returned', N'Fair', N'Thành viên VIP')
GO
SET IDENTITY_INSERT [dbo].[LoanItems] OFF
GO
SET IDENTITY_INSERT [dbo].[Loans] ON 
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (1, N'LN000001', 1, 1, CAST(N'2026-08-28T13:34:40.0000000' AS DateTime2), N'Completed', N'Đã trả đầy đủ')
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (2, N'LN000002', 2, 1, CAST(N'2026-09-02T13:34:40.0000000' AS DateTime2), N'Completed', N'Đã trả đầy đủ')
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (3, N'LN000003', 3, 6, CAST(N'2026-09-07T13:34:40.0000000' AS DateTime2), N'Completed', NULL)
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (4, N'LN000004', 4, 6, CAST(N'2026-09-12T13:34:40.0000000' AS DateTime2), N'Completed', NULL)
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (5, N'LN000005', 5, 1, CAST(N'2026-09-17T13:34:40.0000000' AS DateTime2), N'Active', N'Đang mượn')
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (6, N'LN000006', 6, 6, CAST(N'2026-09-22T13:34:40.0000000' AS DateTime2), N'Active', N'Đang mượn')
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (7, N'LN000007', 7, 1, CAST(N'2026-09-27T13:34:40.0000000' AS DateTime2), N'Active', NULL)
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (8, N'LN000008', 8, 6, CAST(N'2026-09-29T13:34:40.0000000' AS DateTime2), N'Active', NULL)
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (9, N'LN000009', 9, 1, CAST(N'2026-10-02T13:34:40.0000000' AS DateTime2), N'Active', NULL)
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (10, N'LN000010', 10, 6, CAST(N'2026-10-04T13:34:40.0000000' AS DateTime2), N'Active', NULL)
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (11, N'LN000011', 11, 1, CAST(N'2026-08-08T13:34:40.0000000' AS DateTime2), N'Completed', N'Đã trả')
GO
INSERT [dbo].[Loans] ([LoanId], [LoanCode], [MemberId], [EmployeeId], [BorrowedAt], [LoanStatus], [Notes]) VALUES (12, N'LN000012', 12, 6, CAST(N'2026-08-18T13:34:40.0000000' AS DateTime2), N'Completed', N'Đã trả')
GO
SET IDENTITY_INSERT [dbo].[Loans] OFF
GO
SET IDENTITY_INSERT [dbo].[Locations] ON 
GO
INSERT [dbo].[Locations] ([LocationId], [LocationCode], [LocationName], [Floor], [Room], [Shelf], [Description], [IsActive]) VALUES (1, N'L1-A01', N'Khu Văn học A', N'Tầng 1', N'Phòng A01', N'Kệ 01', N'Văn học Việt Nam', 1)
GO
INSERT [dbo].[Locations] ([LocationId], [LocationCode], [LocationName], [Floor], [Room], [Shelf], [Description], [IsActive]) VALUES (2, N'L1-A02', N'Khu Văn học B', N'Tầng 1', N'Phòng A01', N'Kệ 02', N'Văn học nước ngoài', 1)
GO
INSERT [dbo].[Locations] ([LocationId], [LocationCode], [LocationName], [Floor], [Room], [Shelf], [Description], [IsActive]) VALUES (3, N'L1-B01', N'Khu Thiếu nhi', N'Tầng 1', N'Phòng B01', N'Kệ 01', N'Sách thiếu nhi', 1)
GO
INSERT [dbo].[Locations] ([LocationId], [LocationCode], [LocationName], [Floor], [Room], [Shelf], [Description], [IsActive]) VALUES (4, N'L2-C01', N'Khu Công nghệ', N'Tầng 2', N'Phòng C01', N'Kệ 01', N'Công nghệ thông tin', 1)
GO
INSERT [dbo].[Locations] ([LocationId], [LocationCode], [LocationName], [Floor], [Room], [Shelf], [Description], [IsActive]) VALUES (5, N'L2-C02', N'Khu Khoa học', N'Tầng 2', N'Phòng C01', N'Kệ 02', N'Khoa học tự nhiên', 1)
GO
INSERT [dbo].[Locations] ([LocationId], [LocationCode], [LocationName], [Floor], [Room], [Shelf], [Description], [IsActive]) VALUES (6, N'L2-D01', N'Khu Kinh tế', N'Tầng 2', N'Phòng D01', N'Kệ 01', N'Kinh tế và quản trị', 1)
GO
INSERT [dbo].[Locations] ([LocationId], [LocationCode], [LocationName], [Floor], [Room], [Shelf], [Description], [IsActive]) VALUES (7, N'L3-E01', N'Kho lưu trữ', N'Tầng 3', N'Phòng E01', N'Kệ 01', N'Sách ít sử dụng', 1)
GO
INSERT [dbo].[Locations] ([LocationId], [LocationCode], [LocationName], [Floor], [Room], [Shelf], [Description], [IsActive]) VALUES (8, N'L3-E02', N'Kho lưu trữ B', N'Tầng 3', N'Phòng E02', N'Kệ 02', N'Sách dự phòng', 1)
GO
SET IDENTITY_INSERT [dbo].[Locations] OFF
GO
SET IDENTITY_INSERT [dbo].[Members] ON 
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (1, N'MB000001', 1, N'Nguyễn Minh Anh', CAST(N'2003-04-12' AS Date), N'Female', N'minhanh01@example.com', N'0912000001', N'Quận 10, TP. Hồ Chí Minh', N'Đại học Kinh tế TP.HCM', CAST(N'2025-01-10T00:00:00.0000000' AS DateTime2), CAST(N'2027-01-10' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (2, N'MB000002', 1, N'Trần Quốc Bảo', CAST(N'2002-08-25' AS Date), N'Male', N'quocbao02@example.com', N'0912000002', N'Thủ Đức, TP. Hồ Chí Minh', N'Đại học Bách khoa', CAST(N'2025-02-15T00:00:00.0000000' AS DateTime2), CAST(N'2027-02-15' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (3, N'MB000003', 1, N'Lê Thùy Chi', CAST(N'2004-01-18' AS Date), N'Female', N'thuychi03@example.com', N'0912000003', N'Quận Hải Châu, Đà Nẵng', N'Đại học Đà Nẵng', CAST(N'2025-03-20T00:00:00.0000000' AS DateTime2), CAST(N'2027-03-20' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (4, N'MB000004', 1, N'Phạm Hoàng Dũng', CAST(N'2003-11-02' AS Date), N'Male', N'hoangdung04@example.com', N'0912000004', N'Quận Cầu Giấy, Hà Nội', N'Đại học Quốc gia Hà Nội', CAST(N'2025-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2027-04-01' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (5, N'MB000005', 2, N'Nguyễn Thị Lan', CAST(N'1982-05-11' AS Date), N'Female', N'lan.nguyen@example.com', N'0912000005', N'Ba Đình, Hà Nội', N'Đại học Quốc gia Hà Nội', CAST(N'2024-08-15T00:00:00.0000000' AS DateTime2), CAST(N'2027-08-15' AS Date), N'Active', N'Giảng viên')
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (6, N'MB000006', 2, N'Võ Thành Nam', CAST(N'1978-12-09' AS Date), N'Male', N'nam.vo@example.com', N'0912000006', N'Quận 3, TP. Hồ Chí Minh', N'Đại học Khoa học Tự nhiên', CAST(N'2024-09-01T00:00:00.0000000' AS DateTime2), CAST(N'2027-09-01' AS Date), N'Active', N'Giảng viên')
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (7, N'MB000007', 3, N'Đỗ Ngọc Mai', CAST(N'1990-03-17' AS Date), N'Female', N'mai.do@example.com', N'0912000007', N'Quận 7, TP. Hồ Chí Minh', N'Thư viện Trung tâm', CAST(N'2024-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2027-10-01' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (8, N'MB000008', 3, N'Hoàng Đức Long', CAST(N'1989-07-22' AS Date), N'Male', N'long.hoang@example.com', N'0912000008', N'Quận Thanh Xuân, Hà Nội', N'Thư viện Trung tâm', CAST(N'2024-11-05T00:00:00.0000000' AS DateTime2), CAST(N'2027-11-05' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (9, N'MB000009', 4, N'Nguyễn Hoàng Yến', CAST(N'1998-02-28' AS Date), N'Female', N'yen.nguyen@example.com', N'0912000009', N'Quận Bình Thạnh, TP. Hồ Chí Minh', N'Tự do', CAST(N'2026-01-10T00:00:00.0000000' AS DateTime2), CAST(N'2027-01-10' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (10, N'MB000010', 4, N'Trần Văn Phúc', CAST(N'1996-10-15' AS Date), N'Male', N'phuc.tran@example.com', N'0912000010', N'Quận Ngô Quyền, Hải Phòng', N'Tự do', CAST(N'2026-01-15T00:00:00.0000000' AS DateTime2), CAST(N'2027-01-15' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (11, N'MB000011', 5, N'Nguyễn Khánh Linh', CAST(N'1992-06-05' AS Date), N'Female', N'linh.nguyen@example.com', N'0912000011', N'Quận 1, TP. Hồ Chí Minh', N'Công ty ABC', CAST(N'2024-01-05T00:00:00.0000000' AS DateTime2), CAST(N'2027-01-05' AS Date), N'Active', N'Thành viên VIP')
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (12, N'MB000012', 5, N'Phạm Gia Huy', CAST(N'1985-09-19' AS Date), N'Male', N'huy.pham@example.com', N'0912000012', N'Quận Hoàn Kiếm, Hà Nội', N'Công ty XYZ', CAST(N'2024-02-20T00:00:00.0000000' AS DateTime2), CAST(N'2027-02-20' AS Date), N'Active', N'Thành viên VIP')
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (13, N'MB000013', 1, N'Nguyễn Tuấn Kiệt', CAST(N'2003-03-03' AS Date), N'Male', N'tuan.kiet@example.com', N'0912000013', N'Quận Liên Chiểu, Đà Nẵng', N'Đại học Đà Nẵng', CAST(N'2025-05-01T00:00:00.0000000' AS DateTime2), CAST(N'2027-05-01' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (14, N'MB000014', 1, N'Bùi Ngọc Hân', CAST(N'2004-12-11' AS Date), N'Female', N'ngoc.han@example.com', N'0912000014', N'Quận 5, TP. Hồ Chí Minh', N'Đại học Sài Gòn', CAST(N'2025-06-12T00:00:00.0000000' AS DateTime2), CAST(N'2027-06-12' AS Date), N'Active', NULL)
GO
INSERT [dbo].[Members] ([MemberId], [MemberCode], [MemberTypeId], [FullName], [DateOfBirth], [Gender], [Email], [Phone], [Address], [Organization], [RegisteredAt], [ExpiredAt], [MemberStatus], [Notes]) VALUES (15, N'MB000015', 2, N'Phan Minh Đức', CAST(N'1980-01-27' AS Date), N'Male', N'minh.duc@example.com', N'0912000015', N'Quận 1, TP. Hồ Chí Minh', N'Đại học Công nghệ', CAST(N'2024-03-18T00:00:00.0000000' AS DateTime2), CAST(N'2027-03-18' AS Date), N'Active', NULL)
GO
SET IDENTITY_INSERT [dbo].[Members] OFF
GO
SET IDENTITY_INSERT [dbo].[MemberTypes] ON 
GO
INSERT [dbo].[MemberTypes] ([MemberTypeId], [TypeName], [MaxActiveLoans], [LoanPeriodDays], [MaxRenewals], [IsActive]) VALUES (1, N'Sinh viên', 5, 21, 2, 1)
GO
INSERT [dbo].[MemberTypes] ([MemberTypeId], [TypeName], [MaxActiveLoans], [LoanPeriodDays], [MaxRenewals], [IsActive]) VALUES (2, N'Giảng viên', 10, 30, 3, 1)
GO
INSERT [dbo].[MemberTypes] ([MemberTypeId], [TypeName], [MaxActiveLoans], [LoanPeriodDays], [MaxRenewals], [IsActive]) VALUES (3, N'Nhân viên', 5, 21, 2, 1)
GO
INSERT [dbo].[MemberTypes] ([MemberTypeId], [TypeName], [MaxActiveLoans], [LoanPeriodDays], [MaxRenewals], [IsActive]) VALUES (4, N'Khách', 2, 14, 0, 1)
GO
INSERT [dbo].[MemberTypes] ([MemberTypeId], [TypeName], [MaxActiveLoans], [LoanPeriodDays], [MaxRenewals], [IsActive]) VALUES (5, N'Thành viên VIP', 15, 45, 5, 1)
GO
SET IDENTITY_INSERT [dbo].[MemberTypes] OFF
GO
SET IDENTITY_INSERT [dbo].[Publishers] ON 
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (1, N'Nhà Xuất Bản Trẻ', N'TP. Hồ Chí Minh', N'02839316289', N'info@nxbtre.vn', N'https://www.nxbtre.com.vn', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (2, N'Nhà Xuất Bản Kim Đồng', N'Hà Nội', N'02439434730', N'info@nxbkimdong.com.vn', N'https://www.nxbkimdong.com.vn', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (3, N'Nhà Xuất Bản Giáo Dục Việt Nam', N'Hà Nội', N'02438149300', N'info@nxbgd.vn', N'https://www.nxbgd.vn', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (4, N'Nhà Xuất Bản Văn Học', N'Hà Nội', N'02438221200', N'info@nxbvanhoc.vn', NULL, 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (5, N'Nhà Xuất Bản Lao Động', N'Hà Nội', N'02438515380', N'info@nxblaodong.vn', NULL, 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (6, N'Penguin Random House', N'New York, USA', N'+12127829000', N'info@penguinrandomhouse.com', N'https://www.penguinrandomhouse.com', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (7, N'HarperCollins Publishers', N'New York, USA', N'+12122074000', N'info@harpercollins.com', N'https://www.harpercollins.com', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (8, N'Oxford University Press', N'Oxford, United Kingdom', N'+441865353535', N'enquiries@oup.com', N'https://global.oup.com', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (9, N'Cambridge University Press', N'Cambridge, United Kingdom', N'+441223358331', N'info@cambridge.org', N'https://www.cambridge.org', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
INSERT [dbo].[Publishers] ([PublisherId], [PublisherName], [Address], [Phone], [Email], [Website], [IsActive], [CreatedAt]) VALUES (10, N'Springer Nature', N'Berlin, Germany', N'+4930827500', N'info@springernature.com', N'https://www.springernature.com', 1, CAST(N'2026-10-07T13:34:40.0000000' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[Publishers] OFF
GO
/****** Object:  Index [IX_BookAuthors_AuthorId]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_BookAuthors_AuthorId] ON [dbo].[BookAuthors]
(
	[AuthorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_BookCategories_CategoryId]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_BookCategories_CategoryId] ON [dbo].[BookCategories]
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_BookCopies_Barcode]    Script Date: 2026-12-02 2:42:58 AM ******/
ALTER TABLE [dbo].[BookCopies] ADD  CONSTRAINT [UQ_BookCopies_Barcode] UNIQUE NONCLUSTERED 
(
	[Barcode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_BookCopies_BookId_Status]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_BookCopies_BookId_Status] ON [dbo].[BookCopies]
(
	[BookId] ASC,
	[CopyStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_BookCopies_LocationId]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_BookCopies_LocationId] ON [dbo].[BookCopies]
(
	[LocationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Books_Title]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_Books_Title] ON [dbo].[Books]
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UX_Books_ISBN]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Books_ISBN] ON [dbo].[Books]
(
	[ISBN] ASC
)
WHERE ([ISBN] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Email_Employees]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Email_Employees] ON [dbo].[Employees]
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Languages_Code]    Script Date: 2026-12-02 2:42:58 AM ******/
ALTER TABLE [dbo].[Languages] ADD  CONSTRAINT [UQ_Languages_Code] UNIQUE NONCLUSTERED 
(
	[LanguageCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_LoanItems_BookCopyId]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_LoanItems_BookCopyId] ON [dbo].[LoanItems]
(
	[BookCopyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_LoanItems_DueAt]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_LoanItems_DueAt] ON [dbo].[LoanItems]
(
	[DueAt] ASC
)
WHERE ([ReturnedAt] IS NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_LoanItems_LoanId]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_LoanItems_LoanId] ON [dbo].[LoanItems]
(
	[LoanId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_LoanItems_ActiveCopy]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_LoanItems_ActiveCopy] ON [dbo].[LoanItems]
(
	[BookCopyId] ASC
)
WHERE ([ReturnedAt] IS NULL AND [ItemStatus]='Borrowed')
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Loans_LoanCode]    Script Date: 2026-12-02 2:42:58 AM ******/
ALTER TABLE [dbo].[Loans] ADD  CONSTRAINT [UQ_Loans_LoanCode] UNIQUE NONCLUSTERED 
(
	[LoanCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Loans_MemberId_BorrowedAt]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_Loans_MemberId_BorrowedAt] ON [dbo].[Loans]
(
	[MemberId] ASC,
	[BorrowedAt] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Loans_Status]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_Loans_Status] ON [dbo].[Loans]
(
	[LoanStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Locations_Code]    Script Date: 2026-12-02 2:42:58 AM ******/
ALTER TABLE [dbo].[Locations] ADD  CONSTRAINT [UQ_Locations_Code] UNIQUE NONCLUSTERED 
(
	[LocationCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Members_MemberCode]    Script Date: 2026-12-02 2:42:58 AM ******/
ALTER TABLE [dbo].[Members] ADD  CONSTRAINT [UQ_Members_MemberCode] UNIQUE NONCLUSTERED 
(
	[MemberCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Members_FullName]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_Members_FullName] ON [dbo].[Members]
(
	[FullName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Members_MemberTypeId]    Script Date: 2026-12-02 2:42:58 AM ******/
CREATE NONCLUSTERED INDEX [IX_Members_MemberTypeId] ON [dbo].[Members]
(
	[MemberTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_MemberTypes_TypeName]    Script Date: 2026-12-02 2:42:58 AM ******/
ALTER TABLE [dbo].[MemberTypes] ADD  CONSTRAINT [UQ_MemberTypes_TypeName] UNIQUE NONCLUSTERED 
(
	[TypeName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Authors] ADD  CONSTRAINT [DF_Authors_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[BookAuthors] ADD  CONSTRAINT [DF_BookAuthors_AuthorOrder]  DEFAULT ((1)) FOR [AuthorOrder]
GO
ALTER TABLE [dbo].[BookCopies] ADD  CONSTRAINT [DF_BookCopies_Condition]  DEFAULT ('Good') FOR [CopyCondition]
GO
ALTER TABLE [dbo].[BookCopies] ADD  CONSTRAINT [DF_BookCopies_Status]  DEFAULT ('Available') FOR [CopyStatus]
GO
ALTER TABLE [dbo].[Books] ADD  CONSTRAINT [DF_Books_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Books] ADD  CONSTRAINT [DF_Books_CreatedAt]  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Categories] ADD  CONSTRAINT [DF_Categories_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Languages] ADD  CONSTRAINT [DF_Languages_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[LoanItems] ADD  CONSTRAINT [DF_LoanItems_Status]  DEFAULT ('Borrowed') FOR [ItemStatus]
GO
ALTER TABLE [dbo].[Loans] ADD  CONSTRAINT [DF_Loans_BorrowedAt]  DEFAULT (sysdatetime()) FOR [BorrowedAt]
GO
ALTER TABLE [dbo].[Loans] ADD  CONSTRAINT [DF_Loans_Status]  DEFAULT ('Active') FOR [LoanStatus]
GO
ALTER TABLE [dbo].[Locations] ADD  CONSTRAINT [DF_Locations_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Members] ADD  CONSTRAINT [DF_Members_RegisteredAt]  DEFAULT (sysdatetime()) FOR [RegisteredAt]
GO
ALTER TABLE [dbo].[Members] ADD  CONSTRAINT [DF_Members_Status]  DEFAULT ('Active') FOR [MemberStatus]
GO
ALTER TABLE [dbo].[MemberTypes] ADD  CONSTRAINT [DF_MemberTypes_MaxLoans]  DEFAULT ((3)) FOR [MaxActiveLoans]
GO
ALTER TABLE [dbo].[MemberTypes] ADD  CONSTRAINT [DF_MemberTypes_LoanDays]  DEFAULT ((14)) FOR [LoanPeriodDays]
GO
ALTER TABLE [dbo].[MemberTypes] ADD  CONSTRAINT [DF_MemberTypes_MaxRenewals]  DEFAULT ((0)) FOR [MaxRenewals]
GO
ALTER TABLE [dbo].[MemberTypes] ADD  CONSTRAINT [DF_MemberTypes_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Publishers] ADD  CONSTRAINT [DF_Publishers_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Publishers] ADD  CONSTRAINT [DF_Publishers_CreatedAt]  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[BookAuthors]  WITH CHECK ADD  CONSTRAINT [FK_BookAuthors_Authors] FOREIGN KEY([AuthorId])
REFERENCES [dbo].[Authors] ([AuthorId])
GO
ALTER TABLE [dbo].[BookAuthors] CHECK CONSTRAINT [FK_BookAuthors_Authors]
GO
ALTER TABLE [dbo].[BookAuthors]  WITH CHECK ADD  CONSTRAINT [FK_BookAuthors_Books] FOREIGN KEY([BookId])
REFERENCES [dbo].[Books] ([BookId])
GO
ALTER TABLE [dbo].[BookAuthors] CHECK CONSTRAINT [FK_BookAuthors_Books]
GO
ALTER TABLE [dbo].[BookCategories]  WITH CHECK ADD  CONSTRAINT [FK_BookCategories_Books] FOREIGN KEY([BookId])
REFERENCES [dbo].[Books] ([BookId])
GO
ALTER TABLE [dbo].[BookCategories] CHECK CONSTRAINT [FK_BookCategories_Books]
GO
ALTER TABLE [dbo].[BookCategories]  WITH CHECK ADD  CONSTRAINT [FK_BookCategories_Categories] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[Categories] ([CategoryId])
GO
ALTER TABLE [dbo].[BookCategories] CHECK CONSTRAINT [FK_BookCategories_Categories]
GO
ALTER TABLE [dbo].[BookCopies]  WITH CHECK ADD  CONSTRAINT [FK_BookCopies_Books] FOREIGN KEY([BookId])
REFERENCES [dbo].[Books] ([BookId])
GO
ALTER TABLE [dbo].[BookCopies] CHECK CONSTRAINT [FK_BookCopies_Books]
GO
ALTER TABLE [dbo].[BookCopies]  WITH CHECK ADD  CONSTRAINT [FK_BookCopies_Locations] FOREIGN KEY([LocationId])
REFERENCES [dbo].[Locations] ([LocationId])
GO
ALTER TABLE [dbo].[BookCopies] CHECK CONSTRAINT [FK_BookCopies_Locations]
GO
ALTER TABLE [dbo].[Books]  WITH CHECK ADD  CONSTRAINT [FK_Books_Languages] FOREIGN KEY([LanguageId])
REFERENCES [dbo].[Languages] ([LanguageId])
GO
ALTER TABLE [dbo].[Books] CHECK CONSTRAINT [FK_Books_Languages]
GO
ALTER TABLE [dbo].[Books]  WITH CHECK ADD  CONSTRAINT [FK_Books_Publishers] FOREIGN KEY([PublisherId])
REFERENCES [dbo].[Publishers] ([PublisherId])
GO
ALTER TABLE [dbo].[Books] CHECK CONSTRAINT [FK_Books_Publishers]
GO
ALTER TABLE [dbo].[Categories]  WITH CHECK ADD  CONSTRAINT [FK_Categories_Parent] FOREIGN KEY([ParentCategoryId])
REFERENCES [dbo].[Categories] ([CategoryId])
GO
ALTER TABLE [dbo].[Categories] CHECK CONSTRAINT [FK_Categories_Parent]
GO
ALTER TABLE [dbo].[EmployeeRole]  WITH CHECK ADD  CONSTRAINT [FK_EmployeeRole_Employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([EmployeeId])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[EmployeeRole] CHECK CONSTRAINT [FK_EmployeeRole_Employees]
GO
ALTER TABLE [dbo].[LoanItems]  WITH CHECK ADD  CONSTRAINT [FK_LoanItems_BookCopies] FOREIGN KEY([BookCopyId])
REFERENCES [dbo].[BookCopies] ([BookCopyId])
GO
ALTER TABLE [dbo].[LoanItems] CHECK CONSTRAINT [FK_LoanItems_BookCopies]
GO
ALTER TABLE [dbo].[LoanItems]  WITH CHECK ADD  CONSTRAINT [FK_LoanItems_Loans] FOREIGN KEY([LoanId])
REFERENCES [dbo].[Loans] ([LoanId])
GO
ALTER TABLE [dbo].[LoanItems] CHECK CONSTRAINT [FK_LoanItems_Loans]
GO
ALTER TABLE [dbo].[Loans]  WITH CHECK ADD  CONSTRAINT [FK_Loans_EmployeeId] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([EmployeeId])
GO
ALTER TABLE [dbo].[Loans] CHECK CONSTRAINT [FK_Loans_EmployeeId]
GO
ALTER TABLE [dbo].[Loans]  WITH CHECK ADD  CONSTRAINT [FK_Loans_Members] FOREIGN KEY([MemberId])
REFERENCES [dbo].[Members] ([MemberId])
GO
ALTER TABLE [dbo].[Loans] CHECK CONSTRAINT [FK_Loans_Members]
GO
ALTER TABLE [dbo].[Members]  WITH CHECK ADD  CONSTRAINT [FK_Members_MemberTypes] FOREIGN KEY([MemberTypeId])
REFERENCES [dbo].[MemberTypes] ([MemberTypeId])
GO
ALTER TABLE [dbo].[Members] CHECK CONSTRAINT [FK_Members_MemberTypes]
GO
ALTER TABLE [dbo].[Authors]  WITH CHECK ADD  CONSTRAINT [CK_Authors_Dates] CHECK  (([DeathDate] IS NULL OR [BirthDate] IS NULL OR [DeathDate]>=[BirthDate]))
GO
ALTER TABLE [dbo].[Authors] CHECK CONSTRAINT [CK_Authors_Dates]
GO
ALTER TABLE [dbo].[BookAuthors]  WITH CHECK ADD  CONSTRAINT [CK_BookAuthors_Order] CHECK  (([AuthorOrder]>(0)))
GO
ALTER TABLE [dbo].[BookAuthors] CHECK CONSTRAINT [CK_BookAuthors_Order]
GO
ALTER TABLE [dbo].[BookCopies]  WITH CHECK ADD  CONSTRAINT [CK_BookCopies_AcquisitionPrice] CHECK  (([AcquisitionPrice] IS NULL OR [AcquisitionPrice]>=(0)))
GO
ALTER TABLE [dbo].[BookCopies] CHECK CONSTRAINT [CK_BookCopies_AcquisitionPrice]
GO
ALTER TABLE [dbo].[BookCopies]  WITH CHECK ADD  CONSTRAINT [CK_BookCopies_Condition] CHECK  (([CopyCondition]='Damaged' OR [CopyCondition]='Fair' OR [CopyCondition]='Good' OR [CopyCondition]='New'))
GO
ALTER TABLE [dbo].[BookCopies] CHECK CONSTRAINT [CK_BookCopies_Condition]
GO
ALTER TABLE [dbo].[BookCopies]  WITH CHECK ADD  CONSTRAINT [CK_BookCopies_Status] CHECK  (([CopyStatus]='Withdrawn' OR [CopyStatus]='Lost' OR [CopyStatus]='Reserved' OR [CopyStatus]='OnLoan' OR [CopyStatus]='Available'))
GO
ALTER TABLE [dbo].[BookCopies] CHECK CONSTRAINT [CK_BookCopies_Status]
GO
ALTER TABLE [dbo].[Books]  WITH CHECK ADD  CONSTRAINT [CK_Books_PageCount] CHECK  (([PageCount] IS NULL OR [PageCount]>(0)))
GO
ALTER TABLE [dbo].[Books] CHECK CONSTRAINT [CK_Books_PageCount]
GO
ALTER TABLE [dbo].[Books]  WITH CHECK ADD  CONSTRAINT [CK_Books_PublicationYear] CHECK  (([PublicationYear] IS NULL OR [PublicationYear]>=(1000) AND [PublicationYear]<=(9999)))
GO
ALTER TABLE [dbo].[Books] CHECK CONSTRAINT [CK_Books_PublicationYear]
GO
ALTER TABLE [dbo].[Categories]  WITH CHECK ADD  CONSTRAINT [CK_Categories_NotOwnParent] CHECK  (([ParentCategoryId] IS NULL OR [ParentCategoryId]<>[CategoryId]))
GO
ALTER TABLE [dbo].[Categories] CHECK CONSTRAINT [CK_Categories_NotOwnParent]
GO
ALTER TABLE [dbo].[EmployeeRole]  WITH CHECK ADD  CONSTRAINT [CK_EmployeeRole_Role] CHECK  (([Role]='Admin' OR [Role]='Employee'))
GO
ALTER TABLE [dbo].[EmployeeRole] CHECK CONSTRAINT [CK_EmployeeRole_Role]
GO
ALTER TABLE [dbo].[LoanItems]  WITH CHECK ADD  CONSTRAINT [CK_LoanItems_ReturnCondition] CHECK  (([ReturnCondition] IS NULL OR ([ReturnCondition]='Damaged' OR [ReturnCondition]='Fair' OR [ReturnCondition]='Good' OR [ReturnCondition]='New')))
GO
ALTER TABLE [dbo].[LoanItems] CHECK CONSTRAINT [CK_LoanItems_ReturnCondition]
GO
ALTER TABLE [dbo].[LoanItems]  WITH CHECK ADD  CONSTRAINT [CK_LoanItems_ReturnedAt] CHECK  (([ItemStatus]='Borrowed' AND [ReturnedAt] IS NULL OR ([ItemStatus]='Lost' OR [ItemStatus]='Returned') AND [ReturnedAt] IS NOT NULL))
GO
ALTER TABLE [dbo].[LoanItems] CHECK CONSTRAINT [CK_LoanItems_ReturnedAt]
GO
ALTER TABLE [dbo].[LoanItems]  WITH CHECK ADD  CONSTRAINT [CK_LoanItems_Status] CHECK  (([ItemStatus]='Lost' OR [ItemStatus]='Returned' OR [ItemStatus]='Borrowed'))
GO
ALTER TABLE [dbo].[LoanItems] CHECK CONSTRAINT [CK_LoanItems_Status]
GO
ALTER TABLE [dbo].[Loans]  WITH CHECK ADD  CONSTRAINT [CK_Loans_Status] CHECK  (([LoanStatus]='Cancelled' OR [LoanStatus]='Completed' OR [LoanStatus]='Active'))
GO
ALTER TABLE [dbo].[Loans] CHECK CONSTRAINT [CK_Loans_Status]
GO
ALTER TABLE [dbo].[Members]  WITH CHECK ADD  CONSTRAINT [CK_Members_ExpiredAt] CHECK  (([ExpiredAt] IS NULL OR [ExpiredAt]>=CONVERT([date],[RegisteredAt])))
GO
ALTER TABLE [dbo].[Members] CHECK CONSTRAINT [CK_Members_ExpiredAt]
GO
ALTER TABLE [dbo].[Members]  WITH CHECK ADD  CONSTRAINT [CK_Members_Gender] CHECK  (([Gender] IS NULL OR ([Gender]='Other' OR [Gender]='Female' OR [Gender]='Male')))
GO
ALTER TABLE [dbo].[Members] CHECK CONSTRAINT [CK_Members_Gender]
GO
ALTER TABLE [dbo].[Members]  WITH CHECK ADD  CONSTRAINT [CK_Members_Status] CHECK  (([MemberStatus]='Closed' OR [MemberStatus]='Expired' OR [MemberStatus]='Suspended' OR [MemberStatus]='Active'))
GO
ALTER TABLE [dbo].[Members] CHECK CONSTRAINT [CK_Members_Status]
GO
ALTER TABLE [dbo].[MemberTypes]  WITH CHECK ADD  CONSTRAINT [CK_MemberTypes_LoanDays] CHECK  (([LoanPeriodDays]>(0)))
GO
ALTER TABLE [dbo].[MemberTypes] CHECK CONSTRAINT [CK_MemberTypes_LoanDays]
GO
ALTER TABLE [dbo].[MemberTypes]  WITH CHECK ADD  CONSTRAINT [CK_MemberTypes_MaxLoans] CHECK  (([MaxActiveLoans]>=(0)))
GO
ALTER TABLE [dbo].[MemberTypes] CHECK CONSTRAINT [CK_MemberTypes_MaxLoans]
GO
ALTER TABLE [dbo].[MemberTypes]  WITH CHECK ADD  CONSTRAINT [CK_MemberTypes_MaxRenewals] CHECK  (([MaxRenewals]>=(0)))
GO
ALTER TABLE [dbo].[MemberTypes] CHECK CONSTRAINT [CK_MemberTypes_MaxRenewals]
GO
USE [master]
GO
ALTER DATABASE [LibraryManagementDB] SET  READ_WRITE 
GO
