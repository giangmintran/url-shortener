using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrlShortener.Domain.Entities
{
    public class ShortUrl
    {
        public long Id { get; set; }

        public string Code { get; set; } = null!;

        public string OriginalUrl { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime? ExpiredAt { get; set; }

        public long ClickCount { get; set; }

        public bool IsActive { get; set; }
    }
}
