using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnLanguages.Data
{
    public class Meaning
    {
        public int Id { get; set; }

        public int WordEntryId { get; set; }
        public WordEntry WordEntry { get; set; }

        public string MeaningText { get; set; }
        public int OrderIndex { get; set; }
    }
}
