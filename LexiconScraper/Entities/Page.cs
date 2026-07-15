using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexiconScraper.Entities
{
    public class Page
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string BodyText { get; set; }
        public DateTime CrawledAt { get; set; }
        public ICollection<PageLink> Links { get; set; }
    }
}
