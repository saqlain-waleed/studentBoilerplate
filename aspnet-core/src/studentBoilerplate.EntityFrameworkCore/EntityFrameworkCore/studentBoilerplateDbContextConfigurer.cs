using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace studentBoilerplate.EntityFrameworkCore
{
    public static class studentBoilerplateDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<studentBoilerplateDbContext> builder, string connectionString)
        {
            builder.UseSqlServer(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<studentBoilerplateDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection);
        }
    }
}
