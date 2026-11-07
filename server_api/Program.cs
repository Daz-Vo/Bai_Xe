using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using server_api.Data;
using server_api.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình CSDL SQL Server
var chuoiKetNoi = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=localhost,1433;Database=hethong_baixe;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;MultipleActiveResultSets=True;";

builder.Services.AddDbContext<BaiXeDbContext>(options =>
    options.UseSqlServer(chuoiKetNoi));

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
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BaiXeDbContext>();
    try
    {
        dbContext.Database.EnsureCreated();
        Console.WriteLine("--> [CSDL]: Khởi tạo và đồng bộ Database hethong_baixe thành công!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> [CSDL Lỗi]: Không thể kết nối Database: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("ChoPhepTatCa");

// Cho phép phục vụ file tĩnh (ví dụ thư mục uploads hình ảnh xe vào/ra nếu cần)
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
