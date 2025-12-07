using System;
using BackEnd.Models;

namespace BackEnd.Services;

public interface IClienteService
{
    public ClienteModel SalvarCliente(ClienteModel cliente);
    public List<ClienteModel> VerClientes( string userId);
    public bool DeletarCliente(int id, string userId);
    public bool EditarCliente(ClienteModel cliente, string userId);        

}
