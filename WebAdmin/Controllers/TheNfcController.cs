using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAdmin.Data;
using WebAdmin.Entities;

namespace WebAdmin.Controllers;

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
    public async Task<IActionResult> LayDanhSach([FromQuery] string? tuKhoa)
    {
        var truyVan = _context.TheNfc.AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var tk = tuKhoa.Trim();
            truyVan = truyVan.Where(t => t.Id.Contains(tk) || (t.MaInTrenThe != null && t.MaInTrenThe.Contains(tk)));
        }

        var danhSach = await truyVan.OrderByDescending(t => t.NgayCap).ToListAsync();
        return Ok(danhSach);
    }

    [HttpPost]
    public async Task<IActionResult> TaoThe([FromBody] TheNfc theMoi)
    {
        if (string.IsNullOrWhiteSpace(theMoi.Id))
        {
            return BadRequest(new { thongBao = "Mã thẻ NFC (ID) không được để trống!" });
        }

        theMoi.Id = theMoi.Id.Trim();

        if (await _context.TheNfc.AnyAsync(t => t.Id == theMoi.Id))
        {
            return BadRequest(new { thongBao = $"Mã thẻ NFC '{theMoi.Id}' đã tồn tại trong hệ thống!" });
        }

        theMoi.NgayCap = DateTime.UtcNow;
        _context.TheNfc.Add(theMoi);
        await _context.SaveChangesAsync();

        return Ok(theMoi);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> CapNhatThe(string id, [FromBody] TheNfc theCapNhat)
    {
        var the = await _context.TheNfc.FindAsync(id.Trim());
        if (the == null) return NotFound(new { thongBao = "Không tìm thấy thẻ!" });

        the.MaInTrenThe = theCapNhat.MaInTrenThe?.Trim();

        await _context.SaveChangesAsync();
        return Ok(the);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> XoaThe(string id)
    {
        var the = await _context.TheNfc.FindAsync(id.Trim());
        if (the == null) return NotFound(new { thongBao = "Không tìm thấy thẻ!" });

        _context.TheNfc.Remove(the);
        await _context.SaveChangesAsync();
        return Ok(new { thongBao = "Đã xóa thẻ khỏi danh mục quản lý thành công!" });
    }
}
