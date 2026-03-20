using GestaoEventos.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestaoEventos.Data;
public class ApplicationDbContext : IdentityDbContext
{
    //passo 2 : Após criar Model, declarar ela no Context
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    //Aqui nós declaramos a Model que você acabou de criar!
    public DbSet<Categoria> Categorias {get;set;}
    public DbSet<Local> Local { get; set; }
    public DbSet<Evento> Eventos { get; set; }

    //Passo 3:
    //Criar a migration q será responsável por fzr uma estrutura em SQL baseada nas Models
    //Comandos: 
    //1. add-migration AddCategroias
    //2. Update-database

    //onde vai para colocar as comandos acima:
    //Ferramentas -> gerenciador de pacotes do NuGet -> Console
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Evento>()
            .HasOne(e => e.Local)
            .WithMany()
            .HasForeignKey(e => e.LocalId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Evento>()
            .HasOne(e => e.Categoria)
            .WithMany()
            .HasForeignKey(e => e.CategoriaId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
