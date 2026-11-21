-- =========================================================================
-- SCRIPT TẠO DỮ LIỆU GIẢ LẬP PHIÊN GỬI XE ĐỂ VẼ BIỂU ĐỒ DOANH THU & DASHBOARD
-- Áp dụng cho: SQL Server - Database: hethong_baixe
-- Thời gian giả lập: Từ 2024 đến ngày 20/11/2026
-- =========================================================================

USE [hethong_baixe];
GO

SET NOCOUNT ON;

PRINT N'🚀 Đang khởi tạo thẻ NFC mẫu và nạp dữ liệu phiên gửi xe ảo...';

-- 1. Bổ sung 60 Thẻ NFC mẫu nếu chưa có
DECLARE @cardIdx INT = 1;
WHILE @cardIdx <= 60
BEGIN
    DECLARE @theId NVARCHAR(50) = CONCAT(N'NFC-CARD-', RIGHT(CONCAT(N'000', @cardIdx), 4));
    IF NOT EXISTS (SELECT 1 FROM dbo.the_nfc WHERE id = @theId)
    BEGIN
        INSERT INTO dbo.the_nfc (id, ma_in_tren_the, ngay_cap)
        VALUES (@theId, CONCAT(N'THE-', RIGHT(CONCAT(N'000', @cardIdx), 4)), DATEADD(day, -@cardIdx, GETUTCDATE()));
    END
    SET @cardIdx = @cardIdx + 1;
END
PRINT N'✅ Đã khởi tạo 60 thẻ NFC mẫu!';

-- 2. Chuẩn bị bảng tạm danh sách biển số xe mẫu phong phú
IF OBJECT_ID('tempdb..#MauXe') IS NOT NULL DROP TABLE #MauXe;
CREATE TABLE #MauXe (
    id INT IDENTITY(1,1),
    bien_so NVARCHAR(20),
    loai_xe_id INT,
    gia_co_ban DECIMAL(18,2)
);

INSERT INTO #MauXe (bien_so, loai_xe_id, gia_co_ban) VALUES
(N'29-B1 582.91', 1, 5000),
(N'29-D2 994.12', 1, 5000),
(N'30-F1 382.45', 1, 6000),
(N'29-X5 119.82', 1, 5000),
(N'59-S3 884.21', 1, 7000),
(N'43-D1 773.81', 1, 5000),
(N'14-P1 628.39', 1, 6000),
(N'36-B8 245.99', 1, 5000),
(N'30G-819.22', 2, 35000),
(N'51K-928.33', 2, 40000),
(N'29A-381.90', 2, 30000),
(N'30H-445.67', 2, 45000),
(N'51H-778.12', 2, 35000),
(N'29-MD1 092.33', 3, 3000),
(N'29-MD2 881.04', 3, 3000);

