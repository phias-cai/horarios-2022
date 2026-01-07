using Microsoft.EntityFrameworkCore;
using HorariosApp.Dominio;

namespace HorariosApp.Persistencia
{
    public class Context : DbContext
    {
        public DbSet<Persona> Personas {get;set;}
        public DbSet<Usuario> Usuarios {get;set;}
        public DbSet<Instructor> Instructores{get;set;}
        public DbSet<Ficha> Fichas {get;set;}
        public DbSet<Ambiente> Ambientes{get;set;}
        public DbSet<Competencia> Competencias{get;set;}
        public DbSet<Clase> Clases{get;set;}
        public DbSet<Programa> Programas{get;set;}
        public DbSet<Dato> Datos{get;set;}
        public DbSet<Resultados> Resultados{get;set;}

        protected override void OnConfiguring (DbContextOptionsBuilder optionsBuilder)
        {
            if(!optionsBuilder.IsConfigured)
            {
              optionsBuilder.UseSqlServer("Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog=db_a8d170_cai; MultipleActiveResultSets=True ");
             // optionsBuilder.UseSqlServer("Data Source=SQL8002.site4now.net;Initial Catalog=db_a8d170_cai;User Id=db_a8d170_cai_admin;Password=Diana0221*");
             //optionsBuilder.UseSqlServer("Data Source=SQL5097.site4now.net;Initial Catalog=db_a93398_ensayo;User Id=db_a93398_ensayo_admin;Password=Diana0221*");
            }
        }
    }
}