using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDataContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AcessoTotal", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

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
        return Results.BadRequest("O Participante já possui pelo menos 1 fatura e por isso não pode ser removido!");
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

    // 3. Cálculos (todos com 2 casas decimais)
    double adicionalPorKwh = AdicionalBandeiraPorKwh(bandeira);

    fatura.ValorEnergia = Math.Round(fatura.ConsumoKwh * TarifaPorKwh(fatura.ConsumoKwh), 2);
    fatura.AdicionalBandeira = Math.Round(fatura.ConsumoKwh * adicionalPorKwh, 2);
    fatura.IluminacaoPublica = Math.Round(Math.Min(fatura.ValorEnergia * 0.05, 25.00), 2);
    fatura.Icms = Math.Round((fatura.ValorEnergia + fatura.AdicionalBandeira) * 0.18, 2);
    fatura.TotalPagar = Math.Round(fatura.ValorEnergia + fatura.AdicionalBandeira + fatura.IluminacaoPublica, 2);

    // 4. Gravar
    fatura.Bandeira = bandeira;
    fatura.Consumidor = consumidor;
    ctx.Faturas.Add(fatura);
    ctx.SaveChanges();
    return Results.Created("", fatura);
});

app.MapGet("/api/fatura/listar", ([FromServices] AppDataContext ctx) =>
{
    if (!ctx.Faturas.Any())
    {
        return Results.NotFound("Nenhuma fatura cadastrada.");
    }

    // Include traz o consumidor junto com cada fatura
    return Results.Ok(ctx.Faturas.Include(x => x.Consumidor).ToList());
});

app.MapDelete("/api/fatura/remover/{cpf}/{mes}/{ano}", (
    [FromRoute] string cpf,
    [FromRoute] int mes,
    [FromRoute] int ano,
    [FromServices] AppDataContext ctx) =>
{
    string cpfTratado = new string(cpf.Where(char.IsDigit).ToArray());

    Fatura? fatura = ctx.Faturas
        .FirstOrDefault(x => x.Consumidor!.Cpf == cpfTratado && x.Mes == mes && x.Ano == ano);
    if (fatura is null)
    {
        return Results.NotFound("Fatura não encontrada.");
    }

    ctx.Faturas.Remove(fatura);
    ctx.SaveChanges();
    return Results.Ok(fatura);
});

app.MapGet("/api/fatura/total-arrecadado", ([FromServices] AppDataContext ctx) =>
{
    if (!ctx.Faturas.Any())
    {
        return Results.NotFound("Nenhuma fatura cadastrada.");
    }

    double total = ctx.Faturas.ToList().Sum(x => x.TotalPagar);
    return Results.Ok(new { totalArrecadado = Math.Round(total, 2) });
});

app.MapGet("/api/fatura/buscar/{cpf}/{mes}/{ano}", (
    [FromRoute] string cpf,
    [FromRoute] int mes,
    [FromRoute] int ano,
    [FromServices] AppDataContext ctx) =>
{
    string cpfTratado = new string(cpf.Where(char.IsDigit).ToArray());

    Fatura? fatura = ctx.Faturas
        .Include(x => x.Consumidor)
        .FirstOrDefault(x => x.Consumidor!.Cpf == cpfTratado && x.Mes == mes && x.Ano == ano);
    if (fatura is null)
    {
        return Results.NotFound("Fatura não encontrada.");
    }

    return Results.Ok(fatura);
});

app.UseCors("AcessoTotal");

app.Run();

static double TarifaPorKwh(double consumo)
{
    if (consumo <= 100)
    {
        return 0.50;
    }
    if (consumo <= 200)
    {
        return 0.65;
    }
    if (consumo <= 300)
    {
        return 0.80;
    }
    return 1.00;
}

static double AdicionalBandeiraPorKwh(string bandeira)
{
    if (bandeira == "verde")
    {
        return 0.0;
    }
    if (bandeira == "amarela")
    {
        return 0.02;
    }
    return 0.05;    // vermelha (a bandeira já foi validada acima)
}