DECLARE @tongMauXe INT = (SELECT COUNT(*) FROM #MauXe);
DECLARE @nvVao UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111111';
DECLARE @nvRa UNIQUEIDENTIFIER = '22222222-2222-2222-2222-222222222222';

-- 3. Tạo dữ liệu các năm trước (Năm 2024 và Năm 2025) để biểu đồ "Theo Năm" có dữ liệu so sánh
PRINT N'⏳ Đang tạo dữ liệu cho năm 2024 và 2025...';
DECLARE @nam INT = 2024;
WHILE @nam <= 2025
BEGIN
    DECLARE @thang INT = 1;
    WHILE @thang <= 12
    BEGIN
        DECLARE @k INT = 1;
        DECLARE @soLuotTrongThang INT = 14 + (@thang % 5);
        WHILE @k <= @soLuotTrongThang
        BEGIN
            DECLARE @ngayRandom INT = 1 + ((@k * 7 + @thang) % 27);
            DECLARE @gioVao INT = 7 + ((@k * 3) % 11);
            DECLARE @thoiLuongGio INT = 1 + ((@k * 2) % 6);
            
            DECLARE @dtVao DATETIME2 = DATETIMEFROMPARTS(@nam, @thang, @ngayRandom, @gioVao, (@k * 5) % 55, 0, 0);
            DECLARE @dtRa DATETIME2 = DATEADD(hour, @thoiLuongGio, @dtVao);

            DECLARE @xeMauId INT = 1 + ((@k + @thang) % @tongMauXe);
            DECLARE @bs NVARCHAR(20), @lx INT, @gia DECIMAL(18,2);
            SELECT @bs = bien_so, @lx = loai_xe_id, @gia = gia_co_ban FROM #MauXe WHERE id = @xeMauId;

            DECLARE @tien DECIMAL(18,2) = CASE 
                WHEN @lx = 2 THEN @gia + (@thoiLuongGio * 10000)
                ELSE @gia + ((@thoiLuongGio - 1) * 2000)
            END;

            DECLARE @theNfc NVARCHAR(50) = CONCAT(N'NFC-CARD-', RIGHT(CONCAT(N'000', 1 + (@k % 40)), 4));

            INSERT INTO dbo.phien_gui_xe (id, the_nfc_id, loai_xe_id, bien_so, thoi_gian_vao, nhan_vien_vao_id, thoi_gian_ra, nhan_vien_ra_id, so_tien, trang_thai, ghi_chu)
            VALUES (NEWID(), @theNfc, @lx, @bs, @dtVao, @nvVao, @dtRa, @nvRa, @tien, N'DaRa', N'Giả lập lịch sử ' + CAST(@nam AS NVARCHAR));

            SET @k = @k + 1;
        END
        SET @thang = @thang + 1;
    END
    SET @nam = @nam + 1;
END

-- 4. Tạo dữ liệu các tháng từ Tháng 1 đến Tháng 10 năm 2026 (để biểu đồ năm 2026 đủ 12 cột)
PRINT N'⏳ Đang tạo dữ liệu từ Tháng 1 đến Tháng 10 năm 2026...';
SET @thang = 1;
WHILE @thang <= 10
BEGIN
    SET @k = 1;
    SET @soLuotTrongThang = 25 + (@thang % 8);
    WHILE @k <= @soLuotTrongThang
    BEGIN
        SET @ngayRandom = 1 + ((@k * 5 + @thang * 3) % 27);
        SET @gioVao = 6 + ((@k * 4) % 14);
        SET @thoiLuongGio = 1 + ((@k * 3) % 7);

        SET @dtVao = DATETIMEFROMPARTS(2026, @thang, @ngayRandom, @gioVao, (@k * 7) % 55, 0, 0);
        SET @dtRa = DATEADD(hour, @thoiLuongGio, @dtVao);

        SET @xeMauId = 1 + ((@k * 2 + @thang) % @tongMauXe);
        SELECT @bs = bien_so, @lx = loai_xe_id, @gia = gia_co_ban FROM #MauXe WHERE id = @xeMauId;

        SET @tien = CASE 
            WHEN @lx = 2 THEN @gia + (@thoiLuongGio * 10000)
            ELSE @gia + ((@thoiLuongGio - 1) * 2000)
        END;

        SET @theNfc = CONCAT(N'NFC-CARD-', RIGHT(CONCAT(N'000', 1 + ((@k + 5) % 50)), 4));

        INSERT INTO dbo.phien_gui_xe (id, the_nfc_id, loai_xe_id, bien_so, thoi_gian_vao, nhan_vien_vao_id, thoi_gian_ra, nhan_vien_ra_id, so_tien, trang_thai, ghi_chu)
        VALUES (NEWID(), @theNfc, @lx, @bs, @dtVao, @nvVao, @dtRa, @nvRa, @tien, N'DaRa', N'Dữ liệu năm 2026');

        SET @k = @k + 1;
    END
    SET @thang = @thang + 1;
END

-- 5. Tạo dữ liệu các ngày từ 01/11/2026 đến 19/11/2026 (trực tiếp phục vụ biểu đồ Tháng 11 và Biểu đồ Tuần)
PRINT N'⏳ Đang tạo dữ liệu chi tiết từng ngày trong Tháng 11/2026...';
DECLARE @d INT = 1;
WHILE @d <= 19
BEGIN
    DECLARE @luotMoiNgay INT = 15 + (@d % 7);
    DECLARE @j INT = 1;
    WHILE @j <= @luotMoiNgay
    BEGIN
        SET @gioVao = 6 + ((@j * 3) % 14);
        SET @thoiLuongGio = 1 + ((@j * 2) % 6);

        SET @dtVao = DATETIMEFROMPARTS(2026, 11, @d, @gioVao, (@j * 11) % 58, 0, 0);
        SET @dtRa = DATEADD(hour, @thoiLuongGio, @dtVao);

        SET @xeMauId = 1 + ((@j * 3 + @d) % @tongMauXe);
        SELECT @bs = bien_so, @lx = loai_xe_id, @gia = gia_co_ban FROM #MauXe WHERE id = @xeMauId;

        SET @tien = CASE 
            WHEN @lx = 2 THEN @gia + (@thoiLuongGio * 10000)
            ELSE @gia + ((@thoiLuongGio - 1) * 2000)
        END;

        SET @theNfc = CONCAT(N'NFC-CARD-', RIGHT(CONCAT(N'000', 1 + ((@j + @d) % 50)), 4));

        INSERT INTO dbo.phien_gui_xe (id, the_nfc_id, loai_xe_id, bien_so, thoi_gian_vao, nhan_vien_vao_id, thoi_gian_ra, nhan_vien_ra_id, so_tien, trang_thai, ghi_chu)
        VALUES (NEWID(), @theNfc, @lx, @bs, @dtVao, @nvVao, @dtRa, @nvRa, @tien, N'DaRa', N'Gửi xe Tháng 11');

        SET @j = @j + 1;
    END
    SET @d = @d + 1;
END

-- 6. Dữ liệu HÔM NAY (20/11/2026):
--    - 20 lượt xe đã ra trong các khung giờ sáng, trưa, chiều (có doanh thu hôm nay)
--    - 10 lượt xe ĐANG GỬI trong bãi (trang_thai = 'DangGui', thoi_gian_ra = NULL, so_tien = 0)
PRINT N'⏳ Đang tạo dữ liệu phiên xe hôm nay (20/11/2026)...';
DECLARE @h INT = 1;
WHILE @h <= 20
BEGIN
    SET @gioVao = 6 + (@h % 8);
    SET @thoiLuongGio = 1 + (@h % 4);

    SET @dtVao = DATETIMEFROMPARTS(2026, 11, 20, @gioVao, (@h * 13) % 58, 0, 0);
    SET @dtRa = DATEADD(hour, @thoiLuongGio, @dtVao);

    SET @xeMauId = 1 + (@h % @tongMauXe);
    SELECT @bs = bien_so, @lx = loai_xe_id, @gia = gia_co_ban FROM #MauXe WHERE id = @xeMauId;

    SET @tien = CASE 
        WHEN @lx = 2 THEN @gia + (@thoiLuongGio * 10000)
        ELSE @gia + ((@thoiLuongGio - 1) * 2000)
    END;

    SET @theNfc = CONCAT(N'NFC-CARD-', RIGHT(CONCAT(N'000', 1 + @h), 4));

    INSERT INTO dbo.phien_gui_xe (id, the_nfc_id, loai_xe_id, bien_so, thoi_gian_vao, nhan_vien_vao_id, thoi_gian_ra, nhan_vien_ra_id, so_tien, trang_thai, ghi_chu)
    VALUES (NEWID(), @theNfc, @lx, @bs, @dtVao, @nvVao, @dtRa, @nvRa, @tien, N'DaRa', N'Khách vãng lai hôm nay');

    SET @h = @h + 1;
END

-- 10 xe ĐANG GỬI trong bãi hôm nay:
DECLARE @dg INT = 1;
WHILE @dg <= 10
BEGIN
    SET @gioVao = 11 + (@dg % 5);
    SET @dtVao = DATETIMEFROMPARTS(2026, 11, 20, @gioVao, (@dg * 17) % 58, 0, 0);

    SET @xeMauId = 1 + ((@dg + 3) % @tongMauXe);
    SELECT @bs = bien_so, @lx = loai_xe_id FROM #MauXe WHERE id = @xeMauId;

    SET @theNfc = CONCAT(N'NFC-CARD-', RIGHT(CONCAT(N'000', 30 + @dg), 4));

    INSERT INTO dbo.phien_gui_xe (id, the_nfc_id, loai_xe_id, bien_so, thoi_gian_vao, nhan_vien_vao_id, thoi_gian_ra, nhan_vien_ra_id, so_tien, trang_thai, ghi_chu)
    VALUES (NEWID(), @theNfc, @lx, @bs, @dtVao, @nvVao, NULL, NULL, 0, N'DangGui', N'Xe đang đỗ trong bãi');

    SET @dg = @dg + 1;
END

DROP TABLE #MauXe;

PRINT N'🎉 NẠP DỮ LIỆU THÀNH CÔNG!';
PRINT N'-------------------------------------------------------';
SELECT 
    COUNT(*) AS TongPhienXe,
    SUM(CASE WHEN trang_thai = 'DangGui' THEN 1 ELSE 0 END) AS XeDangGui,
    SUM(CASE WHEN CAST(thoi_gian_ra AS DATE) = '2026-11-20' AND trang_thai = 'DaRa' THEN 1 ELSE 0 END) AS XeRaHomNay,
    SUM(CASE WHEN CAST(thoi_gian_ra AS DATE) = '2026-11-20' AND trang_thai = 'DaRa' THEN so_tien ELSE 0 END) AS DoanhThuHomNay,
    SUM(CASE WHEN YEAR(thoi_gian_ra) = 2026 AND MONTH(thoi_gian_ra) = 11 AND trang_thai = 'DaRa' THEN so_tien ELSE 0 END) AS DoanhThuThang11,
    SUM(CASE WHEN YEAR(thoi_gian_ra) = 2026 AND trang_thai = 'DaRa' THEN so_tien ELSE 0 END) AS DoanhThuNam2026
FROM dbo.phien_gui_xe;
GO
