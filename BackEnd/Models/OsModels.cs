using System;

namespace BackEnd.Models;

public class OsModels
{
    public int Id { get; set; }
    public string UserId { get; set; }="";
    public int ClienteId { get; set; }
    public string Marca {get; set;} = "";
    public string Modelo {get; set;} = "";
    public string Imei {get; set;} = "";
    public string Senha {get; set;} = "";
    public string descricao {get; set;} ="";
    public double valor {get; set;} = 0.00;

    // 0 = Entrada do aparelho
    // 1 = Aparelho Pronto
    // 2 = Aparelho entregue
    public int status { get; set; } = 0;
    public DateTime DataAbertura { get; set; }
    public DateTime? DataFechamento { get; set; }

}
