using BudgetApi.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Budget> Budgets { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Envelope> Envelopes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Budget to Envelopes (One-to-Many)
            modelBuilder.Entity<Budget>()
                .HasMany(b => b.Envelopes)    // One budget has many envelopes
                .WithOne()                     // Each envelope is related to one budget
                .HasForeignKey(e => e.BudgetId) // Foreign key to Budget
                .OnDelete(DeleteBehavior.NoAction);  // No cascading delete for Envelopes

            // Budget to Users (One-to-Many)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Budget)          // Each user has one budget
                .WithMany(b => b.Users)         // One budget can have many users
                .HasForeignKey(u => u.BudgetId) // Foreign key to Budget
                .OnDelete(DeleteBehavior.NoAction);  // No cascading delete for Users

            // Configure Budget's DefaultEnvelope relationship
            modelBuilder.Entity<Budget>()
                .HasOne(b => b.DefaultEnvelope)
                .WithMany()
                .HasForeignKey(b => b.DefaultEnvelopeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure Budget's TitheEnvelope relationship
            modelBuilder.Entity<Budget>()
                .HasOne(b => b.TitheEnvelope)
                .WithMany()
                .HasForeignKey(b => b.TitheEnvelopeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Transaction to Budget (Many Transactions -> One Budget)
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Budget)           // Many transactions belong to one budget
                .WithMany(b => b.Transactions)   // One budget can have many transactions
                .HasForeignKey(t => t.BudgetId)  // Foreign key to Budget
                .OnDelete(DeleteBehavior.NoAction);  // No cascading delete for Transactions

            // Transaction to Envelope (Required Envelope1)
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Envelope)        // Transaction belongs to one Envelope1
                .WithMany(e => e.Transactions)   // One Envelope1 may have many transactions
                .HasForeignKey(t => t.EnvelopeId) // Foreign key to Envelope1
                .OnDelete(DeleteBehavior.Cascade);  // Change from NoAction to Cascade

            // Plan -> Envelope (One Plan belongs to one Envelope, and Envelope can have multiple Plans)
            modelBuilder.Entity<Plan>()
                .HasOne(p => p.Envelope)          // One plan has one Envelope
                .WithMany(e => e.Plans)           // One Envelope can have many Plans
                .HasForeignKey(p => p.EnvelopeId) // Foreign key to Envelope
                .OnDelete(DeleteBehavior.NoAction);  // No cascading delete for Plan

         
            modelBuilder.Entity<Envelope>().HasData(
                new Envelope { Id = Constants.IncomeEnvelopeId, Name = "Income", BudgetId = null, Balance = 0 },
                new Envelope { Id = Constants.ExpenseEnvelopeId, Name = "Expense", BudgetId = null, Balance = 0 }
            );
    }
}

}