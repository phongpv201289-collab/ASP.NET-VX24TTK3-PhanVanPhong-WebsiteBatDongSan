/* Findhouses - BatDongSan. Full SQL Server schema and data export.
   Execute the entire file in SQL Server Management Studio on the target instance.
*/
USE [master];
GO

IF DB_ID(N'BatDongSan') IS NULL
    CREATE DATABASE [BatDongSan] COLLATE SQL_Latin1_General_CP1_CI_AS;
GO

USE [BatDongSan];
GO

SET XACT_ABORT ON;
SET NOCOUNT ON;
IF DB_NAME() <> N'BatDongSan'
    THROW 51400, N'Select the BatDongSan database before restoring.', 1;
IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 51401, N'This restore requires an empty BatDongSan database.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[ProductVersion] [nvarchar](32) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[LoaiBatDongSan](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TenLoai] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[MoTa] [nvarchar](250) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
 CONSTRAINT [PK_LoaiBatDongSan] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

SET ANSI_PADDING ON;

CREATE UNIQUE NONCLUSTERED INDEX [IX_LoaiBatDongSan_TenLoai] ON [dbo].[LoaiBatDongSan]
(
	[TenLoai] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[NguoiDung](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Email] [nvarchar](150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[SoDienThoai] [varchar](15) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[DiaChi] [nvarchar](250) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[MatKhauHash] [nvarchar](255) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[VaiTro] [varchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[TrangThai] [bit] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
 CONSTRAINT [PK_NguoiDung] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

SET ANSI_PADDING ON;

CREATE UNIQUE NONCLUSTERED INDEX [IX_NguoiDung_Email] ON [dbo].[NguoiDung]
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

ALTER TABLE [dbo].[NguoiDung] ADD  DEFAULT ('KhachHang') FOR [VaiTro];

ALTER TABLE [dbo].[NguoiDung] ADD  DEFAULT (CONVERT([bit],(1))) FOR [TrangThai];

ALTER TABLE [dbo].[NguoiDung] ADD  DEFAULT (getdate()) FOR [NgayTao];

SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[BatDongSan](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TieuDe] [nvarchar](200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[MoTa] [nvarchar](max) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[LoaiGiaoDich] [varchar](10) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Gia] [decimal](18, 0) NOT NULL,
	[DienTich] [float] NOT NULL,
	[TinhThanh] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[QuanHuyen] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[DiaChi] [nvarchar](250) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[SoPhongNgu] [int] NULL,
	[SoPhongTam] [int] NULL,
	[HuongNha] [nvarchar](30) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[PhapLy] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[AnhDaiDien] [nvarchar](255) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[TrangThai] [varchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[LyDoTuChoi] [nvarchar](250) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[LuotXem] [int] NOT NULL,
	[NgayDang] [datetime] NOT NULL,
	[NguoiDungId] [int] NOT NULL,
	[LoaiId] [int] NOT NULL,
 CONSTRAINT [PK_BatDongSan] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

SET ANSI_PADDING ON;

CREATE NONCLUSTERED INDEX [IX_BatDongSan_LoaiGiaoDich_TinhThanh] ON [dbo].[BatDongSan]
(
	[LoaiGiaoDich] ASC,
	[TinhThanh] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

CREATE NONCLUSTERED INDEX [IX_BatDongSan_LoaiId] ON [dbo].[BatDongSan]
(
	[LoaiId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

CREATE NONCLUSTERED INDEX [IX_BatDongSan_NguoiDungId] ON [dbo].[BatDongSan]
(
	[NguoiDungId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

CREATE NONCLUSTERED INDEX [IX_BatDongSan_TrangThai_NgayDang] ON [dbo].[BatDongSan]
(
	[TrangThai] ASC,
	[NgayDang] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

ALTER TABLE [dbo].[BatDongSan] ADD  DEFAULT ('ChoDuyet') FOR [TrangThai];

ALTER TABLE [dbo].[BatDongSan] ADD  DEFAULT ((0)) FOR [LuotXem];

ALTER TABLE [dbo].[BatDongSan] ADD  DEFAULT (getdate()) FOR [NgayDang];

ALTER TABLE [dbo].[BatDongSan]  WITH CHECK ADD  CONSTRAINT [FK_BatDongSan_LoaiBatDongSan_LoaiId] FOREIGN KEY([LoaiId])
REFERENCES [dbo].[LoaiBatDongSan] ([Id]);

ALTER TABLE [dbo].[BatDongSan] CHECK CONSTRAINT [FK_BatDongSan_LoaiBatDongSan_LoaiId];

ALTER TABLE [dbo].[BatDongSan]  WITH CHECK ADD  CONSTRAINT [FK_BatDongSan_NguoiDung_NguoiDungId] FOREIGN KEY([NguoiDungId])
REFERENCES [dbo].[NguoiDung] ([Id]);

ALTER TABLE [dbo].[BatDongSan] CHECK CONSTRAINT [FK_BatDongSan_NguoiDung_NguoiDungId];

ALTER TABLE [dbo].[BatDongSan]  WITH CHECK ADD  CONSTRAINT [CK_BDS_DienTich] CHECK  (([DienTich]>(0)));

ALTER TABLE [dbo].[BatDongSan] CHECK CONSTRAINT [CK_BDS_DienTich];

ALTER TABLE [dbo].[BatDongSan]  WITH CHECK ADD  CONSTRAINT [CK_BDS_Gia] CHECK  (([Gia]>(0)));

ALTER TABLE [dbo].[BatDongSan] CHECK CONSTRAINT [CK_BDS_Gia];

ALTER TABLE [dbo].[BatDongSan]  WITH CHECK ADD  CONSTRAINT [CK_BDS_GiaoDich] CHECK  (([LoaiGiaoDich]='ChoThue' OR [LoaiGiaoDich]='Ban'));

ALTER TABLE [dbo].[BatDongSan] CHECK CONSTRAINT [CK_BDS_GiaoDich];

ALTER TABLE [dbo].[BatDongSan]  WITH CHECK ADD  CONSTRAINT [CK_BDS_TrangThai] CHECK  (([TrangThai]='TuChoi' OR [TrangThai]='DaDuyet' OR [TrangThai]='ChoDuyet'));

ALTER TABLE [dbo].[BatDongSan] CHECK CONSTRAINT [CK_BDS_TrangThai];

SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[AnhBatDongSan](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BatDongSanId] [int] NOT NULL,
	[DuongDan] [nvarchar](255) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[LaAnhChinh] [bit] NOT NULL,
 CONSTRAINT [PK_AnhBatDongSan] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

CREATE NONCLUSTERED INDEX [IX_AnhBatDongSan_BatDongSanId] ON [dbo].[AnhBatDongSan]
(
	[BatDongSanId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

ALTER TABLE [dbo].[AnhBatDongSan] ADD  DEFAULT (CONVERT([bit],(0))) FOR [LaAnhChinh];

ALTER TABLE [dbo].[AnhBatDongSan]  WITH CHECK ADD  CONSTRAINT [FK_AnhBatDongSan_BatDongSan_BatDongSanId] FOREIGN KEY([BatDongSanId])
REFERENCES [dbo].[BatDongSan] ([Id])
ON DELETE CASCADE;

ALTER TABLE [dbo].[AnhBatDongSan] CHECK CONSTRAINT [FK_AnhBatDongSan_BatDongSan_BatDongSanId];

SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[LienHe](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BatDongSanId] [int] NOT NULL,
	[NguoiGuiId] [int] NULL,
	[HoTen] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[SoDienThoai] [varchar](15) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[NoiDung] [nvarchar](500) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[DaXuLy] [bit] NOT NULL,
	[NgayGui] [datetime] NOT NULL,
 CONSTRAINT [PK_LienHe] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

CREATE NONCLUSTERED INDEX [IX_LienHe_BatDongSanId] ON [dbo].[LienHe]
(
	[BatDongSanId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

CREATE NONCLUSTERED INDEX [IX_LienHe_NguoiGuiId] ON [dbo].[LienHe]
(
	[NguoiGuiId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

ALTER TABLE [dbo].[LienHe] ADD  DEFAULT (CONVERT([bit],(0))) FOR [DaXuLy];

ALTER TABLE [dbo].[LienHe] ADD  DEFAULT (getdate()) FOR [NgayGui];

ALTER TABLE [dbo].[LienHe]  WITH CHECK ADD  CONSTRAINT [FK_LienHe_BatDongSan_BatDongSanId] FOREIGN KEY([BatDongSanId])
REFERENCES [dbo].[BatDongSan] ([Id])
ON DELETE CASCADE;

ALTER TABLE [dbo].[LienHe] CHECK CONSTRAINT [FK_LienHe_BatDongSan_BatDongSanId];

ALTER TABLE [dbo].[LienHe]  WITH CHECK ADD  CONSTRAINT [FK_LienHe_NguoiDung_NguoiGuiId] FOREIGN KEY([NguoiGuiId])
REFERENCES [dbo].[NguoiDung] ([Id]);

ALTER TABLE [dbo].[LienHe] CHECK CONSTRAINT [FK_LienHe_NguoiDung_NguoiGuiId];

SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[YeuThich](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[NguoiDungId] [int] NOT NULL,
	[BatDongSanId] [int] NOT NULL,
	[NgayThem] [datetime] NOT NULL,
 CONSTRAINT [PK_YeuThich] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

CREATE NONCLUSTERED INDEX [IX_YeuThich_BatDongSanId] ON [dbo].[YeuThich]
(
	[BatDongSanId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

CREATE UNIQUE NONCLUSTERED INDEX [IX_YeuThich_NguoiDungId_BatDongSanId] ON [dbo].[YeuThich]
(
	[NguoiDungId] ASC,
	[BatDongSanId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

ALTER TABLE [dbo].[YeuThich] ADD  DEFAULT (getdate()) FOR [NgayThem];

ALTER TABLE [dbo].[YeuThich]  WITH CHECK ADD  CONSTRAINT [FK_YeuThich_BatDongSan_BatDongSanId] FOREIGN KEY([BatDongSanId])
REFERENCES [dbo].[BatDongSan] ([Id])
ON DELETE CASCADE;

ALTER TABLE [dbo].[YeuThich] CHECK CONSTRAINT [FK_YeuThich_BatDongSan_BatDongSanId];

ALTER TABLE [dbo].[YeuThich]  WITH CHECK ADD  CONSTRAINT [FK_YeuThich_NguoiDung_NguoiDungId] FOREIGN KEY([NguoiDungId])
REFERENCES [dbo].[NguoiDung] ([Id]);

ALTER TABLE [dbo].[YeuThich] CHECK CONSTRAINT [FK_YeuThich_NguoiDung_NguoiDungId];

INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261115122450_InitialCreate', N'10.0.8');

SET IDENTITY_INSERT [dbo].[LoaiBatDongSan] ON;

INSERT [dbo].[LoaiBatDongSan] ([Id], [TenLoai], [MoTa]) VALUES (1, N'Căn hộ chung cư', NULL);

INSERT [dbo].[LoaiBatDongSan] ([Id], [TenLoai], [MoTa]) VALUES (2, N'Nhà phố', NULL);

INSERT [dbo].[LoaiBatDongSan] ([Id], [TenLoai], [MoTa]) VALUES (3, N'Biệt thự', NULL);

INSERT [dbo].[LoaiBatDongSan] ([Id], [TenLoai], [MoTa]) VALUES (4, N'Đất nền', NULL);

INSERT [dbo].[LoaiBatDongSan] ([Id], [TenLoai], [MoTa]) VALUES (5, N'Mặt bằng kinh doanh', NULL);

SET IDENTITY_INSERT [dbo].[LoaiBatDongSan] OFF;

SET IDENTITY_INSERT [dbo].[NguoiDung] ON;

INSERT [dbo].[NguoiDung] ([Id], [HoTen], [Email], [SoDienThoai], [DiaChi], [MatKhauHash], [VaiTro], [TrangThai], [NgayTao]) VALUES (1, N'Quản trị viên', N'admin@batdongsan.vn', N'0274628220', NULL, N'$2a$11$Sqhs1rtk0HEces8gXdtbFOKSUGBpeEMyBKYArR8bScZFzv61ja9Ii', N'Admin', 1, CAST(N'2026-11-29T18:51:42.743' AS DateTime));

INSERT [dbo].[NguoiDung] ([Id], [HoTen], [Email], [SoDienThoai], [DiaChi], [MatKhauHash], [VaiTro], [TrangThai], [NgayTao]) VALUES (2, N'Phan Văn Phong', N'phongpv201289@tvu-onschool.edu.vn', N'0946733946', NULL, N'$2a$11$pEQrKM4yoArw1fnYTmWFZOECk7acoxhQBqUVnvCy2oiEklABtVRCm', N'KhachHang', 1, CAST(N'2026-11-29T19:02:18.993' AS DateTime));

INSERT [dbo].[NguoiDung] ([Id], [HoTen], [Email], [SoDienThoai], [DiaChi], [MatKhauHash], [VaiTro], [TrangThai], [NgayTao]) VALUES (3, N'Văn Phong', N'phongpv201289@tvu.edu.vn', N'0946733999', NULL, N'$2a$11$6nCK1hmUkcGBp3u7r/Vv1.h22L5XSAXYgCskfBX0LNb5hhNTLYvNW', N'KhachHang', 1, CAST(N'2026-11-29T19:20:44.407' AS DateTime));

SET IDENTITY_INSERT [dbo].[NguoiDung] OFF;

SET IDENTITY_INSERT [dbo].[BatDongSan] ON;

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (1, N'Căn hộ thoáng sáng, ban công nhìn ra công viên', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'ChoThue', CAST(12000000 AS Decimal(18, 0)), 65, N'TP. Hồ Chí Minh', N'Thủ Đức', N'15 Đường số 1, phường Trung Tâm', 2, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-1.jpg', N'DaDuyet', NULL, 25, CAST(N'2026-11-29T18:51:43.807' AS DateTime), 1, 1);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (2, N'Nhà phố hiện đại trong khu dân cư yên tĩnh', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'Ban', CAST(2150000000 AS Decimal(18, 0)), 80, N'Hà Nội', N'Cầu Giấy', N'22 Đường số 2, phường Trung Tâm', 3, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-2.jpg', N'DaDuyet', NULL, 39, CAST(N'2026-11-28T18:51:43.960' AS DateTime), 1, 2);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (3, N'Biệt thự sân vườn, không gian sống rộng mở', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'Ban', CAST(2500000000 AS Decimal(18, 0)), 95, N'TP. Hồ Chí Minh', N'Thủ Đức', N'29 Đường số 3, phường Trung Tâm', 4, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-3.jpg', N'DaDuyet', NULL, 54, CAST(N'2026-11-27T18:51:43.963' AS DateTime), 1, 3);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (4, N'Đất nền vị trí đẹp, đường ô tô thuận tiện', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'ChoThue', CAST(15000000 AS Decimal(18, 0)), 110, N'Hà Nội', N'Cầu Giấy', N'36 Đường số 4, phường Trung Tâm', NULL, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-4.jpg', N'DaDuyet', NULL, 71, CAST(N'2026-11-26T18:51:43.963' AS DateTime), 1, 4);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (5, N'Mặt bằng kinh doanh ngay trục đường chính', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'Ban', CAST(3200000000 AS Decimal(18, 0)), 125, N'TP. Hồ Chí Minh', N'Thủ Đức', N'43 Đường số 5, phường Trung Tâm', 3, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-5.jpg', N'DaDuyet', NULL, 88, CAST(N'2026-11-25T18:51:43.967' AS DateTime), 1, 5);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (6, N'Căn hộ đầy đủ nội thất, đón nắng mỗi ngày', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'Ban', CAST(3550000000 AS Decimal(18, 0)), 140, N'Hà Nội', N'Cầu Giấy', N'50 Đường số 6, phường Trung Tâm', 4, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-1.jpg', N'DaDuyet', NULL, 105, CAST(N'2026-11-24T18:51:43.967' AS DateTime), 1, 1);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (7, N'Nhà phố hai tầng gần trường học', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'ChoThue', CAST(18000000 AS Decimal(18, 0)), 155, N'TP. Hồ Chí Minh', N'Thủ Đức', N'57 Đường số 7, phường Trung Tâm', 2, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-2.jpg', N'DaDuyet', NULL, 122, CAST(N'2026-11-23T18:51:43.967' AS DateTime), 1, 2);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (8, N'Biệt thự ven đô với sân vườn xanh mát', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'Ban', CAST(4250000000 AS Decimal(18, 0)), 170, N'Hà Nội', N'Cầu Giấy', N'64 Đường số 8, phường Trung Tâm', 3, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-3.jpg', N'DaDuyet', NULL, 139, CAST(N'2026-11-22T18:51:43.967' AS DateTime), 1, 3);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (9, N'Đất nền khu dân cư, pháp lý rõ ràng', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'Ban', CAST(4600000000 AS Decimal(18, 0)), 185, N'TP. Hồ Chí Minh', N'Thủ Đức', N'71 Đường số 9, phường Trung Tâm', NULL, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-4.jpg', N'DaDuyet', NULL, 156, CAST(N'2026-11-21T18:51:43.967' AS DateTime), 1, 4);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (10, N'Mặt bằng rộng thoáng, phù hợp mở cửa hàng', N'Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.
Liên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.', N'ChoThue', CAST(21000000 AS Decimal(18, 0)), 200, N'Hà Nội', N'Cầu Giấy', N'78 Đường số 10, phường Trung Tâm', 2, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-5.jpg', N'DaDuyet', NULL, 173, CAST(N'2026-11-20T18:51:43.967' AS DateTime), 1, 5);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (11, N'Căn hộ cao cấp ở Hồ Chí Minh', N'Bán căn hộ chung cư mini / nhà phố tại đường Nguyễn Gia Trí, Phường 25, Quận Bình Thạnh, TP. Hồ Chí Minh.
- Kết cấu: 2 phòng ngủ, 1 phòng tắm, phòng khách thoáng mát, bếp đầy đủ tiện nghi.
- Vị trí trung tâm Bình Thạnh, gần các trường đại học lớn (HUTECH, Ngoại Thương, GTVT), thuận tiện di chuyển sang Quận 1 và Thủ Đức.
- Khu vực an ninh, yên tĩnh, hẻm rộng rãi, đầy đủ tiện ích xung quanh (siêu thị, chợ, bệnh viện).
- Pháp lý minh bạch, hỗ trợ sang tên nhanh chóng.', N'Ban', CAST(5000000000 AS Decimal(18, 0)), 65, N'Hồ Chí Minh', N'Quận Bình Thạnh', N'125 Đường Nguyễn Gia Trí, Quận Bình Thạnh, Thành phố Hồ Chí Minh', 2, 1, N'Đông Nam', N'Sổ hồng riêng', N'/uploads/batdongsan/a1e4135a67334ab4950d21d300ba5880.jpg', N'DaDuyet', NULL, 2, CAST(N'2026-11-29T19:15:45.593' AS DateTime), 2, 2);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (12, N'Căn hộ 2 phòng ngủ gần bến Ninh Kiều', N'Căn hộ có hai phòng ngủ, bếp liền phòng khách và ban công nhìn ra khu dân cư.', N'Ban', CAST(2450000000 AS Decimal(18, 0)), 68, N'Cần Thơ', N'Ninh Kiều', N'Khu căn hộ ven sông, phường Cái Khế', 2, 2, N'Đông Nam', N'Sổ hồng', N'/images/property-1.jpg', N'DaDuyet', NULL, 0, CAST(N'2026-11-29T19:05:16.317' AS DateTime), 2, 1);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (13, N'Cho thuê nhà phố hai tầng tại Cái Răng', N'Nhà hai tầng có sân để xe, bếp riêng và ba phòng ngủ.', N'ChoThue', CAST(11000000 AS Decimal(18, 0)), 86, N'Cần Thơ', N'Cái Răng', N'Khu dân cư Hưng Phú', 3, 2, N'Đông', NULL, N'/images/property-3.jpg', N'DaDuyet', NULL, 0, CAST(N'2026-11-29T19:08:13.637' AS DateTime), 2, 2);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (14, N'Đất nền đường nội khu tại Bình Minh', N'Lô đất vuông vức, đường nội khu có vỉa hè. Có thể hẹn xem vị trí trước khi trao đổi.', N'Ban', CAST(1580000000 AS Decimal(18, 0)), 96, N'Vĩnh Long', N'Bình Minh', N'Khu dân cư Đông Thành', NULL, NULL, N'Nam', N'Sổ hồng', N'/images/property-4.jpg', N'DaDuyet', NULL, 0, CAST(N'2026-11-29T19:11:10.960' AS DateTime), 2, 4);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (15, N'Mặt bằng tầng trệt gần trung tâm Vĩnh Long', N'Mặt bằng trống có lối đi riêng và khu vệ sinh. Phù hợp cửa hàng nhỏ hoặc văn phòng.', N'ChoThue', CAST(12500000 AS Decimal(18, 0)), 74, N'Vĩnh Long', N'TP. Vĩnh Long', N'Khu thương mại phường 1', NULL, 1, NULL, NULL, N'/images/property-5.jpg', N'DaDuyet', NULL, 0, CAST(N'2026-11-29T19:14:08.280' AS DateTime), 2, 5);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (16, N'Biệt thự có sân vườn tại Long Hồ', N'Biệt thự hai tầng có sân bên, phòng sinh hoạt chung và chỗ để ô tô.', N'Ban', CAST(6950000000 AS Decimal(18, 0)), 210, N'Vĩnh Long', N'Long Hồ', N'Khu dân cư Phú Quới', 4, 3, N'Đông Nam', N'Sổ hồng', N'/images/property-3.jpg', N'DaDuyet', NULL, 0, CAST(N'2026-11-29T19:17:05.603' AS DateTime), 2, 3);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (17, N'Cho thuê căn hộ một phòng ngủ tại Ninh Kiều', N'Căn hộ có nội thất cơ bản và logia riêng, gần siêu thị và đường lớn.', N'ChoThue', CAST(7200000 AS Decimal(18, 0)), 42, N'Cần Thơ', N'Ninh Kiều', N'Khu căn hộ An Khánh', 1, 1, N'Đông Bắc', NULL, N'/images/property-2.jpg', N'DaDuyet', NULL, 0, CAST(N'2026-11-29T19:20:02.927' AS DateTime), 2, 1);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (18, N'Nhà phố có sân trước tại Bình Thủy', N'Nhà có sân trước và ba phòng ngủ. Tin đang chờ kiểm duyệt.', N'Ban', CAST(3200000000 AS Decimal(18, 0)), 90, N'Cần Thơ', N'Bình Thủy', N'Khu dân cư Long Hòa', 3, 2, N'Nam', N'Sổ hồng', N'/images/property-3.jpg', N'ChoDuyet', NULL, 0, CAST(N'2026-11-29T19:23:00.247' AS DateTime), 2, 2);

INSERT [dbo].[BatDongSan] ([Id], [TieuDe], [MoTa], [LoaiGiaoDich], [Gia], [DienTich], [TinhThanh], [QuanHuyen], [DiaChi], [SoPhongNgu], [SoPhongTam], [HuongNha], [PhapLy], [AnhDaiDien], [TrangThai], [LyDoTuChoi], [LuotXem], [NgayDang], [NguoiDungId], [LoaiId]) VALUES (19, N'Đất nền cần bổ sung vị trí chi tiết tại Long Hồ', N'Tin minh họa trường hợp bị từ chối do thiếu địa chỉ chi tiết.', N'Ban', CAST(1450000000 AS Decimal(18, 0)), 88, N'Vĩnh Long', N'Long Hồ', N'Địa chỉ đang bổ sung', NULL, NULL, NULL, NULL, N'/images/property-4.jpg', N'TuChoi', N'Vui lòng bổ sung địa chỉ cụ thể và thông tin pháp lý trước khi gửi lại.', 0, CAST(N'2026-11-29T19:25:57.577' AS DateTime), 2, 4);

SET IDENTITY_INSERT [dbo].[BatDongSan] OFF;

SET IDENTITY_INSERT [dbo].[AnhBatDongSan] ON;

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (1, 1, N'/images/property-1.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (2, 2, N'/images/property-2.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (3, 3, N'/images/property-3.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (4, 4, N'/images/property-4.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (5, 5, N'/images/property-5.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (6, 6, N'/images/property-1.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (7, 7, N'/images/property-2.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (8, 8, N'/images/property-3.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (9, 9, N'/images/property-4.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (10, 10, N'/images/property-5.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (11, 11, N'/uploads/batdongsan/a1e4135a67334ab4950d21d300ba5880.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (12, 12, N'/images/property-1.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (13, 12, N'/images/property-2.jpg', 0);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (14, 13, N'/images/property-3.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (15, 13, N'/images/property-2.jpg', 0);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (16, 14, N'/images/property-4.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (17, 14, N'/images/property-5.jpg', 0);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (18, 15, N'/images/property-5.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (19, 15, N'/images/property-3.jpg', 0);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (20, 16, N'/images/property-3.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (21, 16, N'/images/property-1.jpg', 0);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (22, 17, N'/images/property-2.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (23, 17, N'/images/property-1.jpg', 0);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (24, 18, N'/images/property-3.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (25, 18, N'/images/property-2.jpg', 0);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (26, 19, N'/images/property-4.jpg', 1);

INSERT [dbo].[AnhBatDongSan] ([Id], [BatDongSanId], [DuongDan], [LaAnhChinh]) VALUES (27, 19, N'/images/property-5.jpg', 0);

SET IDENTITY_INSERT [dbo].[AnhBatDongSan] OFF;

SET IDENTITY_INSERT [dbo].[LienHe] ON;

INSERT [dbo].[LienHe] ([Id], [BatDongSanId], [NguoiGuiId], [HoTen], [SoDienThoai], [NoiDung], [DaXuLy], [NgayGui]) VALUES (1, 1, NULL, N'Phan Văn Phong', N'0946733946', N'Tôi muốn xem căn hộ này.', 0, CAST(N'2026-11-29T19:06:39.830' AS DateTime));

INSERT [dbo].[LienHe] ([Id], [BatDongSanId], [NguoiGuiId], [HoTen], [SoDienThoai], [NoiDung], [DaXuLy], [NgayGui]) VALUES (2, 11, 3, N'Văn Phong', N'0946733999', N'Tôi muốn xem trực tiếp căn nhà này.', 0, CAST(N'2026-11-29T19:23:21.923' AS DateTime));

INSERT [dbo].[LienHe] ([Id], [BatDongSanId], [NguoiGuiId], [HoTen], [SoDienThoai], [NoiDung], [DaXuLy], [NgayGui]) VALUES (3, 12, NULL, N'Nguyễn Minh Anh', N'0900002101', N'Tôi muốn hẹn xem căn hộ vào cuối tuần.', 0, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

INSERT [dbo].[LienHe] ([Id], [BatDongSanId], [NguoiGuiId], [HoTen], [SoDienThoai], [NoiDung], [DaXuLy], [NgayGui]) VALUES (4, 13, NULL, N'Trần Quốc Huy', N'0900002102', N'Cho tôi hỏi thời hạn thuê tối thiểu và tiền đặt cọc.', 0, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

INSERT [dbo].[LienHe] ([Id], [BatDongSanId], [NguoiGuiId], [HoTen], [SoDienThoai], [NoiDung], [DaXuLy], [NgayGui]) VALUES (5, 14, NULL, N'Lê Hoàng Nam', N'0900002103', N'Vui lòng cho tôi biết chiều rộng đường trước lô đất.', 1, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

INSERT [dbo].[LienHe] ([Id], [BatDongSanId], [NguoiGuiId], [HoTen], [SoDienThoai], [NoiDung], [DaXuLy], [NgayGui]) VALUES (6, 15, NULL, N'Phạm Ngọc Linh', N'0900002104', N'Mặt bằng có chỗ để xe cho khách không?', 0, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

INSERT [dbo].[LienHe] ([Id], [BatDongSanId], [NguoiGuiId], [HoTen], [SoDienThoai], [NoiDung], [DaXuLy], [NgayGui]) VALUES (7, 16, NULL, N'Võ Thị Thanh Trúc', N'0900002105', N'Tôi muốn hẹn xem nhà và khu sân vườn.', 1, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

INSERT [dbo].[LienHe] ([Id], [BatDongSanId], [NguoiGuiId], [HoTen], [SoDienThoai], [NoiDung], [DaXuLy], [NgayGui]) VALUES (8, 17, NULL, N'Bùi Đức Khánh', N'0900002106', N'Giá thuê căn hộ đã gồm phí dịch vụ chưa?', 0, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

SET IDENTITY_INSERT [dbo].[LienHe] OFF;

SET IDENTITY_INSERT [dbo].[YeuThich] ON;

INSERT [dbo].[YeuThich] ([Id], [NguoiDungId], [BatDongSanId], [NgayThem]) VALUES (1, 2, 1, CAST(N'2026-11-29T19:07:54.587' AS DateTime));

INSERT [dbo].[YeuThich] ([Id], [NguoiDungId], [BatDongSanId], [NgayThem]) VALUES (2, 2, 2, CAST(N'2026-11-29T19:08:00.807' AS DateTime));

INSERT [dbo].[YeuThich] ([Id], [NguoiDungId], [BatDongSanId], [NgayThem]) VALUES (3, 2, 3, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

INSERT [dbo].[YeuThich] ([Id], [NguoiDungId], [BatDongSanId], [NgayThem]) VALUES (4, 2, 4, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

INSERT [dbo].[YeuThich] ([Id], [NguoiDungId], [BatDongSanId], [NgayThem]) VALUES (5, 2, 5, CAST(N'2026-11-29T19:25:57.577' AS DateTime));

SET IDENTITY_INSERT [dbo].[YeuThich] OFF;

DBCC CHECKIDENT (N'[dbo].[LoaiBatDongSan]', RESEED, 5) WITH NO_INFOMSGS;

DBCC CHECKIDENT (N'[dbo].[NguoiDung]', RESEED, 3) WITH NO_INFOMSGS;

DBCC CHECKIDENT (N'[dbo].[BatDongSan]', RESEED, 19) WITH NO_INFOMSGS;

DBCC CHECKIDENT (N'[dbo].[AnhBatDongSan]', RESEED, 27) WITH NO_INFOMSGS;

DBCC CHECKIDENT (N'[dbo].[LienHe]', RESEED, 8) WITH NO_INFOMSGS;

DBCC CHECKIDENT (N'[dbo].[YeuThich]', RESEED, 5) WITH NO_INFOMSGS;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT DB_NAME() AS CoSoDuLieu, COUNT(*) AS SoBang
FROM sys.tables WHERE is_ms_shipped = 0;
GO
