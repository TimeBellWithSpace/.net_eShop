using Catalog.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. 移除手动 UseUrls，改用 launchSettings.json 配置，避免端口冲突
// builder.WebHost.UseUrls("http://localhost:5001"); // <-- 删掉这行！

// 2. 添加控制器
builder.Services.AddControllers();

// 3. Swagger 配置（确保正确的命名空间，由 NuGet 自动引入）
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. 数据库注册
var connStr = builder.Configuration.GetConnectionString("CatalogDb")
              ?? "Server=(localdb)\\mssqllocaldb;Database=eShop_Catalog;Trusted_Connection=True;TrustServerCertificate=True";
builder.Services.AddCatalogInfrastructure(connStr);

var app = builder.Build();

// 5. 开发环境启用 Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 6. 开启 HTTPS 重定向（确保安全）
app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();