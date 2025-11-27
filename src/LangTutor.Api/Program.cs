var builder = WebApplication.CreateBuilder(args);

using LangTutor.Data.Persistence;
using LangTutor.Data.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

// Add services to the container.
builder.Services.AddDbContext<LangTutorDbContext>(options =>
    options.UseInMemoryDatabase("LangTutorDb"));
builder.Services.AddScoped<IHomeworkRepository, HomeworkRepository>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
