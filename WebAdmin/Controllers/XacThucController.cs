using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAdmin.Data;
using WebAdmin.DTOs;
using WebAdmin.Services;

namespace WebAdmin.Controllers;

[ApiController]
[Route("api/xac-thuc")]
public class XacThucController : ControllerBase
{
    private readonly BaiXeDbContext _context;
    private readonly ITokenService _tokenService;

    public XacThucController(BaiXeDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("dang-nhap")]
    public async Task<IActionResult> DangNhap([FromBody] DangNhapDto dto)
    {
        var nguoiDung = await _context.NguoiDung
            .FirstOrDefaultAsync(u => u.TenDangNhap == dto.TenDangNhap);

        if (nguoiDung == null || !BCrypt.Net.BCrypt.Verify(dto.MatKhau, nguoiDung.MatKhauHash))
        {
            return Unauthorized(new { thongBao = "Tên đăng nhập hoặc mật khẩu không chính xác!" });
        }

        if (!nguoiDung.TrangThai)
        {
            return BadRequest(new { thongBao = "Tài khoản của bạn đã bị khóa!" });
        }

        var token = _tokenService.TaoToken(nguoiDung);

        return Ok(new KetQuaDangNhapDto
        {
            Token = token,
            Id = nguoiDung.Id,
            TenDangNhap = nguoiDung.TenDangNhap,
            HoTen = nguoiDung.HoTen,
            VaiTro = nguoiDung.VaiTro
        });
    }

    /// <summary>
    /// Đăng nhập dành riêng cho cổng Web Admin: Bắt buộc tài khoản phải có vai trò là "Admin".
    /// Nếu là tài khoản "NhanVien" sẽ bị từ chối truy cập ngay lập tức.
    /// </summary>
    [HttpPost("dang-nhap-admin")]
    public async Task<IActionResult> DangNhapAdmin([FromBody] DangNhapDto dto)
    {
        var nguoiDung = await _context.NguoiDung
            .FirstOrDefaultAsync(u => u.TenDangNhap == dto.TenDangNhap.Trim());

        if (nguoiDung == null || !BCrypt.Net.BCrypt.Verify(dto.MatKhau, nguoiDung.MatKhauHash))
        {
            return Unauthorized(new { thongBao = "Tên đăng nhập hoặc mật khẩu không chính xác!" });
        }

        if (!nguoiDung.TrangThai)
        {
            return BadRequest(new { thongBao = "Tài khoản của bạn đã bị khóa!" });
        }

        // BẮT BUỘC VAI TRÒ ADMIN
        if (!string.Equals(nguoiDung.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            return StatusCode(403, new
            {
                thongBao = $"Từ chối truy cập! Tài khoản [{nguoiDung.TenDangNhap}] mang quyền [{nguoiDung.VaiTro}]. Hệ thống chỉ cho phép tài khoản [Admin - Quản trị viên] đăng nhập vào Web Quản Trị!"
            });
        }

        var token = _tokenService.TaoToken(nguoiDung);

        return Ok(new KetQuaDangNhapDto
        {
            Token = token,
            Id = nguoiDung.Id,
            TenDangNhap = nguoiDung.TenDangNhap,
            HoTen = nguoiDung.HoTen,
            VaiTro = nguoiDung.VaiTro
        });
    }

    /// <summary>
    /// Đăng ký tài khoản người dùng mới (Nhân Viên hoặc Quản Trị Viên)
    /// </summary>
    [HttpPost("dang-ky")]
    public async Task<IActionResult> DangKy([FromBody] DangKyDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TenDangNhap) || dto.TenDangNhap.Trim().Length < 3)
        {
            return BadRequest(new { thongBao = "Tên đăng nhập phải có ít nhất 3 ký tự!" });
        }

        if (string.IsNullOrWhiteSpace(dto.MatKhau) || dto.MatKhau.Length < 6)
        {
            return BadRequest(new { thongBao = "Mật khẩu phải có ít nhất 6 ký tự!" });
        }

        if (string.IsNullOrWhiteSpace(dto.HoTen))
        {
            return BadRequest(new { thongBao = "Vui lòng nhập họ và tên của bạn!" });
        }

        string tenDangNhap = dto.TenDangNhap.Trim().ToLower();

        // Kiểm tra trùng tên đăng nhập
        var daTonTai = await _context.NguoiDung.AnyAsync(u => u.TenDangNhap.ToLower() == tenDangNhap);
        if (daTonTai)
        {
            return BadRequest(new { thongBao = $"Tên đăng nhập '{dto.TenDangNhap.Trim()}' đã có người sử dụng. Vui lòng chọn tên khác!" });
        }

        // Mặc định mọi tài khoản đăng ký mới luôn mang vai trò "NhanVien".
        // Nếu muốn chuyển thành "Admin", quản trị viên thực hiện cập nhật trực tiếp trong CSDL:
        // UPDATE NguoiDung SET VaiTro = 'Admin' WHERE TenDangNhap = '...'
        string vaiTro = "NhanVien";

        var nguoiDungMoi = new Entities.NguoiDung
        {
            Id = Guid.NewGuid(),
            TenDangNhap = tenDangNhap,
            MatKhauHash = BCrypt.Net.BCrypt.HashPassword(dto.MatKhau),
            HoTen = dto.HoTen.Trim(),
            VaiTro = vaiTro,
            TrangThai = true,
            NgayTao = DateTime.UtcNow
        };

        _context.NguoiDung.Add(nguoiDungMoi);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            thongBao = $"Đăng ký thành công tài khoản '{nguoiDungMoi.TenDangNhap}'! Mặc định là quyền Nhân viên.",
            vaiTro = nguoiDungMoi.VaiTro,
            tenDangNhap = nguoiDungMoi.TenDangNhap
        });
    }
}
