var builder = WebApplication.CreateBuilder(args);

// 1. Ativa o suporte aos controladores
builder.Services.AddControllers();

var app = builder.Build();

// 2. Mapeia as rotas dos controladores para a web
app.MapControllers();

app.Run();