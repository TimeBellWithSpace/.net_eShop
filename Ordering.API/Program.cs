using Ordering.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 配置端口
//builder.WebHost.UseUrls("http://localhost:5003");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 注册基础设施
var connStr = builder.Configuration.GetConnectionString("OrderingDb")
    ?? "Server=(localdb)\\mssqllocaldb;Database=eShop_Ordering;Trusted_Connection=True;";
builder.Services.AddOrderingInfrastructure(connStr);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();