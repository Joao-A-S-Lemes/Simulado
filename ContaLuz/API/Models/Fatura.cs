public class Fatura
{
    public int Id {get ; set;}
    public int ConsumidorId {get; set;}
    public Consumidor? Consumidor { get; set; }
    public int Mes {get; set;}
    public int Ano {get; set;}
    public double ConsumoKwh {get; set;}
    public string Bandeira {get; set;} = string.Empty;
    public double AdicionalBandeira {get; set;}
    public double IluminacaoPublica {get; set;}
    public double Icms {get; set;}
    public double TotalPagar {get; set;}
    public double ValorEnergia {get; set;}
    public DateTime CriadoEm {get; set;} = DateTime.Now;
}