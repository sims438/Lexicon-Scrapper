using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexiconScraper.Entities
{
    public class PageLink
    {
        public int Id { get; set; }
        public int PageId { get; set; }
        public string TargetUrl { get; set; }

        //to keep track of original page
        public Page Page { get; set; }
    }
}
