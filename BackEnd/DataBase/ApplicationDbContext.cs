using System;
using Microsoft.EntityFrameworkCore;
using BackEnd.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace BackEnd.DataBase;

public class ApplicationDbContext:IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext ( DbContextOptions<ApplicationDbContext> options)
    :base(options){}

    public DbSet<ClienteModel> Clientes { get; set; }
    public DbSet<OsModels> Os { get; set; }

}
