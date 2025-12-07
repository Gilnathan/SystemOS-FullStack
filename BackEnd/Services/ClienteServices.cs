using System;
using BackEnd.DataBase;
using BackEnd.Models;

namespace BackEnd.Services;

public class ClienteServices : IClienteService
{

    private ApplicationDbContext Context;

    public ClienteServices(ApplicationDbContext context)
    {
        this.Context = context;
    }



    public bool DeletarCliente(int id, string userId)
    {
        var cliente = Context.Clientes.FirstOrDefault ( x => x.Id == id && x.UserId == userId );
        
        if (cliente == null)
        {
            return false;
        }

        Context.Clientes.Remove(cliente);
        Context.SaveChanges();

        return true;
    }

    public bool EditarCliente(ClienteModel clienteEdit, string userId)
    {
        var cliente = Context.Clientes.FirstOrDefault ( x => x.Id == clienteEdit.Id && x.UserId == userId );
        
        if (cliente == null)
        {
            return false;
        }  
        
        cliente.Nome = clienteEdit.Nome;
        cliente.Tel = clienteEdit.Tel;
        cliente.Email = clienteEdit.Email;
        cliente.Edereco = clienteEdit.Edereco;

        Context.SaveChanges();

        return true;
    }

    public ClienteModel SalvarCliente(ClienteModel cliente)
    {
        
        Context.Clientes.Add(cliente);
        Context.SaveChanges();
        
        return cliente;
    }

    public List<ClienteModel> VerClientes( string userId)
    {
       return Context.Clientes.Where(x => x.UserId == userId).ToList();
    }
}
