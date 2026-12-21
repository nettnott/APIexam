var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(); //Подключение поддержки контроллеров

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); //Включение сваггера (надо скачать NuGet Swashbuckle.AspNetCore)

var app = builder.Build();

//Включение сваггера в режиме разработки

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapControllers(); //Связывает URL с методами контроллеров

app.Run();
