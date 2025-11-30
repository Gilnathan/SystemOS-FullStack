using System;
using BackEnd.Models;


namespace BackEnd.Services;

public interface IoSService
{
    public OsModels SalvarOs(OsModels os);
    public List<OsModels> VerOs();
    public bool DeletarOs(int id);
    public bool EditarOs(OsModels os);

}
