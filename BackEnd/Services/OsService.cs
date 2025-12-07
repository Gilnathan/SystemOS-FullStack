using System;
using BackEnd.DataBase;
using BackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace BackEnd.Services;

public class OsService : IoSService

{

    private ApplicationDbContext Context;

    public OsService (ApplicationDbContext context)
    {
        this.Context = context;
    }




    public bool DeletarOs(int id, string userId)
{
    
    var os = Context.Os.FirstOrDefault( x => x.Id == id && x.UserId == userId); 

    if ( os is null)
    {
        return false;
    }
    else
    {
        Context.Os.Remove(os);
        Context.SaveChanges();
        return true;
    }
}

    public bool EditarOs(OsModels osEdit , string userId)
    {
        var os = Context.Os.FirstOrDefault( x => x.Id == osEdit.Id && x.UserId == userId );

        if ( os is null)
        {
            return false;
        }

        os.ClienteId = osEdit.ClienteId;
        os.Marca = osEdit.Marca;
        os.DataFechamento = osEdit.DataFechamento;
        os.Modelo = osEdit.Modelo;
        os.Imei = osEdit.Imei;
        os.Senha = osEdit.Senha;
        os.descricao = osEdit.descricao;
        os.valor = osEdit.valor;
        os.status = osEdit.status;
        os.DataAbertura = osEdit.DataAbertura;
        os.DataFechamento = osEdit.DataFechamento;


        Context.SaveChanges();
        

        
        return true;

    }

    public OsModels SalvarOs(OsModels os)
    {
        Context.Os.Add(os);
        Context.SaveChanges();

        return os;
    }

    public List<OsModels> VerOs(    string userId)
    {
        return Context.Os.Where(x => x.UserId == userId).ToList();
    }
}
