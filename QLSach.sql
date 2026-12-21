CREATE DATABASE QLSach;
GO

USE QLSach;
GO

CREATE TABLE LoaiSach (
    MaLoai INT PRIMARY KEY,
    TenLoai NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Sach (
    MaSach CHAR(6) PRIMARY KEY,
    TenSach NVARCHAR(150) NOT NULL,
    NamXB INT NOT NULL,
    MaLoai INT NOT NULL,
    CONSTRAINT FK_Sach_LoaiSach FOREIGN KEY (MaLoai) REFERENCES LoaiSach(MaLoai)
);
GO

INSERT INTO LoaiSach (MaLoai, TenLoai) VALUES
(1, N'Khoa học'),
(2, N'Đời sống'),
(3, N'Y học');
GO

INSERT INTO Sach (MaSach, TenSach, NamXB, MaLoai) VALUES
('KH0001', N'Khám phá sự sống', 2018, 1),
('KH0002', N'Hải dương học', 2018, 1),
('YH0001', N'Chuẩn đoán và điều trị', 2020, 3),
('YH0002', N'Dược Học Cổ Truyền', 2019, 3);
GO
