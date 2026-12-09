using GeoModel.Rail;
using Model.DxfToModel;
using ModelToTtl;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TTLGraph>(x =>
{
    return new TTLGraph("");
});
builder.Services.AddSingleton<RailModel>(serviceProvider =>
{
    var filePath = @"C:\Users\k7ada\OneDrive - Lawcon Consulting Ltd\E2E Tool\E2E-Tool\NewBack\Model\Data\Sample.dxf";

    var converter = new DxfToModelConverter(filePath);
    converter.Convert();
    return converter.RailModel;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
