using Microsoft.EntityFrameworkCore;
using Abp.Zero.EntityFrameworkCore;
using studentBoilerplate.Authorization.Roles;
using studentBoilerplate.Authorization.Users;
using studentBoilerplate.MultiTenancy;
using studentBoilerplate.Students;


namespace studentBoilerplate.EntityFrameworkCore
{
    public class studentBoilerplateDbContext : AbpZeroDbContext<Tenant, Role, User, studentBoilerplateDbContext>
    {
        /* Define a DbSet for each entity of the application */

        public DbSet<studentBoilerplate.Students.Students> Students { get; set; }




        public studentBoilerplateDbContext(DbContextOptions<studentBoilerplateDbContext> options)
            : base(options)
        {
        }
    }
}
