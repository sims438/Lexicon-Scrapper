using LexiconScraper.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexiconScraper
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
        {

        }
        public AppDbContext()
        {
        }
        public DbSet<Page> Pages { get; set; }
        public DbSet<PageLink> Links { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Page>()
        .HasKey(p => p.Id);

            modelBuilder.Entity<Page>()
                .HasIndex(p => p.Url)
                .IsUnique();

            modelBuilder.Entity<PageLink>()
        .HasKey(pl => pl.Id);

            modelBuilder.Entity<PageLink>()
                .HasOne(pl => pl.Page)
                .WithMany(p => p.Links)
                .HasForeignKey(pl => pl.PageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
