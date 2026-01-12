using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnLanguages.Data
{
    public class WordEntry
    {
        public int Id { get; set; }

        public int WordListId { get; set; }
        public WordList WordList { get; set; }

        public int LanguageId { get; set; }
        public Language Language { get; set; }

        public string Term { get; set; }
        public string Note { get; set; }

        public string IpaCached { get; set; }
        public string IpaSource { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Meaning> Meanings { get; set; }
    }
}
