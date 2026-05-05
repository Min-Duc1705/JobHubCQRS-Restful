using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using JobHubCQRS.Common.UnitOfWork;
using JobHubCQRS.Common.Repositories;
using JobHubCQRS.Entities;
using JobHubCQRS.Entities.Identity;

namespace JobHubCQRS.Data
{
    public class JobHubDbContext : IdentityDbContext<AppUser, AppRole, Guid>, IUnitOfWork
    {
        public JobHubDbContext(DbContextOptions<JobHubDbContext> options) : base(options)
        {
        }

        // ===== Custom Identity Tables =====
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Function> Functions { get; set; }
        public DbSet<Entities.Identity.Action> Actions { get; set; }
        public DbSet<ActionInFunction> ActionInFunctions { get; set; }

        // ===== Domain =====
        public DbSet<Company> Companies { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return await Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            await Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            await Database.RollbackTransactionAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // Bắt buộc phải có khi dùng IdentityDbContext/IdentityUser

            // Cấu hình Khóa phức hợp (Composite Keys) cho các bảng trung gian của RBAC
            builder.Entity<Permission>()
                .HasKey(p => new { p.RoleId, p.FunctionId, p.ActionId });

            builder.Entity<ActionInFunction>()
                .HasKey(a => new { a.ActionId, a.FunctionId });
        }
    }
}