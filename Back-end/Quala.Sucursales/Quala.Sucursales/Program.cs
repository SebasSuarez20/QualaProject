using Microsoft.Extensions.FileProviders;
using Quala.Domain.Mapper;
using Quala.Sucursales.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors();
builder.Services.AddJwtApplication(builder.Configuration);
builder.Services.ServiceApplicationDependency(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddCorsApplication();
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Dev");
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles(
  new StaticFileOptions
  {
       FileProvider = new PhysicalFileProvider(@"C:\wwwroot\uploads"),
       RequestPath="/files"
  }    
);


app.MapControllers();

app.Run();
