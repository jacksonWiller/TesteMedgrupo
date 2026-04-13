using Clientes.Aplicacao.Commands.CreateContato;
using Clientes.Aplicacao.Queries.GetAllContatos;
using Clientes.Dominio.Interfaces;
using Clientes.Infra.Repositorios;
using Contatos.Infra.Contexto;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IContatoContext, ContatoContext>();

builder.Services.AddDbContext<ContatoContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("SqlServer");
    options.UseSqlServer(connectionString);
});

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(CreateContatoCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(GetAllContatosQuery).Assembly);
});

builder.Services.AddValidatorsFromAssembly(typeof(CreateContatoCommandValidator).Assembly);

builder.Services.AddScoped<IContatoRepository, ContatoRepository>();
builder.Services.AddScoped<IContatoRepository, ContatoRepository>();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors("AllowAll");

app.Run();
