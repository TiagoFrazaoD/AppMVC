using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AppMvcFuncional.Models;

namespace AplicacaoMvc.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<AppMvcFuncional.Models.Aluno> Aluno { get; set; } = default!;
    }
}
