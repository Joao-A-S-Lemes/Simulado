using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDataContext>();

var app = builder.Build();

app.MapGet("/", () => "Conta de Luz");

app.MapPost("/api/consumidor/cadastrar", ([FromBody] Consumidor request, [FromServices] AppDataContext ctx) =>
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

    //Verifica a existencia de um consumidor a partir do cpf, nao pelo nome pois o nome pode se repetir
    Consumidor? participanteEncontrado = ctx.Consumidores.FirstOrDefault(x => x.Cpf == cpfTratado);
    if (participanteEncontrado is not null)
    {
        return Results.BadRequest("Esse participante já foi cadastrado!");
    }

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

app.MapGet("/api/consumidor/buscar/{cpf}", ([FromRoute] string cpf, [FromServices] AppDataContext ctx) =>
{
    string cpfTratado = new string(cpf.Where(char.IsDigit).ToArray());
    Consumidor? consumidorEncontrado = ctx.Consumidores.FirstOrDefault(x => x.Cpf == cpfTratado);
    if (consumidorEncontrado is null)
    {
        return Results.NotFound("Consumidor não encontrado!");
    }

    return Results.Ok(new
    {
        consumidorEncontrado.Id,
        consumidorEncontrado.Nome,
        consumidorEncontrado.Cpf,
        consumidorEncontrado.Cidade
    });  
});

app.MapPut("/api/consumidor/alterar/{cpf}", ([FromRoute] string cpf, [FromBody] Consumidor consumidorAlterado, [FromServices] AppDataContext ctx) =>
{
    //Busca do consumidor
    string cpfTratado = new string(cpf.Where(char.IsDigit).ToArray());
    Consumidor? consumidorEncontrado = ctx.Consumidores.FirstOrDefault(x => x.Cpf == cpfTratado);
    if (consumidorEncontrado is null)
    {
        return Results.NotFound("Consumidor não encontrado!");
    }

    // Verifica se o nome esta vazio
    if (string.IsNullOrWhiteSpace(consumidorAlterado.Nome))
    {
        return Results.BadRequest("O nome não pode ser vazio.");
    }
    string nomeTratado = consumidorAlterado.Nome.Trim();

    //Verifica se cidade esta vazio
    if (string.IsNullOrWhiteSpace(consumidorAlterado.Cidade))
    {
        return Results.BadRequest("O campo Cidade não pode ser vazio");
    }
    //Deixa tudo em minusculo
    string cidadeTratada = consumidorAlterado.Cidade.ToLower().Trim();
    //Deixa apenas a primeira letra maiuscula
    string cidadeFinal = char.ToUpper(cidadeTratada[0]) + cidadeTratada.Substring(1);

    //Mudancas
    consumidorEncontrado.Nome = nomeTratado;
    consumidorEncontrado.Cidade = cidadeFinal;

    ctx.SaveChanges();

    return Results.Ok(new
    {   
        consumidorEncontrado.Id,
        consumidorEncontrado.Nome,
        consumidorEncontrado.Cidade

    });

});

app.MapDelete("/api/consumidor/remover/{cpf}", ([FromRoute] string cpf, [FromServices] AppDataContext ctx) =>
{
    string cpfTratado = new string(cpf.Where(char.IsDigit).ToArray());
    Consumidor? consumidorEncontrado = ctx.Consumidores.FirstOrDefault(x => x.Cpf == cpfTratado);
    if (consumidorEncontrado is null)
    {
        return Results.NotFound("Consumidor não encontrado!");
    }
    //Nao pode remover quem ja tem fatura
    bool temPartida = ctx.Faturas.Any(p =>
        p.ConsumidorId == consumidorEncontrado.Id);
    if (temPartida) 
    {
        return Results.BadRequest("O Participante já possui pelo menos 1 partida e por isso não pode ser removido!");
    }
    ctx.Consumidores.Remove(consumidorEncontrado);
    ctx.SaveChanges();
    return Results.Ok(consumidorEncontrado);
});

app.MapPost("/api/fatura/cadastrar", ([FromBody] Fatura fatura, [FromServices] AppDataContext ctx) =>
{
    // 1. Validações dos dados recebidos (não precisam do banco)
    if (fatura.Mes < 1 || fatura.Mes > 12)
    {
        return Results.BadRequest("Mês inválido (1 a 12).");
    }

    if (fatura.Ano < 2000)
    {
        return Results.BadRequest("Ano inválido (a partir de 2000).");
    }

    if (fatura.ConsumoKwh <= 0)
    {
        return Results.BadRequest("O consumo deve ser maior que zero.");
    }

    string bandeira = fatura.Bandeira.Trim().ToLower();
    if (bandeira != "verde" && bandeira != "amarela" && bandeira != "vermelha")
    {
        return Results.BadRequest("Bandeira inválida (verde, amarela ou vermelha).");
    }

    // 2. Validações que consultam o banco
    Consumidor? consumidor = ctx.Consumidores.Find(fatura.ConsumidorId);
    if (consumidor is null)
    {
        return Results.NotFound("Consumidor não encontrado.");
    }

    bool duplicada = ctx.Faturas.Any(x =>
        x.ConsumidorId == fatura.ConsumidorId && x.Mes == fatura.Mes && x.Ano == fatura.Ano);
    if (duplicada)
    {
        return Results.BadRequest("Já existe uma fatura para esse consumidor, mês e ano.");
    }

    // 3. Gravar (os cálculos entram no passo 3)
    fatura.Bandeira = bandeira;
    fatura.Consumidor = consumidor;
    ctx.Faturas.Add(fatura);
    ctx.SaveChanges();
    return Results.Created("", fatura);
});

app.Run();