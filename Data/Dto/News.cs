using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp_all.Data.Dto
{
    internal class News
    {
        public Guid Id { get; set; }
        public Guid AuthorId { get; set; }
        public string Title { get; set; }
        public String Content { get; set; }
        public DateTime Moment { get; set; }

        public override string ToString() => $"{Moment::dd.MM} {Title} <|>{Content[..30]}...({Id.ToString()[..3]}...)";
    }
}
