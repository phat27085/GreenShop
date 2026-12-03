IF DB_ID(N'GreenShop') IS NULL
BEGIN
    CREATE DATABASE [GreenShop];
END
GO
USE [GreenShop]
GO
/****** Object:  Table [dbo].[AdminUser]    Script Date: 3/21/2026 11:20:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AdminUser](
	[UserAdmin] [varchar](30) NOT NULL,
	[PassAdmin] [varchar](30) NOT NULL,
	[HoTen] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[UserAdmin] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChiTietDonHang]    Script Date: 3/21/2026 11:20:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietDonHang](
	[MaDonHang] [int] NOT NULL,
	[MaSP] [int] NOT NULL,
	[SoLuong] [int] NULL,
	[DonGia] [decimal](18, 0) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDonHang] ASC,
	[MaSP] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DonHang]    Script Date: 3/21/2026 11:20:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DonHang](
	[MaDonHang] [int] IDENTITY(1,1) NOT NULL,
	[DaThanhToan] [bit] NULL,
	[TinhTrangGiaoHang] [int] NULL,
	[NgayDat] [datetime] NULL,
	[MaKH] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDonHang] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[KhachHang]    Script Date: 3/21/2026 11:20:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[KhachHang](
	[MaKH] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](50) NULL,
	[TaiKhoan] [varchar](50) NULL,
	[MatKhau] [varchar](50) NULL,
	[Email] [varchar](100) NULL,
	[DiaChi] [nvarchar](200) NULL,
	[DienThoai] [varchar](50) NULL,
	[NgaySinh] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaKH] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LoaiSanPham]    Script Date: 3/21/2026 11:20:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LoaiSanPham](
	[MaLoai] [int] IDENTITY(1,1) NOT NULL,
	[TenLoai] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLoai] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SanPham]    Script Date: 3/21/2026 11:20:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SanPham](
	[MaSP] [int] IDENTITY(1,1) NOT NULL,
	[TenSP] [nvarchar](200) NOT NULL,
	[GiaBan] [decimal](18, 0) NULL,
	[MoTa] [nvarchar](max) NULL,
	[AnhBia] [varchar](50) NULL,
	[NgayCapNhat] [datetime] NULL,
	[SoLuongTon] [int] NULL,
	[MaLoai] [int] NULL,
	[IsDeleted] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaSP] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
INSERT [dbo].[AdminUser] ([UserAdmin], [PassAdmin], [HoTen]) VALUES (N'admin', N'123456', N'Nguyễn Trần Tấn Phát')
GO
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (1, 1, 1, CAST(150000 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (2, 1, 1, CAST(150000 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (3, 5, 1, CAST(456456 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (3, 8, 2, CAST(1234456 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (4, 9, 10, CAST(756756 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (5, 9, 1, CAST(756756 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (6, 10, 1, CAST(657 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (8, 9, 1, CAST(756756 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (8, 10, 1, CAST(657 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (9, 21, 1, CAST(130000 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (10, 20, 1, CAST(140000 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (11, 18, 1, CAST(160000 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (12, 18, 1, CAST(160000 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (13, 18, 1, CAST(160000 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (14, 18, 1, CAST(160000 AS Decimal(18, 0)))
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSP], [SoLuong], [DonGia]) VALUES (15, 18, 1, CAST(160000 AS Decimal(18, 0)))
GO
SET IDENTITY_INSERT [dbo].[DonHang] ON 

INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (1, 1, 1, CAST(N'2026-01-28T00:11:40.550' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (2, 1, 1, CAST(N'2026-01-28T00:44:46.997' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (3, 1, 1, CAST(N'2026-03-03T23:48:16.933' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (4, 1, 1, CAST(N'2026-03-03T23:55:48.233' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (5, 1, 1, CAST(N'2026-03-04T10:48:42.383' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (6, 1, 1, CAST(N'2026-03-04T10:50:38.247' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (7, 1, 1, CAST(N'2026-03-05T23:05:57.897' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (8, 1, 1, CAST(N'2026-03-05T23:06:13.713' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (9, 1, 1, CAST(N'2026-03-06T00:43:33.687' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (10, 1, 1, CAST(N'2026-03-06T00:47:43.130' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (11, 0, 0, CAST(N'2026-03-07T00:46:44.210' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (12, 0, 0, CAST(N'2026-03-07T00:48:45.993' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (13, 0, 0, CAST(N'2026-03-07T00:49:47.000' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (14, 0, 0, CAST(N'2026-03-07T12:45:11.877' AS DateTime), 1)
INSERT [dbo].[DonHang] ([MaDonHang], [DaThanhToan], [TinhTrangGiaoHang], [NgayDat], [MaKH]) VALUES (15, 0, 0, CAST(N'2026-03-14T17:33:40.220' AS DateTime), 1)
SET IDENTITY_INSERT [dbo].[DonHang] OFF
GO
SET IDENTITY_INSERT [dbo].[KhachHang] ON 

INSERT [dbo].[KhachHang] ([MaKH], [HoTen], [TaiKhoan], [MatKhau], [Email], [DiaChi], [DienThoai], [NgaySinh]) VALUES (1, N'tan phat', N'admin1', N'123456', N'phat27085@gmail.com', N'12323', N'213213', CAST(N'2026-01-23T00:00:00.000' AS DateTime))
INSERT [dbo].[KhachHang] ([MaKH], [HoTen], [TaiKhoan], [MatKhau], [Email], [DiaChi], [DienThoai], [NgaySinh]) VALUES (2, N'tanphat1', N'Phat', N'123', N'phat27085@gmail.com', N'1232132', N'3224543545', CAST(N'2026-03-12T00:00:00.000' AS DateTime))
SET IDENTITY_INSERT [dbo].[KhachHang] OFF
GO
SET IDENTITY_INSERT [dbo].[LoaiSanPham] ON 

INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (1, N'Cây để bàn')
INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (2, N'Cây thủy sinh')
SET IDENTITY_INSERT [dbo].[LoaiSanPham] OFF
GO
SET IDENTITY_INSERT [dbo].[SanPham] ON 

INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (1, N'Trầu Bà Đế Vương', CAST(180000 AS Decimal(18, 0)), N'Lá to, bóng bẩy, thể hiện quyền uy và tinh thần không ngừng vươn lên của chủ sở hữu.', N'trau ba.jpg', CAST(N'2026-03-06T00:12:30.090' AS DateTime), 50, 1, 0)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (3, N'Cây Ngũ Gia Bì', CAST(135000 AS Decimal(18, 0)), N'Lá xanh quanh năm, có mùi hương nhẹ giúp xua đuổi muỗi và côn trùng tại góc làm việc.', N'ngu gia bi.jpg', CAST(N'2026-03-06T00:11:28.083' AS DateTime), 34, 1, 0)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (5, N'	Cây Xương Rồng', CAST(55000 AS Decimal(18, 0)), N'Đa dạng hình thù, ít cần tưới nước. Phù hợp cho những người bận rộn nhưng muốn không gian xanh.', N'xuong rong.jpg', CAST(N'2026-03-06T00:09:18.390' AS DateTime), 20, 1, 0)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (6, N'Cây Sen Đá', CAST(45000 AS Decimal(18, 0)), N'Nhỏ xinh với nhiều hình dáng và màu sắc. Tượng trưng cho sự kiên cường và tình bạn vĩnh cửu.', N'sen da.jpg', CAST(N'2026-03-06T00:07:53.713' AS DateTime), 16, 1, 0)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (8, N'	Cây Lưỡi Hổ Thái', CAST(85000 AS Decimal(18, 0)), N'Kích thước nhỏ gọn, có khả năng lọc sạch không khí và ban đêm nhả oxy, tốt cho giấc ngủ và sự tập trung.', N'cay luoi ho.jpg', CAST(N'2026-03-06T00:06:58.767' AS DateTime), 20, 1, 0)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (9, N'Cây Kim Tiền', CAST(120000 AS Decimal(18, 0)), N'Lá xanh mướt, mọc hướng lên trên như bàn tay hứng lộc. Cây cực kỳ dễ chăm sóc, chịu bóng tốt.', N'cay kim ngan.jpg', CAST(N'2026-03-06T00:08:13.947' AS DateTime), 44, 1, 0)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (10, N'Cây Kim Ngân', CAST(150000 AS Decimal(18, 0)), N'Thân xoắn độc đáo, tượng trưng cho 5 mệnh: Kim-Mộc-Thủy-Hỏa-Thổ, giúp gia chủ thu hút tiền tài.', N'cay kim tien.jpg', CAST(N'2026-03-06T00:08:08.917' AS DateTime), 20, 1, 0)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (14, N'Cây May Mắn', CAST(75000 AS Decimal(18, 0)), N'Kết hợp giữa cây tài lộc và lớp cỏ xanh mướt bên dưới, mang lại cảm giác bình yên, thư thái.', N'cay may man.jpg', CAST(N'2026-03-06T00:13:32.817' AS DateTime), 20, 1, NULL)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (15, N'Tùng Bồng Lai', CAST(250000 AS Decimal(18, 0)), N'Dáng cây cổ kính như một cây tùng đại thụ thu nhỏ, mang ý nghĩa trường thọ và bền bỉ.', N'tung bong lai.jpg', CAST(N'2026-03-06T00:14:39.290' AS DateTime), 20, 1, NULL)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (16, N'Cây Cẩm Nhung', CAST(65000 AS Decimal(18, 0)), N'Lá có các đường vân trắng/đỏ nổi bật. Cây ưa ẩm, rất phù hợp để trên bàn làm việc có máy lạnh.', N'cam nhung.jpg', CAST(N'2026-03-06T00:15:52.050' AS DateTime), 20, 1, NULL)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (17, N'Cây Phú Quý', CAST(145000 AS Decimal(18, 0)), N'Viền lá màu đỏ rực rỡ nổi bật trong bình thủy tinh, mang lại sự sang trọng và giàu sang.', N'phu quy.jpg', CAST(N'2026-03-06T00:16:41.087' AS DateTime), 20, 2, NULL)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (18, N'Cây Vạn Lộc', CAST(160000 AS Decimal(18, 0)), N'Lá màu hồng nhạt đẹp mắt. Trồng thủy sinh giúp quan sát bộ rễ trắng muốt rất thư giãn.', N'van loc.jpg', CAST(N'2026-03-06T00:17:40.607' AS DateTime), 15, 2, NULL)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (19, N'Trúc Phát Tài', CAST(90000 AS Decimal(18, 0)), N'Dễ tạo hình xoắn ốc hoặc tháp, biểu tượng cho sự thăng tiến nhanh chóng trong công việc.', N'phat tai.jpg', CAST(N'2026-03-06T00:18:32.330' AS DateTime), 20, 2, NULL)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (20, N'Cây Lan Ý', CAST(140000 AS Decimal(18, 0)), N'Hoa màu trắng thanh tao. Cây có khả năng lọc bỏ các khí độc từ máy tính và thiết bị điện tử.', N'lan y.jpg', CAST(N'2026-03-06T00:19:55.183' AS DateTime), 19, 2, 0)
INSERT [dbo].[SanPham] ([MaSP], [TenSP], [GiaBan], [MoTa], [AnhBia], [NgayCapNhat], [SoLuongTon], [MaLoai], [IsDeleted]) VALUES (21, N'Cây Ngọc Ngân', CAST(130000 AS Decimal(18, 0)), N'Sự kết hợp giữa sắc trắng và xanh lá, tượng trưng cho tình yêu thuần khiết và sự trung thành.', N'ngoc ngan.jpg', CAST(N'2026-03-06T00:21:39.197' AS DateTime), 19, 2, 0)
SET IDENTITY_INSERT [dbo].[SanPham] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__KhachHan__D5B8C7F0F9CC75FE]    Script Date: 3/21/2026 11:20:35 PM ******/
ALTER TABLE [dbo].[KhachHang] ADD UNIQUE NONCLUSTERED 
(
	[TaiKhoan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[DonHang] ADD  DEFAULT ((0)) FOR [DaThanhToan]
GO
ALTER TABLE [dbo].[DonHang] ADD  DEFAULT ((0)) FOR [TinhTrangGiaoHang]
GO
ALTER TABLE [dbo].[SanPham] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[ChiTietDonHang]  WITH CHECK ADD FOREIGN KEY([MaDonHang])
REFERENCES [dbo].[DonHang] ([MaDonHang])
GO
ALTER TABLE [dbo].[ChiTietDonHang]  WITH CHECK ADD FOREIGN KEY([MaSP])
REFERENCES [dbo].[SanPham] ([MaSP])
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD FOREIGN KEY([MaKH])
REFERENCES [dbo].[KhachHang] ([MaKH])
GO
ALTER TABLE [dbo].[SanPham]  WITH CHECK ADD FOREIGN KEY([MaLoai])
REFERENCES [dbo].[LoaiSanPham] ([MaLoai])
GO
