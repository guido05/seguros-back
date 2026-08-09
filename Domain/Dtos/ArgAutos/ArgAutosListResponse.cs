using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos.ArgAutos
{
    public class ArgAutosListResponse
    {
        public List<ArgAutosItem> Data { get; set; } = new();
        public ArgAutosLinks? Links { get; set; }
    }

    public class ArgAutosLinks
    {
        public string? Next { get; set; }
    }

    public class ArgAutosItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Slug { get; set; }
    }
}
