using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAdmin.Data;
using WebAdmin.Entities;

namespace WebAdmin.Controllers;

[ApiController]
[Route("api/bang-gia")]
public class BangGiaController : ControllerBase
{
    private readonly BaiXeDbContext _context;

    public BangGiaController(BaiXeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> LayDanhSach()
    {
        var danhSach = await _context.BangGia
            .Include(b => b.LoaiXe)
            .OrderBy(b => b.LoaiXeId)
            .ToListAsync();
        return Ok(danhSach);
    }

    [HttpGet("loai-xe")]
    public async Task<IActionResult> LayDanhSachLoaiXe()
    {
        var loaiXe = await _context.LoaiXe.ToListAsync();
        return Ok(loaiXe);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> CapNhatBangGia(int id, [FromBody] BangGia model)
    {
        var bangGia = await _context.BangGia.FindAsync(id);
        if (bangGia == null) return NotFound(new { thongBao = "Không tìm thấy bảng giá!" });

        bangGia.LoaiBangGia = model.LoaiBangGia;
        bangGia.GiaCoBan = model.GiaCoBan;
        bangGia.SoGioBlockDau = model.SoGioBlockDau;
        bangGia.GiaBlockTiepTheo = model.GiaBlockTiepTheo;
        bangGia.PhuPhiDem = model.PhuPhiDem;
        bangGia.GiaVeThang = model.GiaVeThang;

        await _context.SaveChangesAsync();
        return Ok(bangGia);
    }
}
