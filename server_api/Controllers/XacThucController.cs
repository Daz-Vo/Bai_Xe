using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server_api.Data;
using server_api.DTOs;
using server_api.Services;

namespace server_api.Controllers;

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
}
