CREATE DATABASE QLSinhVien;
GO
USE QLSinhVien;


CREATE TABLE TaiKhoan (
TenDangNhap NVARCHAR (50) PRIMARY KEY ,
MatKhau NVARCHAR (50) NOT NULL ,
);

INSERT INTO TaiKhoan VALUES (N'admin',N'123');

-- Bảng Lớp
CREATE TABLE Lop (
    MaLop VARCHAR(10) PRIMARY KEY,
    TenLop NVARCHAR(50) NOT NULL,
    Khoa NVARCHAR(50)
);

-- Bảng Sinh viên
CREATE TABLE SinhVien (
    MaSV VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(50) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(5),
    DiaChi NVARCHAR(100),
    SDT VARCHAR(15),
    MaLop VARCHAR(10),
    FOREIGN KEY (MaLop) REFERENCES Lop(MaLop)
);

-- Bảng Điểm
CREATE TABLE Diem (
    MaSV VARCHAR(10),
    MonHoc NVARCHAR(50),
    Diem FLOAT,
    PRIMARY KEY (MaSV, MonHoc),
    FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV)
);

-- Thêm dữ liệu mẫu
INSERT INTO Lop VALUES ('CNTT1', N'Công nghệ thông tin 1', N'Công nghệ thông tin');
INSERT INTO Lop VALUES ('KT01', N'Kế toán 01', N'Kinh tế');

INSERT INTO SinhVien VALUES ('SV01', N'Nguyễn Văn Nam', '2003-05-10', N'Nam', N'Hà Nội', '0901234567', 'CNTT1');
INSERT INTO SinhVien VALUES ('SV02', N'Trần Thị Sơn', '2004-08-15', N'Nữ', N'Hải Phòng', '0912345678', 'CNTT1');

INSERT INTO Diem VALUES ('SV01', N'Lập trình VB.NET', 8.5);
INSERT INTO Diem VALUES ('SV02', N'Lập trình VB.NET', 7.0);

EXEC sp_helpconstraint 'SinhVien';
ALTER TABLE SinhVien DROP CONSTRAINT FK__SinhVien__MaLop__3B75D760;

EXEC sp_helpconstraint Diem;
ALTER TABLE Diem DROP CONSTRAINT FK__Diem__MaSV__3E52440B;

