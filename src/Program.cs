using AnswerSeek.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IConfigService, ConfigService>();
builder.Services.AddSingleton<IChatClientService, ChatClientService>();

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILogger<Program>>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

var configService = app.Services.GetRequiredService<IConfigService>();
app.Services.GetRequiredService<IChatClientService>();
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStarted.Register(() =>
{
    logger.LogInformation("AnswerSeek已启动！在浏览器中访问此链接来获取OCS题库配置：{}",
        $"{app.Urls.First()}/getOcsConfig?token={configService.Config.AuthToken}");
});

app.MapControllers();

if (!lifetime.ApplicationStopping.IsCancellationRequested)
{
    app.Run();
}
