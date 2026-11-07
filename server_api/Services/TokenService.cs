using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using server_api.Entities;

namespace server_api.Services;

public interface ITokenService
{
    string TaoToken(NguoiDung nguoiDung);
}

public class TokenService : ITokenService
{
    private readonly IConfiguration _cauHinh;

    public TokenService(IConfiguration cauHinh)
    {
        _cauHinh = cauHinh;
    }

    public string TaoToken(NguoiDung nguoiDung)
    {
        var secretKey = _cauHinh["Jwt:Key"] ?? "ChuoiKhoaBiMatChoHeThongBaiXeThongMinh2026@SieuBaoMat!";
        var khoaBaoMat = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var chuKy = new SigningCredentials(khoaBaoMat, SecurityAlgorithms.HmacSha256);

        var danhSachClaims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, nguoiDung.Id.ToString()),
            new(ClaimTypes.Name, nguoiDung.TenDangNhap),
            new("HoTen", nguoiDung.HoTen),
            new(ClaimTypes.Role, nguoiDung.VaiTro)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(danhSachClaims),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = _cauHinh["Jwt:Issuer"],
            Audience = _cauHinh["Jwt:Audience"],
            SigningCredentials = chuKy
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
