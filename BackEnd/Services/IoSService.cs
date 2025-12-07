using System;
using BackEnd.Models;


namespace BackEnd.Services;

public interface IoSService
{
    public OsModels SalvarOs(OsModels os);
    public List<OsModels> VerOs( string userId);
    public bool DeletarOs(int id, string userId);
    public bool EditarOs(OsModels os, string userId);

}
