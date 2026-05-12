using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TuDienAnhViet
{
    public class WordData
    {
        public string word { get; set; }
        public string phonetic { get; set; }
        public List<Entry> entries { get; set; }
        public List<WordFamily> wordFamily { get; set; }
    }

    public class Entry
    {
        public string type { get; set; }
        public List<Meaning> meanings { get; set; }
    }

    public class Meaning
    {
        // nghĩa chính
        public string meaning { get; set; }

        // danh sách collocation
        public List<Collocation> collocations { get; set; }
        // ví dụ
        public string example { get; set; }

        // nghĩa ví dụ
        public string exampleMeaning { get; set; }
    }
    public class Collocation
    {
        // collocation
        public string phrase { get; set; }

        // nghĩa collocation
        public string meaning { get; set; }
    }
    public class WordFamily
    {
        public string word { get; set; }
        public string type { get; set; }
        public string meaning { get; set; }
    }
}
