public class Consumidor{
    public int Id {get; set;}
    public string Nome {get; set;} = string.Empty;
    public string Cpf {get; set;} = string.Empty;
    public string Cidade {get; set;} = string.Empty;
    public DateTime CriadoEm {get; set;}  = DateTime.Now;
}