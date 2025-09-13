using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using BugetBuddyApp.Models;

namespace BugetBuddyApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet <BugetBuddyApp.Models.budzet> budzet { get; set; }
        public DbSet<BugetBuddyApp.Models.Izvjestaj> Izvjestaj { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.KalkulatorStednje> KalkulatorStednje { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.kategorija> kategorija { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.prihod> prihod { get; set; } = default!;
     
        public DbSet<BugetBuddyApp.Models.savjet> savjet { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.Trosak> Trosak { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.Cilj> Cilj { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.PlaniraniTrosak> PlaniraniTrosak { get; set; } = default!;

        public DbSet<BugetBuddyApp.Models.Lista> Lista { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.Stavka> Stavka { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.Trend> Trend { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.Thread> Thread { get; set; } = default!;
        public DbSet<BugetBuddyApp.Models.Post> Post { get; set; } = default!;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Post>()
                .HasOne(p => p.Thread)
                .WithMany(t => t.Posts)
                .HasForeignKey(p => p.ThreadId)
                .OnDelete(DeleteBehavior.Restrict);
        }



    }
}
