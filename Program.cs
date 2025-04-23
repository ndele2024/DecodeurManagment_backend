using CabloBackEnd.Controllers;
using CabloBackEnd.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//add cors policy
/*builder.Services.AddCors(opt => {
    opt.AddPolicy("CorsPolicy", policyBuilder => {
        policyBuilder.AllowAnyHeader()
        .AllowAnyMethod().WithOrigins("http://localhost:3001")
                      .AllowAnyMethod().WithOrigins("http://localhost:3000");
    });
});*/

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsPolicy", policyBuilder =>
    {
        policyBuilder.AllowAnyHeader()
                     .AllowAnyMethod()
                     .SetIsOriginAllowed(origin => new Uri(origin).Host == "localhost");
    });
});

builder.Services.AddControllers();
builder.Services.AddHttpClient<ClientController>();
builder.Services.AddHttpClient<ChaineController>();
builder.Services.AddHttpClient<OperationController>();
builder.Services.AddScoped<IOperationService, OperationService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IDecoderService, DecoderService>();
builder.Services.AddScoped<IAuthentification, Authentification>();
builder.Services.AddScoped<IChaineService, ChaineService>();
builder.Services.AddScoped<IAbonnementService, AbonnementService>();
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

app.UseCors("CorsPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
