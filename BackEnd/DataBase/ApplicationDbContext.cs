using System;
using Microsoft.EntityFrameworkCore;
using BackEnd.Models;


namespace BackEnd.DataBase;

public class ApplicationDbContext:DbContext
{
    public ApplicationDbContext ( DbContextOptions<ApplicationDbContext> options)
    :base(options){}

    public DbSet<ClienteModel> Clientes { get; set; }
    public DbSet<OsModels> Os { get; set; }

}
