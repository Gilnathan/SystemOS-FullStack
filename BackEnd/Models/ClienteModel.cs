using System;

namespace BackEnd.Models;

public class ClienteModel
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Tel { get; set; } = "";
    public string Email { get; set; } = "";
    public string Edereco { get; set; } = "";

}
