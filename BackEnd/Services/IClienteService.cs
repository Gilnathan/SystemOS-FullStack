using System;
using BackEnd.Models;

namespace BackEnd.Services;

public interface IClienteService
{
    public ClienteModel SalvarCliente(ClienteModel cliente);
    public List<ClienteModel> VerClientes();
    public bool DeletarCliente(int id);
    public bool EditarCliente(ClienteModel cliente);        

}
