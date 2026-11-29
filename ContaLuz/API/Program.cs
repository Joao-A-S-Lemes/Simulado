using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDataContext>();

var app = builder.Build();

app.MapGet("/", () => "Conta de Luz");

app.MapGet("/api/consumidor/cadastrar", ([FromBody] Consumidor request, [FromServices] AppDataContext ctx) =>
{
    // Verifica a existencia da requisicao
    if (request is null)
    {
        return Results.BadRequest("O consumidor não pode ser nulo");
    }
    
    // Verifica se o nome esta vazio
    if (string.IsNullOrWhiteSpace(request.Nome))
    {
        return Results.BadRequest("O nome não pode ser vazio.");
    }
    string nomeTratado = request.Nome.Trim();
    
    //Vereifica se o cpf esta vazio
    if (string.IsNullOrWhiteSpace(request.Cpf))
    {
        return Results.BadRequest("O Cpf não pode ser vazio");
    }
    //Deixa apenas numeros na entrada do cpf
    string cpfTratado = new string(request.Cpf.Where(char.IsDigit).ToArray());
    //Verificacao simples de cpf pela quantidade de caracteres
    if (cpfTratado.Length != 11)
    {
        return Results.BadRequest("CPF Inválido");
    }

    //Verifica se cidade esta vazio
    if (string.IsNullOrWhiteSpace(request.Cidade))
    {
        return Results.BadRequest("O campo Cidade não pode ser vazio");
    }
    //Deixa tudo em minusculo
    string cidadeTratada = request.Cidade.ToLower().Trim();
    //Deixa apenas a primeira letra maiuscula
    string cidadeFinal = char.ToUpper(cidadeTratada[0]) + cidadeTratada.Substring(1);

    //Gravacao
    Consumidor consumidor = new Consumidor
    {
        Nome = nomeTratado,
        Cpf = cpfTratado,
        Cidade = cidadeFinal
    };

    ctx.Add(consumidor);
    ctx.SaveChanges();

    return Results.Created("", consumidor);

});

app.MapGet("/api/consumidor/listar", ([FromServices] AppDataContext ctx) =>
{
    if (!ctx.Consumidores.Any())
    {
        return Results.NotFound("Nenhum consumidor cadastrado.");
    }
    return Results.Ok(ctx.Consumidores.ToList());
});

app.Run();