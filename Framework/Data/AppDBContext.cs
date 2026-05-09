using Domain.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace MenuWpf.Framework.Data
{
    public class AppDBContext : DbContext
    {
        public class AppDbContext
        {
            private readonly string _connectionString;

            public AppDbContext(IConfiguration configuration)
            {
                _connectionString = configuration.GetConnectionString("DefaultConnection");
            }

            public IDbConnection CreateConnection()
                => new SqlConnection(_connectionString);
            public DbSet<MenuModel> Menus { get; set; }
        }
    }
}
