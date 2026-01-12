using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnLanguages.Data
{
    public class LinguaDbContext: DbContext
    {
        public DbSet<Language> Languages { get; set; }
        public DbSet<WordList> WordLists { get; set; }
        public DbSet<WordEntry> WordEntries { get; set; }
        public DbSet<Meaning> Meanings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var dbPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "lingua.db"
            );

            options.UseSqlite($"Data Source={dbPath}");
        }
    }
}
