using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server_api.Data;
using server_api.Entities;

namespace server_api.Controllers;

[ApiController]
[Route("api/the-nfc")]
public class TheNfcController : ControllerBase
{
    private readonly BaiXeDbContext _context;

    public TheNfcController(BaiXeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> LayDanhSach([FromQuery] string? tuKhoa, [FromQuery] string? loaiThe, [FromQuery] string? trangThai)
    {
        var truyVan = _context.TheNfc.AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            truyVan = truyVan.Where(t => t.MaTheNfc.Contains(tuKhoa) || (t.MaInTrenThe != null && t.MaInTrenThe.Contains(tuKhoa)));
        }

        if (!string.IsNullOrWhiteSpace(loaiThe))
        {
            truyVan = truyVan.Where(t => t.LoaiThe == loaiThe);
        }

        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            truyVan = truyVan.Where(t => t.TrangThai == trangThai);
        }

        var danhSach = await truyVan.OrderByDescending(t => t.NgayCap).ToListAsync();
        return Ok(danhSach);
    }

    [HttpPost]
    public async Task<IActionResult> TaoThe([FromBody] TheNfc theMoi)
    {
        if (await _context.TheNfc.AnyAsync(t => t.MaTheNfc == theMoi.MaTheNfc))
        {
            return BadRequest(new { thongBao = "Mã thẻ NFC này đã tồn tại trong hệ thống!" });
        }

        theMoi.Id = Guid.NewGuid();
        theMoi.NgayCap = DateTime.UtcNow;
        _context.TheNfc.Add(theMoi);
        await _context.SaveChangesAsync();

        return Ok(theMoi);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> CapNhatThe(Guid id, [FromBody] TheNfc theCapNhat)
    {
        var the = await _context.TheNfc.FindAsync(id);
        if (the == null) return NotFound(new { thongBao = "Không tìm thấy thẻ!" });

        the.MaInTrenThe = theCapNhat.MaInTrenThe;
        the.LoaiThe = theCapNhat.LoaiThe;
        the.TrangThai = theCapNhat.TrangThai;

        await _context.SaveChangesAsync();
        return Ok(the);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> XoaThe(Guid id)
    {
        var the = await _context.TheNfc.FindAsync(id);
        if (the == null) return NotFound(new { thongBao = "Không tìm thấy thẻ!" });

        bool dangSuDung = await _context.PhienGuiXe.AnyAsync(p => p.TheNfcId == id && p.TrangThai == "DangGui");
        if (dangSuDung)
        {
            return BadRequest(new { thongBao = "Thẻ đang có xe gửi trong bãi, không thể xóa!" });
        }

        _context.TheNfc.Remove(the);
        await _context.SaveChangesAsync();
        return Ok(new { thongBao = "Đã xóa thẻ thành công!" });
    }
}
