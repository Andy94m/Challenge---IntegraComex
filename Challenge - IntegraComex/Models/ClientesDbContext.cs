using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Challenge___IntegraComex.Models
{
    public class ClientesDbContext : DbContext
    {
        public ClientesDbContext() : base("name=cadenaConexion")
        {
        }
        public DbSet<Cliente> Clientes { get; set; }
    }
}