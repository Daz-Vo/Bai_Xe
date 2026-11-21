using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebAdmin.Data;
using WebAdmin.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình CSDL SQL Server
var chuoiKetNoi = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(chuoiKetNoi))
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("==========================================================================");
    Console.WriteLine("⚠️ CẢNH BÁO: Chưa cấu hình chuỗi kết nối 'DefaultConnection' trong appsettings.json!");
    Console.WriteLine("👉 Vui lòng mở file WebAdmin/appsettings.json và điền chuỗi kết nối SQL Server:");
    Console.WriteLine("   Ví dụ (Windows Auth): Server=.\\SQLEXPRESS;Database=hethong_baixe;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;");
    Console.WriteLine("   Ví dụ (SQL Auth):     Server=.\\SQLEXPRESS;Database=hethong_baixe;User Id=sa;Password=MatKhau;TrustServerCertificate=True;MultipleActiveResultSets=True;");
    Console.WriteLine("==========================================================================");
    Console.ResetColor();
}

builder.Services.AddDbContext<BaiXeDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(chuoiKetNoi))
    {
        options.UseSqlServer(chuoiKetNoi, sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(3),
                errorNumbersToAdd: null);
        });
    }
});

// 2. Đăng ký Services nghiệp vụ
builder.Services.AddScoped<ITinhTienService, TinhTienService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// 3. Cấu hình CORS để Web Admin và Desktop App gọi API
builder.Services.AddCors(options =>
{
    options.AddPolicy("ChoPhepTatCa", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 4. Cấu hình JWT Authentication
var secretKey = builder.Configuration["Jwt:Key"] ?? "ChuoiKhoaBiMatChoHeThongBaiXeThongMinh2026@SieuBaoMat!";
var khoaBaoMat = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = khoaBaoMat,
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "HeThongBaiXeApi",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "HeThongBaiXeClients",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 5. Tự động khởi tạo Database và nạp dữ liệu mẫu ban đầu
if (!string.IsNullOrWhiteSpace(chuoiKetNoi))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<BaiXeDbContext>();
    try
    {
        BaiXeDbContext.ApDungMigrationTuDong(dbContext);
        Console.WriteLine($"--> [CSDL]: Tự động áp dụng EF Core Migrations cho hethong_baixe thành công!");
        if (args.Contains("--khoi-tao-csdl"))
        {
            Console.WriteLine($"--> [CSDL]: Số lượng người dùng mẫu: {dbContext.NguoiDung.Count()}");
            Console.WriteLine($"--> [CSDL]: Số lượng loại xe mẫu: {dbContext.LoaiXe.Count()}");
            Console.WriteLine($"--> [CSDL]: Số lượng bảng giá: {dbContext.BangGia.Count()}");
            return;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> [CSDL Lỗi]: Không thể kết nối Database: {ex.Message}");
        if (args.Contains("--khoi-tao-csdl"))
        {
            throw;
        }
    }
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("--> [CSDL Bỏ qua]: Bỏ qua khởi tạo CSDL vì chưa cấu hình chuỗi kết nối DefaultConnection.");
    Console.ResetColor();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("ChoPhepTatCa");

// Phục vụ giao diện Web Quản Lý (index.html trong wwwroot) và file tĩnh
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        ctx.Context.Response.Headers["Pragma"] = "no-cache";
        ctx.Context.Response.Headers["Expires"] = "0";
    }
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
