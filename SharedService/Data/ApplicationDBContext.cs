using Microsoft.EntityFrameworkCore;
using SharedService.Models;
using System.Diagnostics;

namespace SharedService.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> option): base (option) {
           //bool conn = Database.CanConnect();
           //Debug.Write(conn);
           //Database.OpenConnection();
           //Database.CloseConnection();
        }
        public DbSet<Bank>? Banks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Iterate over all entities
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // Convert table name to uppercase
                entity.SetTableName(entity.GetTableName().ToUpper());

                // Convert column names to uppercase
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.GetColumnName().ToUpper());
                }
            }
        }
    }
}
